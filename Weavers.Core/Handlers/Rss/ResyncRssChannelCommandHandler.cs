using CodeHollow.FeedReader;
using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Rss {
  public record RssResyncChannelCommand(int rssChannelItemId) : IMcpRequest, IRequest<ItemDto?>;
  public class ResyncRssChannelCommandHandler : IRequestHandler<RssResyncChannelCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public ResyncRssChannelCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(RssResyncChannelCommand request, CancellationToken cancellationToken) {
      var item = await _context.GetItemDtoById(request.rssChannelItemId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.rssChannelItemId} not found.");
      if (item.ItemTypeId != (int)WeItemType.RssChannelModel) 
        throw new InvalidOperationException($"Item with ID {request.rssChannelItemId} is not a valid RSS channel.");

      int rssChannelId = item.Id;
      var ChannelUrlProp = item.Properties.FirstOrDefault(p => p.Name == Cx.ItChannelUrl);
      if (ChannelUrlProp == null || string.IsNullOrEmpty(ChannelUrlProp.Value)) {
        throw new Exception("Channel URL property is missing or empty.");
      }
      var channelUrl = ChannelUrlProp.Value;
      Feed channel = await FeedReader.ReadAsync(channelUrl);
      item.Description = channel.Description;
      item.Name = channel.Title;
      item.WrittenAt = DateTime.UtcNow;
      var updatedItem = await _mediator.Send(item.ToUpdateCmd());
      if (updatedItem == null) {
        throw new Exception("Failed to update RSS channel item.");
      }

      var resyncProp = updatedItem.Properties.FirstOrDefault(p => p.Name == Cx.ItResyncChannel);
      if (resyncProp != null && resyncProp.Value.AsBoolean()) {
        resyncProp.Value = "0";
        await resyncProp.SaveProp(updatedItem, _mediator);
      }
      string parentFolderPath = updatedItem.ResolveParentFolderPath(WeaverExt.AppProjectsPath);

      foreach (var i2 in channel.Items) {
        var searchResults = await _mediator.Send(new GetRssChannelItemByIdPropQuery(rssChannelId, i2.Link));
        if (searchResults.ItemId == null) {

          var newItem = await _mediator.Send(
            new CreateRelatedItemCommand(updatedItem.Id, (int)WeRelationTypes.Contains,
              (int)WeItemType.RssItemModel, i2.Title, i2.Description ?? "", "{}"));

          if (newItem != null) {

            var itsFilePathProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
            if (itsFilePathProp != null && string.IsNullOrEmpty(itsFilePathProp.Value)) {
              
              var fileExt = ".json";
              var filesName = newItem.Name.UrlSafe() + fileExt;
              var fullPath = Path.Combine(parentFolderPath, filesName);
              itsFilePathProp.Value = fullPath;
              await itsFilePathProp.SaveProp(newItem, _mediator);
            }

            var itsLinkProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItHasUrl);
            if (itsLinkProp != null && string.IsNullOrEmpty(itsLinkProp.Value)) {
              itsLinkProp.Value = i2.Link;
              await itsLinkProp.SaveProp(newItem, _mediator);
            }
          }
        }
      }

      var resultItem = await _mediator.Send(new GetItemByIdQuery(rssChannelId, true));
      return resultItem;
    }
  }


}
