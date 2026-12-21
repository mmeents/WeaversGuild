using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Rss {
  public record AddRssFolderCommand(int parentId, string name) : IMcpRequest, IRequest<ItemDto?>;

  public class AddRssFolderCommandHandler : IRequestHandler<AddRssFolderCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;

    public AddRssFolderCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddRssFolderCommand request, CancellationToken cancellationToken) {
      var parentItem = await _context.GetItemDtoById(request.parentId);
      if (parentItem == null) throw new InvalidOperationException("Parent folder item not found.");
      if (!parentItem.IsValidRssFolderParent()) throw new InvalidOperationException("Invalid parent folder item.");
      var name = request.name ?? $"RssFolder_{Guid.NewGuid().ToString("N").Substring(0, 8)}";      
      
      var newItem = await _mediator.Send(new CreateRelatedItemCommand(parentItem.Id, 
        (int)WeRelationTypes.Contains, (int)WeItemType.RssFolderModel, name, "", "{}"));

      if (newItem == null) throw new InvalidOperationException("Failed to create new RSS folder item.");

      var rootFolderProperty = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRelativeFolder);
      if (rootFolderProperty != null && string.IsNullOrEmpty(rootFolderProperty.Value)) {
        string parentFolderPath = parentItem.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        rootFolderProperty.Value = Path.Combine(parentFolderPath, newItem.Name.UrlSafe());
        await rootFolderProperty.SaveProp(newItem, _mediator);
      }
      return newItem;
    }

  }
}
