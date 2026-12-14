using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Weavers.Core.Constants;
using Weavers.Core.Extensions;


namespace Weavers.Core.Handlers.ItemSummaries {

  /// <summary>Read a window of an item's content as numbered lines. StartLine is 1-based. Count &lt;= 0 means "to the end".</summary>
  public record GetContentLinesQuery(int ItemId, int StartLine, int Count) : IRequest<GetContentLinesResult>;

  /// <summary>One line of content with its 1-based line number. Copy Text (never the number) when building a replaceContent oldText.</summary>
  public class ContentLine {
    public int N { get; set; }
    public string Text { get; set; } = "";
  }

  public class GetContentLinesResult {
    public bool Success { get; set; }
    public string Op { get; set; } = Cx.CmdGetContentLines;
    public string Message { get; set; } = "";
    public int ItemId { get; set; }
    /// <summary>Total lines in the item. Always set, including on failure, so the caller knows the valid range.</summary>
    public int TotalLines { get; set; }
    /// <summary>First and last line numbers actually returned (1-based, inclusive). 0 when nothing was returned.</summary>
    public int StartLine { get; set; }
    public int EndLine { get; set; }
    /// <summary>Short hash of the whole content at read time. Changes whenever the content changes.</summary>
    public string ContentHash { get; set; } = "";
    public List<ContentLine> ContentLines { get; set; } = new List<ContentLine>();
  }

  /// <summary>Shared line splitting and hashing, so getContentLines and replaceContent agree on what a line is.</summary>
  public static class ContentText {
    private static readonly string[] LineBreaks = { "\r\n", "\r", "\n" };

    public static List<string> SplitLines(string? content) {
      if (string.IsNullOrEmpty(content)) return new List<string>();
      return content.Split(LineBreaks, StringSplitOptions.None).ToList();
    }

    /// <summary>First 12 hex chars of SHA-256 over the content with line endings normalized to \n.</summary>
    public static string Hash(string? content) {
      var normalized = (content ?? "").Replace("\r\n", "\n").Replace("\r", "\n");
      var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
      return Convert.ToHexString(bytes, 0, 6).ToLowerInvariant();
    }
  }

  public class GetContentLinesQueryHandler : IRequestHandler<GetContentLinesQuery, GetContentLinesResult> {
    private readonly FabricDbContext _context;
    public GetContentLinesQueryHandler(FabricDbContext context) {
      _context = context;
    }

    public async Task<GetContentLinesResult> Handle(GetContentLinesQuery request, CancellationToken cancellationToken) {
      var item = await _context.GetItemDtoById(request.ItemId, cancellationToken);
      if (item == null) {
        return new GetContentLinesResult { Success = false, ItemId = request.ItemId, Message = $"Failed to lookup id {request.ItemId}" };
      }

      var lines = ContentText.SplitLines(item.Description);
      var total = lines.Count;
      var result = new GetContentLinesResult {
        ItemId = item.Id,
        TotalLines = total,
        ContentHash = ContentText.Hash(item.Description)
      };

      if (total == 0) {
        result.Success = true;
        result.Message = $"Item {item.Name} (id {item.Id}) has no content.";
        return result;
      }

      // 1-based. Treat 0 or negative as line 1 rather than failing.
      var start = request.StartLine < 1 ? 1 : request.StartLine;
      if (start > total) {
        result.Success = false;
        result.Message = $"Start line {request.StartLine} is out of range for item {item.Name} (id {item.Id}); valid lines are 1-{total}.";
        return result;
      }

      var count = request.Count <= 0 ? total : request.Count;
      var end = Math.Min(start + count - 1, total);   // inclusive, 1-based

      for (var n = start; n <= end; n++) {
        result.ContentLines.Add(new ContentLine { N = n, Text = lines[n - 1] });
      }

      result.StartLine = start;
      result.EndLine = end;
      result.Success = true;
      result.Message = end < total
        ? $"Lines {start}-{end} of {total}. Next start line is {end + 1}."
        : $"Lines {start}-{end} of {total} (end of content).";
      return result;
    }
  }
}
