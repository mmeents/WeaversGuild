using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.ItemSummaries;
using Weavers.Core.Extensions;
using Weavers.Core.Enums;
using Weavers.Core.Constants;

namespace Weavers.Core.Handlers.ItemSummaries {

  /// <summary>
  /// Delete lines StartLine..EndLine (1-based, inclusive) from an item's content.
  /// EndLine &lt;= 0 means delete just StartLine. ExpectedHash is the ContentHash from getContentLines
  /// (or NewHash/ContentHash from the previous edit); empty skips the check.
  /// If the deletion would leave two blank lines touching, one of them is removed too, so prose
  /// paragraphs keep a single blank line between them.
  /// </summary>
  public record DeleteContentLinesCommand(int ItemId, int StartLine, int EndLine, string ExpectedHash) : IRequest<DeleteContentLinesResult>;

  public class DeleteContentLinesResult {
    public bool Success { get; set; }
    public string Op { get; set; } = Cx.CmdDeleteItemContentLines;
    public string Message { get; set; } = "";
    public int ItemId { get; set; }
    /// <summary>Total lines after the delete (or current total on failure).</summary>
    public int TotalLines { get; set; }
    /// <summary>Lines actually removed, numbered as they were before the delete. 0 on failure.</summary>
    public int StartLine { get; set; }
    public int EndLine { get; set; }
    /// <summary>Hash of the content after the delete (unchanged on failure). Pass as ExpectedHash to the next edit.</summary>
    public string ContentHash { get; set; } = "";
    /// <summary>Hash of the content before the delete.</summary>
    public string OldHash { get; set; } = "";
    /// <summary>The removed lines, joined with \n. Keep it in the todo notes as the record of the edit, so it can be undone.</summary>
    public string DeletedText { get; set; } = "";
  }

  public class DeleteContentLinesCommandHandler : IRequestHandler<DeleteContentLinesCommand, DeleteContentLinesResult> {
    private readonly FabricDbContext _context;
    private readonly IMediator _mediator;
    public DeleteContentLinesCommandHandler(FabricDbContext context, IMediator mediator) {
      _context = context;
      _mediator = mediator;
    }

    public async Task<DeleteContentLinesResult> Handle(DeleteContentLinesCommand request, CancellationToken cancellationToken) {
      var result = new DeleteContentLinesResult { ItemId = request.ItemId };

      var item = await _context.GetItemDtoById(request.ItemId, cancellationToken);
      if (item == null) return Fail(result, $"Failed to lookup id {request.ItemId}");

      var original = item.Description ?? "";
      var lines = ContentText.SplitLines(original);
      var total = lines.Count;
      result.OldHash = ContentText.Hash(original);
      result.ContentHash = result.OldHash;
      result.TotalLines = total;

      if (!string.IsNullOrWhiteSpace(request.ExpectedHash)
          && !string.Equals(request.ExpectedHash.Trim(), result.OldHash, StringComparison.OrdinalIgnoreCase)) {
        return Fail(result, $"Content changed since it was read (expected hash {request.ExpectedHash.Trim()}, current {result.OldHash}). Re-read with getContentLines and retry.");
      }

      if (total == 0) return Fail(result, $"Item {item.Name} (id {item.Id}) has no content to delete.");

      var start = request.StartLine;
      var end = request.EndLine <= 0 ? request.StartLine : request.EndLine;
      if (start < 1 || start > total) {
        return Fail(result, $"StartLine {request.StartLine} is out of range for item {item.Name} (id {item.Id}); valid lines are 1-{total}.");
      }
      if (end < start) {
        return Fail(result, $"EndLine {request.EndLine} is before StartLine {start}.");
      }
      if (end > total) {
        return Fail(result, $"EndLine {end} is out of range for item {item.Name} (id {item.Id}); valid lines are 1-{total}.");
      }

      // Avoid leaving a double blank line where a paragraph was cut out:
      // if the line above and the line below the range are both blank, take the one below as well.
      var collapsedBlank = false;
      var lineAbove = start >= 2 ? lines[start - 2] : null;        // 0-based index of line start-1
      var lineBelow = end < total ? lines[end] : null;             // 0-based index of line end+1
      if (lineAbove != null && lineBelow != null
          && string.IsNullOrWhiteSpace(lineAbove) && string.IsNullOrWhiteSpace(lineBelow)) {
        end += 1;
        collapsedBlank = true;
      }

      var removeCount = end - start + 1;
      var removed = lines.GetRange(start - 1, removeCount);
      lines.RemoveRange(start - 1, removeCount);

      var eol = original.Contains("\r\n") ? "\r\n" : "\n";
      var updated = string.Join(eol, lines);

      item.Description = updated;
      var saved = await _mediator.UpdateItem(item, cancellationToken);
      if (saved == null) {
        return Fail(result, $"Update of item {item.Name} (id {item.Id}) returned nothing; the item may be archived.");
      }

      var newTotal = ContentText.SplitLines(updated).Count;
      result.Success = true;
      result.StartLine = start;
      result.EndLine = end;
      result.TotalLines = newTotal;
      result.ContentHash = ContentText.Hash(updated);
      result.DeletedText = string.Join("\n", removed);

      var verifyFrom = Math.Max(1, start - 2);
      var verifyTo = Math.Min(newTotal, start + 1);
      var span = start == end ? $"line {start}" : $"lines {start}-{end}";
      result.Message = $"Deleted {span} ({removeCount} line{(removeCount == 1 ? "" : "s")}); {newTotal} lines remain.";
      if (collapsedBlank) result.Message += " Included the blank line after the range so no double gap is left.";
      if (newTotal > 0) result.Message += $" Re-read lines {verifyFrom}-{verifyTo} to check the join.";
      result.Message += $" New hash {result.ContentHash}.";
      return result;
    }

    private static DeleteContentLinesResult Fail(DeleteContentLinesResult result, string message) {
      result.Success = false;
      result.Message = message;
      return result;
    }
  }

}
