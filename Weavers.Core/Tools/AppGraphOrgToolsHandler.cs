using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Weavers.Core.Constants;
using Weavers.Core.Extensions;
using Weavers.Core.Models;
using Weavers.Core.Handlers.Agents;
using Weavers.Core.Handlers.FileSystem;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Rss;

namespace Weavers.Core.Tools {
  public interface IAppGraphOrgToolsHandler {
    Task<string> AddOrgDeskRole(int orgDeskRolesId, string roleName);
    Task<string> AddOrgDesk(int workGroupItemId, string deskName);
    Task<string> AddDeskTodo(int orgDeskId, string todoName, int? refId, string? promptTemplate);
    Task<string> AddDigitalOperator(int parentItemId, string operatorName);
    Task<string> AddOrgFolder(int parentItemId, string subFolderName);
    Task<string> AddOrgFile(int folderItemId, string fileName, string fileContent);

    Task<string> AddRssFolder(int parentItemId, string subFolderName);
    Task<string> AddRssChannel(int folderItemId, string channelName, string channelUrl);
    Task<string> RssResyncChannel(int rssChannelId);
    Task<string> RssResolveLink(int rssLinkedHtmlItemId);
    Task<string> RssExtractLinks(int rssLinkedHtmlItemId);

    Task<string> AppendGuildNote(int rssItemId, string noteContent);
    Task<string> UpdateGuildNote(int rssItemId, string noteContent);
    Task<string> ArchiveItem(int itemId);
    Task<string> UnarchiveItem(int itemId);

  }
  public class AppGraphOrgToolsHandler : IAppGraphOrgToolsHandler {
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AppGraphOrgToolsHandler> _logger;

    public AppGraphOrgToolsHandler(IServiceScopeFactory scopeFactory, ILogger<AppGraphOrgToolsHandler> logger) {
      _scopeFactory = scopeFactory;
      _logger = logger;
    }

    public async Task<string> AddOrgDeskRole(int orgDeskRolesId, string roleName) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var addedItem = await service.Send(new AddOrgDeskRoleCommand(orgDeskRolesId, roleName));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddOrgDeskRole, orgDeskRolesId);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddOrgDeskRole, await context.ToSummary(addedItem, false));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddOrgDeskRole, orgDeskRolesId, $"Failed to add role {roleName} to parent item with ID {orgDeskRolesId}");
      }
    }

    public async Task<string> AddOrgDesk(int workGroupItemId, string deskName) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var addedItem = await service.Send(new AddOrgDeskCommand(workGroupItemId, deskName));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddOrgDesk, workGroupItemId);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddOrgDesk, await context.ToSummary(addedItem, false));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddOrgDesk, workGroupItemId, $"Failed to add desk {deskName} to parent item with ID {workGroupItemId}");
      }
    }

    public async Task<string> AddDeskTodo(int orgDeskId, string todoName, int? refId, string? promptTemplate) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();        
        var addedItem = await service.Send(new AddDeskTodoCommand(orgDeskId, todoName, refId ?? 0, promptTemplate ?? ""));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddDeskTodo, orgDeskId);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddDeskTodo, await context.ToSummary(addedItem, false));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddDeskTodo, orgDeskId, $"Failed to add todo {todoName} to parent item with ID {orgDeskId}");
      }
    }

    public async Task<string> AddDigitalOperator(int parentItemId, string operatorName) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var addedItem = await service.Send(new AddDigitalOperatorCommand(parentItemId, operatorName));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddDigitalOperator, parentItemId);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddDigitalOperator, await context.ToSummary(addedItem, false));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddDigitalOperator, parentItemId, $"Failed to add digital operator {operatorName} to parent item with ID {parentItemId}");
      }
    }
    public async Task<string> AddOrgFolder(int parentItemId, string subFolderName) {
      try {

        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var addedItem = await service.Send(new AddOrgFolderCommand(parentItemId, subFolderName));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddOrgFolder, parentItemId);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddOrgFolder, await context.ToSummary(addedItem, false));
        return opResult.ToString();

      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddOrgFolder, parentItemId, $"Failed to add folder {subFolderName} to parent item with ID {parentItemId}");
      }
    }
    public async Task<string> AddOrgFile(int folderItemId, string fileName, string fileContent) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var addedItem = await service.Send(new AddOrgFileCommand(folderItemId, fileName, fileContent));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddOrgFile, folderItemId);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddOrgFile, await context.ToSummary(addedItem, true));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddOrgFile, folderItemId, $"Failed to add file {fileName} to parent item with ID {folderItemId}");
      }
    }

    public async Task<string> AddRssFolder(int parentItemId, string subFolderName) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var addedItem = await service.Send(new AddRssFolderCommand(parentItemId, subFolderName));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddRssFolder, parentItemId);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddRssFolder, await context.ToSummary(addedItem, false));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddRssFolder, parentItemId, $"Failed to add RSS folder {subFolderName} to parent item with ID {parentItemId}");
      }
    }
    public async Task<string> AddRssChannel(int parentItemId, string channelName, string channelUrl) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var addedItem = await service.Send(new AddRssChannelCommand(parentItemId, channelName, channelUrl));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddRssChannel, parentItemId);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddRssChannel, await context.ToSummary(addedItem, false));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddRssChannel, parentItemId, $"Failed to add RSS channel {channelName} to parent item with ID {parentItemId}");
      }
    }

    public async Task<string> RssResyncChannel(int rssChannelId) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var resyncResult = await service.Send(new RssResyncChannelCommand(rssChannelId));
        if (resyncResult == null) return _logger.DefaultAddEmptyMessage(Cx.CmdRssResyncChannel, rssChannelId);
        var summary = await context.ToSummary(resyncResult, false);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdRssResyncChannel, summary);
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdRssResyncChannel, rssChannelId, $"Failed to resync RSS channel with ID {rssChannelId}");
      }
    }

    public async Task<string> RssResolveLink(int rssLinkedHtmlItemId) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();        
        var resolveResult = await service.Send(new ResolveLinkCommand(rssLinkedHtmlItemId));
        if (resolveResult == null) return _logger.DefaultAddEmptyMessage(Cx.CmdRssResolveLink, rssLinkedHtmlItemId);
        var summary = await context.ToSummary(resolveResult, true);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdRssResolveLink, summary);
        return opResult.ToString();
      } catch (Exception ex) { 
        return ex.ToOpResult(_logger, Cx.CmdRssResolveLink, rssLinkedHtmlItemId, $"Failed to resolve RSS link with ID {rssLinkedHtmlItemId}");
      }
    }

    public async Task<string> RssExtractLinks(int rssLinkedHtmlItemId) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();        
        var extractResult = await service.Send(new RssExtractLinksCommand(rssLinkedHtmlItemId));
        if (extractResult == null) return _logger.DefaultAddEmptyMessage(Cx.CmdRssExtractLinks, rssLinkedHtmlItemId);
        var summary = await context.ToSummary(extractResult, false);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdRssExtractLinks, summary);
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdRssExtractLinks, rssLinkedHtmlItemId, $"Failed to extract RSS links from item with ID {rssLinkedHtmlItemId}");
      }
    }


    public async Task<string> AppendGuildNote(int rssItemId, string noteContent) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        
        var extractResult = await service.Send(new AppendGuildNoteCommand(rssItemId, noteContent));
        if (extractResult == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAppendGuildNote, rssItemId);
        var summary = await context.ToSummary(extractResult, false);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAppendGuildNote, summary);
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAppendGuildNote, rssItemId, $"Failed to append to guild note property with ID {rssItemId}");
      }
    }

    public async Task<string> UpdateGuildNote(int rssItemId, string noteContent) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();

        var extractResult = await service.Send(new UpdateGuildNoteCommand(rssItemId, noteContent));
        if (extractResult == null) return _logger.DefaultAddEmptyMessage(Cx.CmdUpdateGuildNote, rssItemId);
        var summary = await context.ToSummary(extractResult, false);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdUpdateGuildNote, summary);
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdUpdateGuildNote, rssItemId, $"Failed to update guild note property with ID {rssItemId}");
      }
    }

    public async Task<string> ArchiveItem(int itemId) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();        
        var archiveResult = await service.Send(new ArchiveItemCommand(itemId, true)); 
        var summary = archiveResult ? "Archived" : "Failed to archive";
        var opResult = McpOpResult.CreateSuccess(Cx.CmdArchiveItem, summary);
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdArchiveItem, itemId, $"Failed to archive item with ID {itemId}");
      }
    }

    public async Task<string> UnarchiveItem(int itemId) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMediator>();        
        var unarchiveResult = await service.Send(new ArchiveItemCommand(itemId, false));
        var summary = unarchiveResult ? "Unarchived" : "Failed to unarchive";
        var opResult = McpOpResult.CreateSuccess(Cx.CmdUnarchiveItem, summary);
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdUnarchiveItem, itemId, $"Failed to unarchive item with ID {itemId}");
      }
    }   


  }
}
