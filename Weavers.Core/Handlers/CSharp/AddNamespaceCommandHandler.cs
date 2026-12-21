using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.CSharp {
  public record AddNamespaceCommand(int parentItemId, string namespaceName) : IMcpRequest, IRequest<ItemDto?>;
  public class AddNamespaceCommandHandler : IRequestHandler<AddNamespaceCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddNamespaceCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddNamespaceCommand request, CancellationToken cancellationToken) {
      var item = await _context.GetItemDtoById(request.parentItemId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.parentItemId} not found.");

      if (item.ItemTypeId != (int)WeItemType.NamespaceModel  && item.ItemTypeId != (int)WeItemType.LibraryModel ) {
        throw new InvalidOperationException($"parent with ID {request.parentItemId} is not a item of type LibraryModel or NamespaceModel.");
      }

      var name = request.namespaceName;
      if (string.IsNullOrEmpty(name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(item.Id)) + 1;
        name = $"Namespace{nextRank}";
      }      

      var newSubItem = await _mediator.Send( new CreateRelatedItemCommand(item.Id, 
        (int)WeRelationTypes.Contains, (int)WeItemType.NamespaceModel, name, "", "{}"));

      if (newSubItem == null) {
        throw new InvalidOperationException($"Failed to create new namespace item under parent with ID {request.parentItemId}.");
      }

      var rootFolderProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      if (rootFolderProperty != null) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var newFolderName = newSubItem.Name.UrlSafe();
        var fullPath = Path.Combine(parentFolderPath, newFolderName);
        if (rootFolderProperty.Value != fullPath) {
          rootFolderProperty.Value = fullPath;
          await rootFolderProperty.SaveProp(newSubItem, _mediator);
        }
      }

      var rootNamespaceProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNamespace);
      if (rootNamespaceProperty != null) {
        string newNamespace = item.ResolveItemsNamespace("NoParentNamespace");
        rootNamespaceProperty.Value = newNamespace + "." + newSubItem.Name.NameSafe();
        await rootNamespaceProperty.SaveProp(newSubItem, _mediator);
      }

      return await _context.GetItemDtoById(newSubItem.Id);
    }


  }
}
