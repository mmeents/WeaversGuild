using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.CSharp {

  public record AddLibraryCommand(int folderId, string libraryName) : IMcpRequest, IRequest<ItemDto?>;

  public class AddLibraryCommandHandler : IRequestHandler<AddLibraryCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddLibraryCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddLibraryCommand request, CancellationToken cancellationToken) {

      var item = await _context.GetItemDtoById(request.folderId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.folderId} not found.");
      if (!item.IsValidFolderParent()) {
        throw new InvalidOperationException($"Item with ID {request.folderId} is not a valid C# project or solution.");
      }
      var name = request.libraryName;
      if (string.IsNullOrEmpty(name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(item.Id)) + 1;
        name = $"Library{nextRank}";
      }

      var newSubItem = await _mediator.Send( new CreateRelatedItemCommand(item.Id, 
        (int)WeRelationTypes.Contains, (int)WeItemType.LibraryModel, name, "", "{}"));

      if (newSubItem == null) {
        throw new InvalidOperationException($"Failed to create new library item under folder with ID {request.folderId}.");
      }

      var rootFolderProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      if (rootFolderProperty != null && string.IsNullOrEmpty(rootFolderProperty.Value)) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var fileName = newSubItem.Name.Contains('.') ? newSubItem.Name : newSubItem.Name.UrlSafe() + ".csproj";
        var fullPath = Path.Combine(parentFolderPath, fileName);
        rootFolderProperty.Value = fullPath;
        await rootFolderProperty.SaveProp(newSubItem, _mediator);
      }

      var rootNamespaceProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNamespaceRoot);
      if (rootNamespaceProperty != null && string.IsNullOrEmpty(rootNamespaceProperty.Value)) {
        rootNamespaceProperty.Value = newSubItem.Name.NameSafe();
        await rootNamespaceProperty.SaveProp(newSubItem, _mediator);
      }

      var newSubSubItem = await _mediator.Send(new AddDiModelCommand(newSubItem.Id, true));

      return await _context.GetItemDtoById(newSubItem.Id) ;
    }


  }
}
