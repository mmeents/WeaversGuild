using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Weavers.Core.Constants;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;


namespace Weavers.Core.Handlers.ItemSummaries {

  /// <summary>
  /// Replace exactly one occurrence of oldText with newText in an item's content.
  /// Empty newText deletes. expectedHash (optional) is the ContentHash from getContentLines;
  /// when given, the replace is refused if the content changed since that read.
  /// </summary>
  public record ReplaceContentCommand(int ItemId, string oldText, string newText, string expectedHash) : IRequest<ReplaceContentResult>;

  public class ReplaceContentResult {
    public bool Success { get; set; }
    public string Op { get; set; } = Cx.CmdReplaceContent;
    public string Message { get; set; } = "";
    public int ItemId { get; set; }
    /// <summary>Occurrences of oldText found. Must be exactly 1 for a replace to happen.</summary>
    public int MatchCount { get; set; }
    /// <summary>True when the match was found only after normalizing curly quotes, dashes and non-breaking spaces.</summary>
    public bool MatchedLoosely { get; set; }
    /// <summary>1-based lines now holding the new text (for a delete, the line where the text was removed). 0 on failure.</summary>
    public int StartLine { get; set; }
    public int EndLine { get; set; }
    /// <summary>Total lines after the change (or current total on failure).</summary>
    public int TotalLines { get; set; }
    public string OldHash { get; set; } = "";
    public string NewHash { get; set; } = "";
  }

  public class ReplaceContentCommandHandler : IRequestHandler<ReplaceContentCommand, ReplaceContentResult> {
    private readonly FabricDbContext _context;
    private readonly IMediator _mediator;
    public ReplaceContentCommandHandler(FabricDbContext context, IMediator mediator) {
      _context = context;
      _mediator = mediator;
    }

    public async Task<ReplaceContentResult> Handle(ReplaceContentCommand request, CancellationToken cancellationToken) {
      var result = new ReplaceContentResult { ItemId = request.ItemId };

      var item = await _context.GetItemDtoById(request.ItemId, cancellationToken);
      if (item == null) return Fail(result, $"Failed to lookup id {request.ItemId}");

      var original = item.Description ?? "";
      result.OldHash = ContentText.Hash(original);
      result.NewHash = result.OldHash;
      result.TotalLines = ContentText.SplitLines(original).Count;

      if (string.IsNullOrEmpty(request.oldText)) {
        return Fail(result, "oldText is empty. Copy the exact text to replace from getContentLines.");
      }

      if (!string.IsNullOrWhiteSpace(request.expectedHash)
          && !string.Equals(request.expectedHash.Trim(), result.OldHash, StringComparison.OrdinalIgnoreCase)) {
        return Fail(result, $"Content changed since it was read (expected hash {request.expectedHash.Trim()}, current {result.OldHash}). Re-read with getContentLines and retry.");
      }

      // Work with \n line endings; restore \r\n on save if the item used it.
      var usesCrLf = original.Contains("\r\n");
      var content = NormalizeEol(original);
      var oldText = NormalizeEol(request.oldText);
      var newText = NormalizeEol(request.newText ?? "");

      var matches = CountMatches(content, oldText, out var index);
      if (matches > 1) {
        result.MatchCount = matches;
        return Fail(result, $"oldText found {matches} times in item {item.Name} (id {item.Id}). Include more surrounding text so it matches exactly once.");
      }

      if (matches == 0) {
        // Models often turn straight quotes into curly ones (or the reverse) when copying.
        // The loose form maps one character to one character, so positions stay valid in the original.
        var looseMatches = CountMatches(Loose(content), Loose(oldText), out index);
        if (looseMatches == 0) {
          return Fail(result, $"oldText not found in item {item.Name} (id {item.Id}). Re-read the lines with getContentLines and copy the text exactly.");
        }
        if (looseMatches > 1) {
          result.MatchCount = looseMatches;
          return Fail(result, $"oldText has no exact match and {looseMatches} matches after normalizing quotes and dashes. Copy it exactly from getContentLines, with more surrounding text.");
        }
        result.MatchedLoosely = true;
      }
      result.MatchCount = 1;

      var updated = content.Substring(0, index) + newText + content.Substring(index + oldText.Length);
      if (updated == content) {
        result.Success = true;
        result.Message = "newText is identical to the matched text; nothing changed.";
        return result;
      }

      var startLine = CountChar(content, '\n', index) + 1;
      var endLine = startLine + (newText.Length == 0 ? 0 : CountChar(newText, '\n', newText.Length));

      var toSave = usesCrLf ? updated.Replace("\n", "\r\n") : updated;
      item.Description = toSave;
      var saved = await _mediator.UpdateItem(item, cancellationToken);
      if (saved == null) {
        return Fail(result, $"Update of item {item.Name} (id {item.Id}) returned nothing; the item may be archived.");
      }

      result.Success = true;
      result.StartLine = startLine;
      result.EndLine = endLine;
      result.TotalLines = ContentText.SplitLines(toSave).Count;
      result.NewHash = ContentText.Hash(toSave);

      var verifyFrom = Math.Max(1, startLine - 1);
      var verifyTo = Math.Min(result.TotalLines, endLine + 1);
      var what = newText.Length == 0 ? $"Deleted text at line {startLine}" : $"Replaced text now on lines {startLine}-{endLine}";
      result.Message = $"{what} of {result.TotalLines}. Re-read lines {verifyFrom}-{verifyTo} to check the join. New hash {result.NewHash}.";
      if (result.MatchedLoosely) {
        result.Message += " Matched only after normalizing quotes/dashes/spaces; copy oldText from getContentLines next time.";
      }
      return result;
    }

    private static ReplaceContentResult Fail(ReplaceContentResult result, string message) {
      result.Success = false;
      result.Message = message;
      return result;
    }

    private static string NormalizeEol(string s) => s.Replace("\r\n", "\n").Replace("\r", "\n");

    /// <summary>Counts ordinal occurrences (overlaps included) and returns the first index.</summary>
    private static int CountMatches(string haystack, string needle, out int firstIndex) {
      firstIndex = -1;
      if (needle.Length == 0) return 0;
      var count = 0;
      var pos = haystack.IndexOf(needle, StringComparison.Ordinal);
      while (pos >= 0) {
        if (count == 0) firstIndex = pos;
        count++;
        pos = haystack.IndexOf(needle, pos + 1, StringComparison.Ordinal);
      }
      return count;
    }

    private static int CountChar(string s, char c, int length) {
      var n = 0;
      for (var i = 0; i < length && i < s.Length; i++) if (s[i] == c) n++;
      return n;
    }

    /// <summary>One-to-one character folding: curly quotes to straight, dash variants to '-', odd spaces to ' '. Length is preserved.</summary>
    private static string Loose(string s) {
      var sb = new StringBuilder(s.Length);
      foreach (var ch in s) {
        sb.Append(ch switch {
          '‘' or '’' or '‚' or '′' => '\'',
          '“' or '”' or '„' or '″' => '"',
          '–' or '—' or '−' => '-',
          ' ' or ' ' or ' ' => ' ',
          _ => ch
        });
      }
      return sb.ToString();
    }
  }
}
