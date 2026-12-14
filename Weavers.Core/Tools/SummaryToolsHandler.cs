using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Weavers.Core.Handlers.ItemSummaries;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.ItemTypes;
using Weavers.Core.Extensions;
using MediatR;
using Weavers.Core.Models;
using System.Text.Json;
using Weavers.Core.Enums;
using Weavers.Core.Handlers.Documentation;
using Weavers.Core.Constants;


namespace Weavers.Core.Tools {

  public interface ISummaryToolsHandler {

    Task<string> Help();
    Task<string> ListProjects(); 
    Task<string> Search(string searchTerms, int byType = 0, int maxResults = 10);
    Task<string> GetSummaryDtoById(int id, bool nodesUp = false, bool includeProps = true);
    Task<string> GetContentLines(int itemId, int startLine, int count);
    Task<string> ReplaceContent(int itemId, string oldText, string newText, string expectedHash);
    Task<string> GetSummaryByIdRecursive(int id);
    Task<string> GetTypeDetails(int itemTypeId = 0);
    Task<string> UpdateItemName(int id, string name);
    Task<string> UpdateItemContent(int id, string content);
    Task<string> DeleteItemContentLines(int id, int startLine, int endLine, string expectedHash);
    Task<string> AppendItemContent(int id, string content);
    Task<string> UpdateItemProperty(int itemPropertyId, string propertyValue);
    Task<string> DuplicateItem(int id);
  }

  public class SummaryToolsHandler : ISummaryToolsHandler {
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<SummaryToolsHandler> _logger;

    public SummaryToolsHandler(IServiceScopeFactory serviceScopeFactory, ILogger<SummaryToolsHandler> logger) {
      _serviceScopeFactory = serviceScopeFactory;
      _logger = logger;
    }

    public async Task<string> Help() {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var helpText = await mediator.Send(new HelpQuery(null));        
        var opResult = McpOpResult.CreateSuccess("Help", helpText);
        return JsonSerializer.Serialize(opResult);
      } catch (Exception ex) {
        _logger.LogError(ex, "Error retrieving help");
        var opResult = McpOpResult.CreateFailure("Help", "Failed to retrieve help", ex);
        return JsonSerializer.Serialize(opResult);
      }
    }

    public async Task<string> ListProjects() {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var ItemDtoList = await mediator.Send(new GetRootProjectsQuery());
        List<ItemSummaryDto> result = new List<ItemSummaryDto>();
        foreach (var item in ItemDtoList) {
          result.Add(await context.ToSummary(item, false));
        }
        var opResult = McpOpResult.CreateSuccess(Cx.CmdListProjects, result);
        return JsonSerializer.Serialize(opResult);
      } catch (Exception ex) {
        _logger.LogError(ex, "Error listing projects");
        var opResult = McpOpResult.CreateFailure(Cx.CmdListProjects, "Failed to list projects", ex);
        return JsonSerializer.Serialize(opResult);
      }
    }

    public async Task<string> Search(string searchTerms, int byType = 0, int maxResults = 10) {
      try {
        if (string.IsNullOrWhiteSpace(searchTerms)) {
          var invalidResult = McpOpResult.CreateFailure("Search", "searchTerms cannot be empty.");
          return JsonSerializer.Serialize(invalidResult);
        }
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var query = new SearchSummaryQuery(searchTerms, byType, maxResults);
        var result = await mediator.Send(query);
        if (result == null) {
          var notFoundResult = McpOpResult.CreateFailure("Search", $"No summary found for query {searchTerms}");
          return JsonSerializer.Serialize(notFoundResult);
        }
        var opResult = McpOpResult.CreateSuccess("Search", result);
        return JsonSerializer.Serialize(opResult);
      } catch (Exception ex) {
        _logger.LogError(ex, $"Error searching for query {searchTerms}", searchTerms);
        var opResult = McpOpResult.CreateFailure("Search", $"Failed searching for query {searchTerms}", ex);
        return JsonSerializer.Serialize(opResult);
      }
    }

    public async Task<string> GetSummaryDtoById(int id, bool nodesUp = false, bool includeProps = true) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var query = new GetSummaryByIdQuery(id, nodesUp, includeProps);
        var result = await mediator.Send(query);
        if (result == null) {
          var notFoundResult = McpOpResult.CreateFailure("GetSummaryById", $"No summary found for id {id}");
          return JsonSerializer.Serialize(notFoundResult);
        }
        var opResult = McpOpResult.CreateSuccess("GetSummaryById", result);
        return JsonSerializer.Serialize(opResult);
      } catch (Exception ex) {
        _logger.LogError(ex, "Error retrieving summary by id");
        var opResult = McpOpResult.CreateFailure("GetSummaryById", "Failed to retrieve summary by id", ex);
        return JsonSerializer.Serialize(opResult);
      }
    }

    public async Task<string> GetContentLines(int itemId, int startLine, int count) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var query = new GetContentLinesQuery(itemId, startLine, count);
        var result = await mediator.Send(query);
        if (result == null) {
          var notFoundResult = McpOpResult.CreateFailure("GetContentLines", $"No content lines found for item id {itemId}");
          return JsonSerializer.Serialize(notFoundResult);
        }
        return JsonSerializer.Serialize(result);
      } catch (Exception ex) {
        _logger.LogError(ex, $"Error retrieving content lines for item id {itemId}", itemId);
        var opResult = McpOpResult.CreateFailure("GetContentLines", $"Failed to retrieve content lines for item id {itemId}", ex);
        return JsonSerializer.Serialize(opResult);
      }
    }

    public async Task<string> ReplaceContent(int itemId, string oldText, string newText, string expectedHash) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var query = new ReplaceContentCommand(itemId, oldText, newText, expectedHash);
        var result = await mediator.Send(query);
        if (result == null) {
          var notFoundResult = McpOpResult.CreateFailure("ReplaceContent", $"No content found for item id {itemId}");
          return JsonSerializer.Serialize(notFoundResult);
        }
        return JsonSerializer.Serialize(result);
      } catch (Exception ex) {
        _logger.LogError(ex, $"Error replacing content for item id {itemId}", itemId);
        var opResult = McpOpResult.CreateFailure("ReplaceContent", $"Failed to replace content for item id {itemId}", ex);
        return JsonSerializer.Serialize(opResult);
      }
    }

    public async Task<string> GetSummaryByIdRecursive(int id) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var query = new GetSummaryByIdQuery(id, true, true);
        var result = await mediator.Send(query);
        if (result == null) {
          var notFoundResult = McpOpResult.CreateFailure("GetClassSummaryById", $"No summary found for id {id}");
          return JsonSerializer.Serialize(notFoundResult);
        }
        if (result.TypeId == (int)WeItemType.ClassModel || result.TypeId == (int)WeItemType.EntityClassModel) {
          result = await mediator.Send(new LoadSummaryRecursivlyQuery(result.Id));
        }
        var opResult = McpOpResult.CreateSuccess("GetSummaryByIdRecursive", result);
        return JsonSerializer.Serialize(opResult);
      } catch (Exception ex) {
        _logger.LogError(ex, "Error retrieving summary by id recursively");
        var opResult = McpOpResult.CreateFailure("GetSummaryByIdRecursive", "Failed to retrieve summary by id recursively", ex);
        return JsonSerializer.Serialize(opResult);
      }
    }

    public async Task<string> GetTypeDetails(int itemTypeId = 0) { 
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var query = new GetTypeDetailsQuery(itemTypeId);
        var result = await mediator.Send(query);  
        if (result == null) {
          var notFoundResult = McpOpResult.CreateFailure("GetTypeDetails", $"No type details found for item type id {itemTypeId}");
          return JsonSerializer.Serialize(notFoundResult);
        }
        var opResult = McpOpResult.CreateSuccess("GetTypeDetails", result);
        return JsonSerializer.Serialize(opResult);
      } catch (Exception ex) {
        _logger.LogError(ex, $"Error retrieving type details for item type id {itemTypeId}", itemTypeId);
        var opResult = McpOpResult.CreateFailure("GetTypeDetails", $"Failed to retrieve type details for item type id {itemTypeId}", ex);
        return JsonSerializer.Serialize(opResult);
      }
    }

    public async Task<string> UpdateItemName(int id, string newName) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var item = await mediator.Send(new GetItemByIdQuery(id));
        if (item == null) {
          var notFoundResult = McpOpResult.CreateFailure("UpdateSummary", $"No item found for id {id}");
          return JsonSerializer.Serialize(notFoundResult);
        }
        item.Name = newName;
        var updatedItem = await mediator.Send(item.ToUpdateCmd());
        if (updatedItem == null) {
          var updateFailedResult = McpOpResult.CreateFailure("UpdateSummary", $"Failed to update item with id {id}");
          return JsonSerializer.Serialize(updateFailedResult);
        }
        var opResult = McpOpResult.CreateSuccess("UpdateSummary", await context.ToSummary(updatedItem, false));
        return JsonSerializer.Serialize(opResult);
      } catch (Exception ex) {
        _logger.LogError(ex, "Error updating summary");
        var opResult = McpOpResult.CreateFailure("UpdateSummary", "Failed to update summary", ex);
        return JsonSerializer.Serialize(opResult);
      }

    }

    public async Task<string> UpdateItemContent(int id, string content) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var item = await mediator.Send(new GetItemByIdQuery(id));
        if (item == null) {
          var notFoundResult = McpOpResult.CreateFailure(Cx.CmdUpdateItemContent, $"No item found for id {id}");
          return JsonSerializer.Serialize(notFoundResult);
        }

        if (item.ItemTypeId.IsContentType()) {
          item.Description = content;
        } else if (item.ItemTypeId.IsMethodCodeType()) {
          // Handle method code type update
          item.Description = content.CutMethodMarkers();
        } else {
          var updateFailedResult = McpOpResult.CreateFailure(Cx.CmdUpdateItemContent, "Unsupported item type for content update");
          return JsonSerializer.Serialize(updateFailedResult);
        }

        var updatedItem = await mediator.Send(item.ToUpdateCmd());
        if (updatedItem == null) {
          var updateFailedResult = McpOpResult.CreateFailure(Cx.CmdUpdateItemContent, $"Failed to update item with id {id}");
          return JsonSerializer.Serialize(updateFailedResult);
        }
        var opResult = McpOpResult.CreateSuccess(Cx.CmdUpdateItemContent, await context.ToSummary(updatedItem, true));
        return JsonSerializer.Serialize(opResult);

      } catch (Exception ex) {
        _logger.LogError(ex, "Error updating item content");
        var opResult = McpOpResult.CreateFailure(Cx.CmdUpdateItemContent, "Failed to update item content", ex);
        return JsonSerializer.Serialize(opResult);
      }
    }

    public async Task<string> DeleteItemContentLines(int id, int startLine, int endLine, string expectedHash) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var command = new DeleteContentLinesCommand(id, startLine, endLine, expectedHash);
        var result = await mediator.Send(command);
        if (result == null) {
          var notFoundResult = McpOpResult.CreateFailure(Cx.CmdDeleteItemContentLines, $"No item found for id {id}");
          return JsonSerializer.Serialize(notFoundResult);
        }
        return JsonSerializer.Serialize(result);
      } catch (Exception ex) {
        _logger.LogError(ex, "Error deleting item content lines");
        var opResult = McpOpResult.CreateFailure(Cx.CmdDeleteItemContentLines, "Failed to delete item content lines", ex);
        return JsonSerializer.Serialize(opResult);
      }
    }


    public async Task<string> AppendItemContent(int id, string content) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();

        var item = await mediator.Send(new GetItemByIdQuery(id));
        if (item == null) {
          return JsonSerializer.Serialize(
            McpOpResult.CreateFailure(Cx.CmdAppendItemContent, $"No item found for id {id}"));
        }
        if (!item.ItemTypeId.IsContentType()) {
          return JsonSerializer.Serialize(
            McpOpResult.CreateFailure(Cx.CmdAppendItemContent, "Unsupported item type for content append"));
        }

        const string Sep = "\n\n---\n\n";
        var addition = (content ?? string.Empty).Trim();   // trim in C#, not in the expression tree

        var rows = await context.Items
          .Where(x => x.Id == id && x.ItemTypeId == item.ItemTypeId)   // type predicate in the WHERE
          .ExecuteUpdateAsync(s => s.SetProperty(
            x => x.Description,
            x => x.Description == null || x.Description == ""
              ? addition
              : x.Description + Sep + addition));                      // no leading sep on empty doc

        if (rows == 0) {
          return JsonSerializer.Serialize(
            McpOpResult.CreateFailure(Cx.CmdAppendItemContent, $"No appendable item for id {id}"));
        }

       
        var updatedItem = await context.GetItemDtoById(id);
        if (updatedItem == null) {
          return JsonSerializer.Serialize(
            McpOpResult.CreateFailure(Cx.CmdAppendItemContent, $"Failed to reload item with id {id}"));
        }

        var opResult = McpOpResult.CreateSuccess(Cx.CmdAppendItemContent, await context.ToSummary(updatedItem, true));
        return JsonSerializer.Serialize(opResult);
      } catch (Exception ex) {
        _logger.LogError(ex, "Error appending item content");
        return JsonSerializer.Serialize(
          McpOpResult.CreateFailure(Cx.CmdAppendItemContent, "Failed to append item content", ex));
      }
    }


    public async Task<string> UpdateItemProperty(int itemPropertyId, string propertyValue) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var command = new UpdateItemPropertyCommand(itemPropertyId, propertyValue);
        var result = await mediator.Send(command);
        if (result == null) {
          var notFoundResult = McpOpResult.CreateFailure("UpdateItemProperty", $"No item property found for id {itemPropertyId}");
          return JsonSerializer.Serialize(notFoundResult);
        }
        var opResult = McpOpResult.CreateSuccess("UpdateItemProperty", await context.ToSummary(result, false));
        return JsonSerializer.Serialize(opResult);
      } catch (Exception ex) {
        _logger.LogError(ex, "Error updating item property");
        var opResult = McpOpResult.CreateFailure("UpdateItemProperty", "Failed to update item property", ex);
        return JsonSerializer.Serialize(opResult);
      }
    }

    public async Task<string> DuplicateItem(int id) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var command = new DuplicateItemCommand(id);
        var result = await mediator.Send(command);
        if (result == null) {
          var notFoundResult = McpOpResult.CreateFailure("DuplicateItem", $"No item found for id {id}");
          return JsonSerializer.Serialize(notFoundResult);
        }
        var opResult = McpOpResult.CreateSuccess("DuplicateItem", await context.ToSummary(result, false));
        return JsonSerializer.Serialize(opResult);
      } catch (Exception ex) {
        _logger.LogError(ex, "Error duplicating item");
        var opResult = McpOpResult.CreateFailure("DuplicateItem", "Failed to duplicate item", ex);
        return JsonSerializer.Serialize(opResult);
      }
    }

  }
}
