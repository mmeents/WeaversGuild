using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Handlers.Builds;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Models;

namespace Weavers.Core.Extensions {
  public static class ExportExts {

    public static async Task<List<MediaEntryClass>> ToMediaList(this List<int>? mediaItemIds, ExportResult context, IMediator mediator, CancellationToken cancellationToken) {
      var result = new List<MediaEntryClass>();
      if (mediaItemIds == null || mediaItemIds.Count == 0) return result;

      var mediaItems = await mediator.Send(new GetItemsByIdsQuery(mediaItemIds), cancellationToken);
      foreach (var mediaItemId in mediaItemIds) {
        var mediaItem = mediaItems.FirstOrDefault(m => m.Id == mediaItemId);
        if (mediaItem == null) continue;

        var filePath = mediaItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath)?.Value ?? "";
        var publishedUrl = mediaItem.Properties.FirstOrDefault(p => p.Name == Cx.ItPublishedUrl)?.Value ?? "";
        var kind = filePath.GetKindFromPathExt();

        if (!string.IsNullOrWhiteSpace(publishedUrl)) {
          result.Add(new MediaEntryClass { Id = mediaItem.Id, Kind = kind, Src = publishedUrl });
          continue;
        }

        // unset => type default: images ship, audio/video stay home
        var flag = mediaItem.Properties.FirstOrDefault(p => p.Name == Cx.ItExportOnWrite)?.Value;
        bool export = string.IsNullOrWhiteSpace(flag) ? kind == "image" : flag.AsBoolean();
        if (!export) continue;

        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath)) {
          context.Warnings.Add($"Media {mediaItem.Id} ({mediaItem.Name}) file not found; skipped");
          continue;
        }

        var fileName = $"m{mediaItem.Id}{Path.GetExtension(filePath).ToLowerInvariant()}";
        var dest = Path.Combine(context.MediaFolder, fileName);
        if (context.Written.Add(dest)) File.Copy(filePath, dest, true);   // same media under realm + entry copies once

        result.Add(new MediaEntryClass { Id = mediaItem.Id, Kind = kind, Src = $"{context.MediaFolderName}/{fileName}" });
      }
      return result;
    }

    public static async Task<List<LinkEntryClass>> ToLinksList(this List<int>? linkItemIds, ExportResult context, IMediator mediator, CancellationToken cancellationToken) {
      var result = new List<LinkEntryClass>();
      if (linkItemIds != null && linkItemIds.Count > 0) {
        var linkItems = await mediator.Send(new GetItemsByIdsQuery(linkItemIds), cancellationToken);
        foreach (var id in linkItemIds) {
          var linkItem = linkItems.FirstOrDefault(i => i.Id == id);
          if (linkItem == null) continue;
          var urlProp = linkItem.Properties.FirstOrDefault(p => p.Name == Cx.ItPublishedUrl);
          var iconProp = linkItem.Properties.FirstOrDefault(p => p.Name == Cx.ItLinkIconUrl);
          result.Add(new LinkEntryClass {
            Id = linkItem.Id,
            Name = linkItem.Name,
            Url = urlProp?.Value ?? "",
            IconUrl = iconProp?.Value ?? "",
            Embed = linkItem.Properties.FirstOrDefault(p => p.Name == Cx.ItLinkAsEmbed)?.Value ?? ""
          });
        }
      }
      return result;
    }

    public static async Task<List<AlbumTrackEntry>> ToTracksList(this List<int>? trackIds, ExportResult context, IMediator mediator, CancellationToken cancellationToken) {
      var result = new List<AlbumTrackEntry>();
      if (trackIds == null || trackIds.Count == 0) return result;

      var tracks = await mediator.Send(new GetItemsByIdsQuery(trackIds), cancellationToken);
      foreach (var id in trackIds) {
        var track = tracks.FirstOrDefault(t => t.Id == id);
        if (track == null) continue;

        var flag = track.Properties.FirstOrDefault(p => p.Name == Cx.ItExportOnWrite)?.Value;
        if (!string.IsNullOrWhiteSpace(flag) && !flag.AsBoolean()) continue;   // unset = export

        result.Add(new AlbumTrackEntry {
          Id = track.Id,
          Name = track.Name,
          Content = track.Description ?? "",
          Credits = track.Properties.FirstOrDefault(p => p.Name == Cx.ItCredits)?.Value ?? "",
          Media = await track.RelatedIds(WeItemType.ComfyMediaFileModel).ToMediaList(context, mediator, cancellationToken),
          Links = await track.RelatedIds(WeItemType.LinkedOnModel).ToLinksList(context, mediator, cancellationToken)
        });
      }
      return result;
    }

    public static List<int> RelatedIds(this ItemDto item, WeItemType type) =>
      item.Relations
        .Where(r => r.RelatedItemTypeId == (int)type && r.RelatedItemId.HasValue)
        .OrderBy(r => r.Rank)
        .Select(r => r.RelatedItemId!.Value)
        .ToList();

    public static async Task<List<RealmItemEntryClass>> ToEntriesList(this List<int>? entryItemIds, ItemDto realm, string realmFile,
        ExportResult context, IMediator mediator, CancellationToken cancellationToken) {
      var result = new List<RealmItemEntryClass>();
      if (entryItemIds == null || entryItemIds.Count == 0) return result;
      StringBuilder sitemap = new StringBuilder();
      sitemap.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\r\n<urlset xmlns=\"http://sitemaps.org\">");

      var entryItems = await mediator.Send(new GetItemsByIdsQuery(entryItemIds), cancellationToken);
      foreach (var id in entryItemIds) {
        var entryItem = entryItems.FirstOrDefault(i => i.Id == id);
        if (entryItem == null) continue;

        var flag = entryItem.Properties.FirstOrDefault(p => p.Name == Cx.ItExportOnWrite)?.Value;
        if (!string.IsNullOrWhiteSpace(flag) && !flag.AsBoolean()) continue;   // unset = export

        var kind = entryItem.ItemTypeId switch {
          (int)WeItemType.MusicAlbumModel => "album",
          (int)WeItemType.StoryRollupModel => "story",
          _ => "unknown"
        };
        var slug = context.SlugFor(entryItem.Id, kind);
        var storyFile = $"{slug}.json";
        var indexFile = $"index{slug}.html";

        var media = await entryItem.RelatedIds(WeItemType.ComfyMediaFileModel).ToMediaList(context, mediator, cancellationToken);
        var cover = media.FirstOrDefault(m => m.Kind == "image")?.Src ?? "";
        var content = (entryItem.Description ?? "").ReplaceLineEndings("\n");
        var published = entryItem.Established.ToString("yyyy-MM-dd");
        var blurb = StringExt.Blurb(content);
        var words = kind == "story" ? StringExt.WordCount(content) : 0;

        if (kind == "story") {
          var links = await entryItem.RelatedIds(WeItemType.LinkedOnModel).ToLinksList(context, mediator, cancellationToken);
          var story = new StoryEntryClass {
            Id = entryItem.Id,
            Slug = slug,
            Name = entryItem.Name,
            File = storyFile,
            Published = published,
            Blurb = blurb,
            Words = words,
            Content = content.ReplaceLineEndings("\n"),
            Credits = entryItem.Properties.FirstOrDefault(p => p.Name == Cx.ItCredits)?.Value ?? "",
            RealmName = realm.Name,
            RealmFile = realmFile,
            RealmNote = entryItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRealm)?.Value ?? "",
            Cover = cover,
            Media = media,
            Links = links
          };
          context.Written.Add(story.WriteJsonFile(context.OutputFolder, storyFile));
          context.Written.Add(story.WriteStoryIndexHTML(context.OutputFolder, indexFile));
          story.WriteSiteMapEntry(sitemap);
        } else if (kind == "album") {
          var tracks = await entryItem.RelatedIds(WeItemType.AlbumTrackModel).ToTracksList(context, mediator, cancellationToken);

          // no album art of its own -> borrow the first track image; flows to the realm shelf too
          if (string.IsNullOrEmpty(cover))
            cover = tracks.SelectMany(t => t.Media).FirstOrDefault(m => m.Kind == "image")?.Src ?? "";

          var album = new AlbumEntryClass {
            Id = entryItem.Id,
            Slug = slug,
            Name = entryItem.Name,
            File = storyFile,
            Published = published,
            Blurb = blurb,
            Content = content.ReplaceLineEndings("\n"),
            Credits = entryItem.Properties.FirstOrDefault(p => p.Name == Cx.ItCredits)?.Value ?? "",
            RealmName = realm.Name,
            RealmFile = realmFile,
            Cover = cover,
            Media = media,
            Links = await entryItem.RelatedIds(WeItemType.LinkedOnModel).ToLinksList(context, mediator, cancellationToken),
            Tracks = tracks
          };
          context.Written.Add(album.WriteJsonFile(context.OutputFolder, storyFile));
        }

        result.Add(new RealmItemEntryClass {
          Id = entryItem.Id,
          Name = entryItem.Name,
          Kind = kind,
          File = storyFile,
          CoverImgUrl = cover,
          Published = published,
          Blurb = blurb,
          Words = words
        });
      }
      sitemap.AppendLine("</urlset>");
      File.WriteAllText(Path.Combine(context.OutputFolder, "sitemap.xml"), sitemap.ToString());
      context.Written.Add(Path.Combine(context.OutputFolder, "sitemap.xml"));
      return result;
    }

    public static List<FolderEntryClass> FoldersWithRealms(this FolderEntryClass folder) {
      var result = new List<FolderEntryClass>();
      if (folder.Realms.Count > 0) {
        result.Add(folder);
      }
      foreach (var subFolder in folder.Folders) {
        result.AddRange(subFolder.FoldersWithRealms());
      }
      return result;
    }

    public static string GetKindFromPathExt(this string path) {
      if (string.IsNullOrWhiteSpace(path)) return "unknown";
      var ext = Path.GetExtension(path).ToLowerInvariant();
      return ext switch {
        ".jpg" or ".jpeg" => "image",
        ".png" => "image",
        ".gif" => "image",
        ".bmp" => "image",
        ".tiff" => "image",
        ".webp" => "image",
        ".mp4" => "video",
        ".mov" => "video",
        ".avi" => "video",
        ".mkv" => "video",
        ".mp3" => "audio",
        ".wav" => "audio",
        ".flac" => "audio",
        _ => "unknown"
      };
    }

    // Each level is already flattened by its own export, so only one level needs re-prefixing.
    // Realm File/CoverImage paths stay relative to their folder's index.json.
    public static IEnumerable<FolderEntryClass> LiftInto(this FolderEntryClass sub, string relToParent) {
      static string Join(string a, string b) => a == "." ? b : $"{a}/{b}";
      if (sub.Realms.Count > 0)
        yield return new FolderEntryClass { Id = sub.Id, Name = sub.Name, File = Join(relToParent, sub.File), Realms = sub.Realms };
      foreach (var child in sub.Folders)
        yield return new FolderEntryClass { Id = child.Id, Name = child.Name, File = Join(relToParent, child.File), Realms = child.Realms };
    }

    private static readonly JsonSerializerOptions JsonOut = new() { WriteIndented = true };

    public static string WriteJsonFile<T>(this T obj, string outputFolder, string fileName) {
      if (obj == null) return "";
      var filePath = Path.Combine(outputFolder, fileName);
      File.WriteAllText(filePath, JsonSerializer.Serialize(obj, JsonOut));
      return filePath;
    }

    public static string WriteStoryIndexHTML(this StoryEntryClass story, string outputFolder, string fileName) {
      if (story == null) return "";
      var filePath = Path.Combine(outputFolder, fileName);
      // Placeholder for HTML generation logic
      StringBuilder sb = new StringBuilder();
      sb.Append("<!doctype html>");
      sb.Append("<html lang=\"en\">");
      sb.Append("<head>");
      sb.Append($"<title>{story.Name} — {story.RealmName}</title>");
      sb.Append($"<meta name=\"description\" content=\"{story.Blurb}\">");
      sb.Append($"<link rel=\"canonical\" href=\"{Cx.AppPublishUrlBase}index{story.Slug}.html\">");
      sb.Append($"<script type=\"application/ld+json\">{{\"@context\":\"https://schema.org\",\"@type\":\"CreativeWork\",\"name\":\"{story.Name}\",\"genre\":\"Sci-Fi\"}}</script>");
      sb.Append("</head>");
      sb.Append("<body>");
      sb.Append("<main>");
      sb.Append("<article>");
      sb.Append($"<h1>{story.Name}</h1>");
      sb.Append($"<p>{story.Content}</p>");
      sb.Append($"<nav><a href=\"{Cx.AppPublishSecureUrlBase}story.html?s={story.Slug}.json\">Open Interactive Reader</a></nav>");
      sb.Append("</article>");
      sb.Append("</main>");
      sb.Append("</body>");
      sb.Append("</html>");

      File.WriteAllText(filePath, sb.ToString());
      return filePath;
    }

    public static StringBuilder WriteSiteMapEntry(this StoryEntryClass story, StringBuilder sb) {
      if (story == null || sb == null) return sb;
      sb.Append("<url>");
      sb.Append($"<loc>{Cx.AppPublishUrlBase}index{story.Slug}.html</loc>");
      sb.Append($"<lastmod>{story.Published}</lastmod>");
      sb.Append("</url>");
      return sb;
    }

  }
}
