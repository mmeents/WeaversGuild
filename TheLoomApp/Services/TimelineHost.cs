using ImageMagick;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using Weavers.Core;
using Weavers.Core.Entities;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.AssetArchive;

namespace TheLoomApp.Services {
  // Hosts web/timeline.html in the Details HTML tab and answers its messages.
  // Adjust CapturedLocal / DateSource / MediaType / enum names to match your model.
  public sealed class TimelineHost {
    readonly WebView2 _view;
    readonly IDbContextFactory<FabricDbContext> _dbFactory;
    readonly SemaphoreSlim _thumbGate = new(Math.Max(2, Environment.ProcessorCount - 1));
    readonly Dictionary<int, string> _roots = new();     // archiveId -> root folder
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    int _archiveId;
    string _archiveName = "";

    public TimelineHost(WebView2 view, IDbContextFactory<FabricDbContext> dbFactory) {
      _view = view;
      _dbFactory = dbFactory;
    }

    public async Task InitAsync() {
      var core = _view.CoreWebView2;      
      core.AddWebResourceRequestedFilter("https://thumb.local/*", CoreWebView2WebResourceContext.Image);
      core.WebResourceRequested += OnResourceRequested;
      core.WebMessageReceived += OnMessage;       
    }

    // Call from the tree's AfterSelect when an archive node is picked.
    public async Task ShowArchiveAsync(int archiveId, string name, string rootFolder) {
      _archiveId = archiveId;
      _archiveName = name;
      _roots[archiveId] = rootFolder;
      _view.CoreWebView2.NavigateToString(TimelineHtmlExt.RenderTimelineHtml());   // else 'ready' will trigger it
    }

    // ---------- messages ----------
    async void OnMessage(object? sender, CoreWebView2WebMessageReceivedEventArgs e) {
      try {
        using var doc = JsonDocument.Parse(e.WebMessageAsJson);
        var m = doc.RootElement;
        switch (m.GetProperty("type").GetString()) {
          case "ready":
            if (_archiveId != 0) await SendIndexAsync();
            break;
          case "getMonth":
            await SendMonthAsync(m.GetProperty("archiveId").GetInt32(), m.GetProperty("key").GetString()!);
            break;
          case "open":
            await OpenAsync(m.GetProperty("id").GetInt32());
            break;
        }
      } catch (Exception ex) { 
        Debug.WriteLine(ex);       
        Post(new { type = "error", message = ex.ToString() });
      }
    }

    void Post(object msg) => _view.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(msg, Json));

    sealed class Row {
      public int Id { get; init; }
      public int ArchiveId { get; init; }
      public string RelPath { get; init; } = "";
      public DateTime? Captured { get; init; }
      public byte CapturedSource { get; init; }
      public string MediaType { get; init; } = "";
      public int? DurationMs { get; init; }
    }

    // Member-init projection (not a constructor) so EF can keep composing Where/GroupBy on it.
    static IQueryable<Row> Rows(FabricDbContext db) =>
        from a in db.ArchiveAssets
        join m in db.MediaAssets on a.MediaAssetId equals m.Id
        where a.Status == (byte)ArchiveAssetStatus.Present
        select new Row {
          Id = a.Id,
          ArchiveId = a.ArchiveId,
          RelPath = a.RelPath,
          Captured = m.CapturedLocal,
          CapturedSource = m.CapturedSource,
          MediaType = m.MediaType,
          DurationMs = m.DurationMs
        };

    async Task SendIndexAsync() {
      var id = _archiveId;
      await using var db = await _dbFactory.CreateDbContextAsync();
      var q = Rows(db).Where(r => r.ArchiveId == id);

      var buckets = await q.Where(r => r.Captured != null)
          .GroupBy(r => new { r.Captured!.Value.Year, r.Captured.Value.Month })
          .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
          .OrderBy(g => g.Year).ThenBy(g => g.Month)
          .ToListAsync();
      var undated = await q.CountAsync(r => r.Captured == null);

      Post(new {
        type = "index",
        archiveId = id,
        archiveName = _archiveName,
        total = buckets.Sum(b => b.Count) + undated,
        undated,
        buckets = buckets.Select(b => new { key = $"{b.Year:0000}-{b.Month:00}", count = b.Count })
      });
    }

    async Task SendMonthAsync(int archiveId, string key) {
      await using var db = await _dbFactory.CreateDbContextAsync();
      var q = Rows(db).Where(r => r.ArchiveId == archiveId);
      if (key == "undated")
        q = q.Where(r => r.Captured == null);
      else {
        var start = DateTime.ParseExact(key, "yyyy-MM", CultureInfo.InvariantCulture);
        var end = start.AddMonths(1);
        q = q.Where(r => r.Captured >= start && r.Captured < end);
      }

      var rows = await q.OrderBy(r => r.Captured).ThenBy(r => r.RelPath).ToListAsync();
      Post(new {
        type = "month",
        archiveId,
        key,
        items = rows.Select(r => new
        {
          id = r.Id,
          p = r.RelPath,
          t = r.Captured?.ToString("s"),
          k = KindOf(r.MediaType),
          ds = ((CapturedSource)r.CapturedSource).ToString(),
          d = r.DurationMs
        })
      });
    }

    static string KindOf(string mediaType)  {
      /*
audio/mpeg
image/avif
image/bmp
image/gif
image/heic
image/jpeg
image/png
image/tiff
image/webp
image/x-canon-cr2
video/mp4
video/quicktime
video/vnd.avi
       */
      return mediaType.Split('/')[0];
    }

    async Task OpenAsync(int archiveAssetId) {
      var path = await ResolvePathAsync(archiveAssetId);
      if (path is not null && File.Exists(path))
        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    }

    async Task<string?> ResolvePathAsync(int archiveAssetId) {
      await using var db = await _dbFactory.CreateDbContextAsync();
      var a = await db.ArchiveAssets.Where(x => x.Id == archiveAssetId)
          .Select(x => new { x.ArchiveId, x.RelPath }).FirstOrDefaultAsync();
      return a is not null && _roots.TryGetValue(a.ArchiveId, out var root) ? Path.Combine(root, a.RelPath) : null;
    }

    // ---------- thumbnails: https://thumb.local/{archiveAssetId}?s={px} ----------
    async void OnResourceRequested(object? sender, CoreWebView2WebResourceRequestedEventArgs e) {
      var deferral = e.GetDeferral();
      try {
        var uri = new Uri(e.Request.Uri);
        var size = int.TryParse(HttpUtility.ParseQueryString(uri.Query)["s"], out var s) ? Math.Clamp(s, 64, 1024) : 256;
        byte[]? jpeg = null;
        if (int.TryParse(uri.AbsolutePath.Trim('/'), out var id)) {
          var path = await ResolvePathAsync(id);
          if (path is not null && File.Exists(path)) jpeg = await MakeThumbAsync(path, size);
        }
        // Back on the UI thread here (async void on the WinForms sync context), which CreateWebResourceResponse needs.
        e.Response = jpeg is null
            ? _view.CoreWebView2.Environment.CreateWebResourceResponse(null, 404, "Not Found", "")
            : _view.CoreWebView2.Environment.CreateWebResourceResponse(new MemoryStream(jpeg), 200, "OK", "Content-Type: image/jpeg");
      } catch (Exception ex) {
        Debug.WriteLine(ex);
        e.Response = _view.CoreWebView2.Environment.CreateWebResourceResponse(null, 500, "Error", "");
      } finally { deferral.Complete(); }
    }

    // This is the seam where the persistent thumbnail cache goes later (lookup by content hash first).
    async Task<byte[]?> MakeThumbAsync(string path, int size) {
      await _thumbGate.WaitAsync();
      try {
        return await Task.Run(() =>
        {
          var settings = new MagickReadSettings();
          settings.SetDefine(MagickFormat.Jpeg, "size", $"{size * 2}x{size * 2}");  // libjpeg decodes at reduced scale
          using var img = new MagickImage(path, settings);
          img.AutoOrient();
          img.Thumbnail(new MagickGeometry((uint)size, (uint)size) { FillArea = true });  // int on Magick.NET < 14
          img.Strip();
          img.Quality = 80;
          return img.ToByteArray(MagickFormat.Jpeg);
        });
      } catch (MagickException ex) {
        Debug.WriteLine($"{path}: {ex.Message}");
        return null;          // page shows the filename tile, so the bad file is visible
      } finally { _thumbGate.Release(); }
    }
  }

}
