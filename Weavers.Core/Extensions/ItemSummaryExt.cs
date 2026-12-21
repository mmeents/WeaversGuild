using AngleSharp.Dom;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Weavers.Core.Constants;
using Weavers.Core.Entities;
using Weavers.Core.Enums;
using Weavers.Core.Models;

namespace Weavers.Core.Extensions {
  public static class ItemSummaryExt {


    public static async Task<ItemSummaryDto?> GetSummaryDtoById(this FabricDbContext context,
      int id, bool nodesUp, bool includeProps = true, CancellationToken cancellationToken = default) {

      var result = await context.GetFullSummaryDtoById(id, nodesUp, includeProps, cancellationToken);

      if (result != null) {
        result.FitToBudget();
      }

      return result;
    }

    public static async Task<ItemSummaryDto?> GetFullSummaryDtoById(this FabricDbContext context,
      int id, bool nodesUp, bool includeProps = true, CancellationToken cancellationToken = default) {

      var result = await context.Items
       .AsNoTracking()
       .Where(i => i.Id == id && i.IsActive == true)
       .Select(i => new ItemSummaryDto {
         Id = i.Id,
         ParentId = i.IncomingRelations.Where(r => r.ItemId != id && r.RelationTypeId == (int)WeRelationTypes.Contains)
           .OrderBy(r => r.Id).Select(r => r.ItemId).FirstOrDefault(),
         Rank = i.IncomingRelations.Where(r => r.ItemId != id).Select(r => (int?)r.Rank).FirstOrDefault() ?? 0,
         TypeId = i.ItemTypeId,
         TypeName = i.ItemType.Name,
         Name = i.Name,
         Content = i.ItemTypeId.IsContentType() ? i.Description : null,
         Data = i.ItemTypeId.IsDataType() && i.Data != null && i.Data != "{}" ? i.Data : null,
         NodesUp = nodesUp,
         Nodes = !nodesUp ? null : i.Relations.OrderBy(r => r.Rank)
           .Where(r => r.RelatedItem != null
             && r.RelatedItem.IsActive
             && !SystemTypeIds.Contains(r.RelatedItem.ItemTypeId))
           .Select(r => new ItemSummaryDto {
             Id = r.RelatedItemId ?? 0,
             ParentId = r.ItemId,
             Name = r.RelatedItem != null ? r.RelatedItem.Name : "",
             TypeId = r.RelatedItem != null ? r.RelatedItem.ItemTypeId : 0,
             TypeName = r.RelatedItem != null ? r.RelatedItem.ItemType.Name : "",
           }).ToList(),
         Props = !includeProps ? null : i.Properties.OrderBy(p => p.Rank).Select(p => new PropSummaryDto {
           Id = p.Id,
           Name = p.Name,
           Value = (p.EditorTypeId != null && ((WeEditorType)p.EditorTypeId) == WeEditorType.Password) ? "********" : p.Value ?? "",
           DataType = p.ValueType == null
             ? null : ((WeDataType)p.ValueType.Id).ToString(),
           EditorType = p.Editor == null ? null : p.Editor.Name,
           ReferenceType = p.ReferenceItemType == null
             ? null : p.ReferenceItemType.Name,
           Rank = p.Rank
         }).ToList()

       })
       .FirstOrDefaultAsync(cancellationToken);

      if (result != null && result.TypeId.IsMethodCodeType()) {
        var codeProps = await context.BuildMethod(result.Id, cancellationToken);
        if (codeProps != null) {
          var code = codeProps.MethodSignature + "{" + Environment.NewLine + Cx.MethodStartMarker + Environment.NewLine
            + codeProps.MethodBody + Environment.NewLine + Cx.MethodEndMarker;
          result.Content = code;
        }
      }

      if (nodesUp && result != null) {
        result = await context.LoadSummaryRecursively(result, includeProps, cancellationToken);
      }

      return result;
    }

    private static readonly int[] SystemTypeIds = [
       // (int)WeItemType.HarnessAppSessionModel,        
        (int)WeItemType.LibPackageRefModel,
    ];

    public static int GetResponseLength(this ItemSummaryDto summary) {
      if (summary == null) throw new ArgumentNullException(nameof(summary));
      return McpOpResult.CreateSuccess("getSummaryById", summary).McpLength();      
    }

    public static async Task<ItemSummaryDto> LoadSummaryRecursively(this FabricDbContext context,
      ItemSummaryDto itemSummary, bool includeProps = true,
      CancellationToken cancellationToken = default) {
      if (itemSummary == null) throw new ArgumentNullException(nameof(itemSummary));

      var children = await context.Items
        .AsNoTracking()
        .Where(i => i.Id == itemSummary.Id && i.IsActive)
        .SelectMany(i => i.Relations)
        .Where(r => r.RelatedItem != null
          && r.RelatedItem.IsActive
          && !SystemTypeIds.Contains(r.RelatedItem.ItemTypeId))
        .Select(r => new ItemSummaryDto {
          Id = r.RelatedItemId ?? 0,
          ParentId = r.ItemId,
          Rank = r.Rank != null ? r.Rank.Value : 0,
          Name = r.RelatedItem != null ? r.RelatedItem.Name : "",
          TypeId = r.RelatedItem != null ? r.RelatedItem.ItemTypeId : 0,
          TypeName = r.RelatedItem != null ? r.RelatedItem.ItemType.Name : "",
          Content = r.RelatedItem != null && r.RelatedItem.ItemTypeId.IsContentType()
             ? r.RelatedItem.Description : null,
          Props = !includeProps ? null : r.RelatedItem != null
            ? r.RelatedItem.Properties.OrderBy(p => p.Rank).Select(p => new PropSummaryDto {
              Id = p.Id,
              Name = p.Name,
              Value = (p.EditorTypeId != null && ((WeEditorType)p.EditorTypeId) == WeEditorType.Password) ? "********" : p.Value ?? "",
              DataType = p.ValueType == null ? null : ((WeDataType)p.ValueType.Id).ToString(),
              EditorType = p.Editor == null ? null : p.Editor.Name,
              ReferenceType = p.ReferenceItemType == null ? null : p.ReferenceItemType.Name,
              Rank = p.Rank
            }).ToList()
        : new List<PropSummaryDto>()
        })
        .ToListAsync(cancellationToken);

      itemSummary.Nodes = children;
      itemSummary.NodesUp = true;

      string? code = null;
      if (itemSummary.TypeId.IsMethodCodeType()) {
        var codeProps = await context.BuildMethod(itemSummary.Id, cancellationToken);
        if (codeProps != null) {
          code = codeProps.MethodSignature + $"{{" + Environment.NewLine + Cx.MethodStartMarker + Environment.NewLine
            + codeProps.MethodBody + Environment.NewLine + Cx.MethodEndMarker;
          itemSummary.Content = code;
        }
      }
      // thinking only show 1 layer of grand kids per nodes up.
      // foreach (var child in itemSummary.Nodes) {
      //   await context.LoadSummaryRecursively(child, includeProps, cancellationToken);
      // }

      return itemSummary;
    }



    // Attempt to fit the summary item with its children into the maxChars budget.
    // Properties cannont be trimmed since no way to request them in pieces. 
    // When too big directs to use  moreNodes mcp tool, so we can trim after first 3 and notify in the contentHint for the item.
    public static void FitToBudget(this ItemSummaryDto r) {

      var itemContentLength = r.Content?.Length ?? 0;
      var summaryLength = r.GetResponseLength();
      if (summaryLength <= Cx.resultMcpMaxCharLength) return;  // base case it fits, no trimming needed.      

      var PropLength = (r.Props != null) ? r.Props.ToMcpJson().Length : 0;
      var WorkingBudget = Cx.resultMcpMaxCharLength - PropLength;
      var ChildBudget = WorkingBudget / 2;  // 1/2 for the children, 1/2 for the parent item.
      var ChildCount = r.Nodes?.Count ?? 0;      

      // Keep the originals so every round cuts from the full content.
      var originals = new Dictionary<ItemSummaryDto, string>();
      if (r.Content != null) originals[r] = r.Content;
      foreach (var c in r.Nodes ?? []) if (c.Content != null) originals[c] = c.Content;

      string childAlso = "";
      if ((ChildCount > 0) && (ChildBudget / ChildCount < 100)) {
        // less that 100 chars per child, so remove content and props.
        foreach (var c in r.Nodes ?? []) {
          c.Props = null;
          if (!originals.TryGetValue(c, out var cFull)) continue;
          c.Lines = CountLines(cFull);
          c.Content = null;
          c.ParentId = null;
          c.Also = null;
          c.NodesUp = null;
        }
        childAlso = $"Children props, content omitted.";
      } else if ((ChildCount > 0) && (ChildBudget / ChildCount < 1000)) {
        foreach (var c in r.Nodes ?? []) {
          c.Props = null;
          c.ParentId = null;
          c.NodesUp = null;
          if (!originals.TryGetValue(c, out var cFull)) continue;
          c.Lines = CountLines(cFull);          
          c.ApplyContentWindow(cFull, 400, 100);          
        }
        childAlso = $"Children props omitted.";
      } else {
        foreach (var c in r.Nodes ?? []) {
          c.Props = null;
          c.ParentId = null;
          c.NodesUp = null;
          if (!originals.TryGetValue(c, out var cFull)) continue;
          c.Lines = CountLines(cFull);          
          c.ApplyContentWindow(cFull, 400, 500);                    
        }
        childAlso = $"Children props omitted.";
      }

      summaryLength = r.GetResponseLength();
      if (summaryLength <= Cx.resultMcpMaxCharLength) return; 
      
      var overBudget = summaryLength - Cx.resultMcpMaxCharLength;

      if (overBudget < itemContentLength && originals.TryGetValue(r, out var rFull)) {        
        var est = Math.Max(1000, itemContentLength - overBudget);
        for (int i = 0; i < 3; i++) {
          r.ApplyContentWindow(rFull, Cx.resultMcpMaxLines, est);
          var over = r.GetResponseLength() - Cx.resultMcpMaxCharLength;
          if (over <= 0) return;
          est = Math.Max(1000, est - over - 200);   // small margin for escaping
        }
        return;
      } else {        
        if (originals.TryGetValue(r, out var rtFull)) {
          r.Lines = CountLines(rtFull);
          r.Content = null;
          r.Also = childAlso+$" Content omitted, use getContentLines.";
        }
      }

      // Still over: cap the child list.
      if (r.Nodes is { Count: > 0 } && r.GetResponseLength() > Cx.resultMcpMaxCharLength) {
        var total = r.Nodes.Count;
        var keep = total;
        while (keep > 1 && r.GetResponseLength() > Cx.resultMcpMaxCharLength) {
          keep = Math.Max(1, 3 * keep / 4);
          r.Nodes = r.Nodes.Take(keep).ToList();
        }
        r.Also = (r.Also + $" Showing kids 1-{keep} of {total}. Use moreNodes(itemId: {r.Id}, start: {keep + 1}) for more.").Trim();
      }


    }




    // Window from the given original; metadata always describes the full content.
    public static void ApplyContentWindow(this ItemSummaryDto s, string original, int maxLines, int maxChars) {
      var lines = original.Split('\n');
      s.Lines = lines.Length;
      s.ContentHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(original)))[..16];
      if (lines.Length <= maxLines && (s.Content?.Length ?? 0) <= maxChars) return;

      var sb = new StringBuilder();
      var shown = 0;
      foreach (var line in lines) {
        if (shown >= maxLines || sb.Length + line.Length + 1 > maxChars) break;
        sb.Append(line).Append('\n');
        shown++;
      }
      if (shown == 0) { sb.Append(original, 0, maxChars); }   // a single huge line (minified JSON)
      s.Content = sb.ToString();
      s.Shown = shown;
      s.Also = $"Cut at {shown} of {lines.Length}. " +
               $"use getContentLines(itemId: {s.Id}, startLine: {shown + 1}, count: 200).";
    }

    public static int CountLines(string content) => content.Split('\n').Length;


    public static async Task<ItemSummaryDto> ToSummary(
     this FabricDbContext context,
     ItemDto item,
     bool includeContent,            // no default — forces a decision at all 35 callers
     CancellationToken cancellationToken = default) {
      if (item == null) throw new ArgumentNullException(nameof(item));

      string? code = null;
      if (includeContent && item.ItemTypeId.IsMethodCodeType()) {   // gate the BuildMethod call too
        var codeProps = await context.BuildMethod(item.Id, cancellationToken);
        if (codeProps != null) {
          code = codeProps.MethodSignature + "{" + Environment.NewLine + Cx.MethodStartMarker + Environment.NewLine
            + codeProps.MethodBody + Environment.NewLine + Cx.MethodEndMarker;
        }
      }

      var result = new ItemSummaryDto {
        Id = item.Id,
        Name = item.Name,
        TypeId = item.ItemTypeId,
        TypeName = item.ItemTypeName ?? "",
        ParentId = item.IncomingRelations.Select(r => r.ItemId).FirstOrDefault(parentId => parentId != item.Id),
        Rank = item.IncomingRelations.FirstOrDefault( r => r.ItemId != item.Id )?.Rank ?? 1,
        Content = includeContent
            ? (item.ItemTypeId.IsContentType() ? item.Description
               : item.ItemTypeId.IsMethodCodeType() ? code : null)
            : null,
        Data = item.ItemTypeId.IsDataType() && (!string.IsNullOrEmpty(item.Data)) && (item.Data != "{}") ? item.Data : null,
        Props = item.Properties.OrderBy(p => p.Rank).Select(p => new PropSummaryDto {
          Id = p.Id,
          Name = p.Name,
          Value = (p.EditorTypeId != null && ((WeEditorType)p.EditorTypeId) == WeEditorType.Password) ? "********" : p.Value ?? "",
          DataType = p.ValueType == null ? null : ((WeDataType)p.ValueType.Id).ToString(),
          EditorType = p.Editor == null ? null : p.Editor.Name,
          ReferenceType = p.ReferenceItemType == null ? null : p.ReferenceItemType.Name,
          Rank = p.Rank
        }).ToList()
      };

      if (result != null && result.Content != null) {                
        result.FitToBudget();       
      }

      return result!;

    }

  }
}
