using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TheLoomApp.Models;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Rss;

namespace TheLoomApp.Extensions {
  public static class TvRssExts {

    public static async Task AddRssFolder(this TreeView _tv, IMediator mediator, string name) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || !item.IsValidRssFolderParent()) { 
        throw new InvalidOperationException("Invalid item type for adding an RSS folder.");
      }
      var newSubItem = await mediator.Send(new AddRssFolderCommand(item.Id, name));
      if (newSubItem == null) { 
        throw new Exception("Failed to add new RSS folder.");
      }
      await _tv.AddNewItem(newSubItem);
    }

    public static async Task AddRssChannel(this TreeView _tv, IMediator mediator, string name, string channelUrl ) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || item.ItemTypeId != (int)WeItemType.RssFolderModel) { 
        throw new InvalidOperationException("Invalid item type for adding an RSS channel.");
      }
      var newSubItem = await mediator.Send(new AddRssChannelCommand(item.Id, name, channelUrl));
      if (newSubItem == null) { throw new Exception("Failed to add new RSS channel."); }
      await _tv.AddNewItem(newSubItem);
    }

    public static async Task RssResyncChannel(this TreeView _tv, IMediator mediator) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || item.ItemTypeId != (int)WeItemType.RssChannelModel) { 
        throw new InvalidOperationException("Invalid item type for resyncing an RSS channel.");
      }
      var updatedChannelItem = await mediator.Send(new RssResyncChannelCommand(item.Id));
    }

    public static async Task AddLinkedHtml(this TreeView _tv, IMediator mediator, string name, string? channelUrl = null) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || item.ItemTypeId != (int)WeItemType.RssFolderModel) { 
        throw new InvalidOperationException("Invalid item type for adding a linked HTML.");
      }
      var newSubItem = await mediator.Send(new AddLinkedHtmlCommand(item.Id, name, channelUrl ?? ""));
      if (newSubItem == null) { 
        throw new Exception("Failed to add new linked HTML.");
      }
      await _tv.AddNewItem(newSubItem);
    }

    public static async Task RssResolveLink(this TreeView _tv, IMediator mediator, CancellationToken ct = default) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || (
        item.ItemTypeId != (int)WeItemType.RssItemModel && item.ItemTypeId != (int)WeItemType.RssLinkedHtmlModel)
      ) { 
        throw new InvalidOperationException("Invalid item type for resolving an RSS link.");
      }
      var updatedChannelItem = await mediator.Send(new ResolveLinkCommand(item.Id), ct);
    }
    public static async Task RssExtractLinks(this TreeView _tv, IMediator mediator, CancellationToken ct = default) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || (
        item.ItemTypeId != (int)WeItemType.RssItemModel && item.ItemTypeId != (int)WeItemType.RssLinkedHtmlModel)
      ) { 
        throw new InvalidOperationException("Invalid item type for extracting RSS links.");
      }
      var updatedChannelItem = await mediator.Send(new RssExtractLinksCommand(item.Id), ct);
    }
  }
}
