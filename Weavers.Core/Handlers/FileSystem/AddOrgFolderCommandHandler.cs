using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.FileSystem {

  public record AddOrgFolderCommand(int parentId, string name) : IMcpRequest, IRequest<ItemDto?>;
  public class AddOrgFolderCommandHandler : IRequestHandler<AddOrgFolderCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddOrgFolderCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }
    public async Task<ItemDto?> Handle(AddOrgFolderCommand request, CancellationToken cancellationToken) {
      var item = await _context.GetItemDtoById(request.parentId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.parentId} not found.");
      if (!item.ItemTypeId.IsFolderType()) throw new InvalidOperationException($"Item with ID {request.parentId} is not a valid folder parent.");
      
      string name = request.name;
      if (string.IsNullOrWhiteSpace(request.name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(item.Id)) + 1;
        name = $"Folder {nextRank}";
      }
      var newSubItem = await _mediator.Send(new CreateRelatedItemCommand(item.Id, 
        (int)WeRelationTypes.Contains, (int)WeItemType.ProjectFolderModel, name, "", "{}"));

      if (newSubItem == null) {
        throw new InvalidOperationException("Failed to create new subfolder item.");
      }
      var rootFolderProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRelativeFolder);
      if (rootFolderProperty != null && string.IsNullOrEmpty(rootFolderProperty.Value)) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        rootFolderProperty.Value = Path.Combine(parentFolderPath, newSubItem.Name.UrlSafe());
        await rootFolderProperty.SaveProp(newSubItem, _mediator);
      }

      return newSubItem;
    }
  }
}
