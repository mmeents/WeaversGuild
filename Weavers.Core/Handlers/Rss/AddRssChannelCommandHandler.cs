using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Rss {
  public record AddRssChannelCommand(int parentId, string name, string url) : IMcpRequest, IRequest<ItemDto?>;
  public class AddRssChannelCommandHandler : IRequestHandler<AddRssChannelCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddRssChannelCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddRssChannelCommand request, CancellationToken cancellationToken) {

      var item = await _context.GetItemDtoById(request.parentId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.parentId} not found.");
      if (item.ItemTypeId.IsFolderType()) 
        throw new InvalidOperationException($"Item with ID {request.parentId} is not a valid RSS folder parent.");            
      
      var nextRank = 1;
      var name = request.name;
      if (string.IsNullOrEmpty(name)) {
        nextRank = await _mediator.Send(new GetNextItemRankQuery(item.Id)) + 1;
        name = $"Channel {nextRank}";
      }

      var newSubItem = await _mediator.Send(
        new CreateRelatedItemCommand(item.Id, (int)WeRelationTypes.Contains,
          (int)WeItemType.RssChannelModel, name, "", "{}"));

      if (newSubItem == null) {
        throw new InvalidOperationException("Failed to create new RSS channel item.");
      }

      var rootFolderProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRelativeFolder);
      if (rootFolderProperty != null && string.IsNullOrEmpty(rootFolderProperty.Value)) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var fullPath = Path.Combine(parentFolderPath, newSubItem.Name.UrlSafe());
        rootFolderProperty.Value = fullPath;
        await rootFolderProperty.SaveProp(newSubItem, _mediator);
      }

      var channelUrlProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItChannelUrl);
      if (channelUrlProp != null && !string.IsNullOrEmpty(request.url)) {
        channelUrlProp.Value = request.url ?? "";
        await channelUrlProp.SaveProp(newSubItem, _mediator);
      }

      return newSubItem;

    }
  }
}
