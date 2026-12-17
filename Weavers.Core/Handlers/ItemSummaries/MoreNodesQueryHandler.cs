using AngleSharp.Dom;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.ItemSummaries;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.ItemSummaries {

  public record MoreNodesQuery(int ItemId, int Start) : IMcpRequest, IRequest<ItemSummaryDto?>;

  public class MoreNodesQueryHandler : IRequestHandler<MoreNodesQuery, ItemSummaryDto?> {
    private readonly IServiceScopeFactory _serviceScopeFactory;

    private readonly ILogger<MoreNodesQueryHandler> _logger;

    public MoreNodesQueryHandler(IServiceScopeFactory serviceScopeFactory, ILogger<MoreNodesQueryHandler> logger) {
      _serviceScopeFactory = serviceScopeFactory;
      _logger = logger;
    }

    public async Task<ItemSummaryDto?> Handle(MoreNodesQuery request, CancellationToken cancellationToken) {
      try {
        if (request.Start < 1) {
          throw new Exception($"Start index {request.Start} must be greater than or equal to 1 for item id {request.ItemId}");
        }
        using var scope = _serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var r = await dbContext.GetFullSummaryDtoById(request.ItemId, true, false, cancellationToken);
        if (r == null) {          
          throw new Exception($"ItemSummaryDto not found for item id {request.ItemId}");
        }

        var childNodes = r?.Nodes;
        var totalNodes = childNodes?.Count ?? 0;
        if (request.Start > totalNodes) {
          throw new Exception($"Start index {request.Start} exceeds total child nodes {totalNodes} for item id {request.ItemId}");
        }
        var revisedNodes = new List<ItemSummaryDto>();
        var iteration = 1;
        foreach(ItemSummaryDto node in childNodes ?? Enumerable.Empty<ItemSummaryDto>()) {
          if (iteration >= request.Start){            
            node.Lines = CountLines(node.Content ?? string.Empty);
            node.ParentId = null;
            node.Content = null;
            node.Also = null;
            node.NodesUp = null;
            revisedNodes.Add(node);
          }
          iteration++;
        }
        
        if (r != null) {
          revisedNodes = revisedNodes.OrderBy(r => r.Rank).ThenBy(r => r.Id).ToList();
          r.Nodes = revisedNodes;
          r.Content = null;
          var summaryLength = r.GetResponseLength();

          if (summaryLength <= Cx.resultMcpMaxCharLength) {
            r.Also = $"Content and Child Content omitted. Showing {request.Start}-{totalNodes}.";
            return r;
          }

          var total = r.Nodes.Count;
          var keep = total;
          while (keep > 1 && r.GetResponseLength() > Cx.resultMcpMaxCharLength) {
            keep = Math.Max(1, 3 * keep / 4 );
            r.Nodes = r.Nodes.Take(keep).ToList();
          }
          var last = request.Start + keep - 1;
          r.Also = $"Content and Child Content omitted. Showing {request.Start}-{last} of {totalNodes}." +
                   (last < totalNodes ? $" Next: moreNodes(itemId: {r.Id}, start: {last + 1})." : "");          
        }

        return r;
      } catch (Exception ex) {
        _logger.LogError(ex, "Error retrieving more nodes for item id {ItemId}", request.ItemId);
        return null;
      }
    }

    public static int CountLines(string content) => content.Split('\n').Length;

  }
}
