using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.CSharp {

  public record AddDiModelCommand(int libraryId, bool hasDbContext) : IMcpRequest, IRequest<ItemDto?>;

  public class AddDiModelCommandHandler : IRequestHandler<AddDiModelCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddDiModelCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddDiModelCommand request, CancellationToken cancellationToken) {

      var item = await _context.GetItemDtoById(request.libraryId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.libraryId} not found.");
      if (item.ItemTypeId != (int)WeItemType.LibraryModel) {
        throw new InvalidOperationException($"Item with ID {request.libraryId} is not a item of type LibraryModel.");
      }

      var nextRank = await _mediator.Send(new GetNextItemRankQuery(item.Id)) + 1;
      var name = $"DiModel{nextRank}";     

      var newSubItem = await _mediator.Send( new CreateRelatedItemCommand(item.Id, 
        (int)WeRelationTypes.Contains, (int)WeItemType.DependencyInjectionModel, name, "", "{}"));

      if (newSubItem == null) {
        throw new InvalidOperationException($"Failed to create new DI model item under library with ID {request.libraryId}.");
      }
      int newId = newSubItem.Id;

      var rootFolderProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      if (rootFolderProperty != null) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var fileName = "DependencyInjection.cs";
        var fullPath = Path.Combine(parentFolderPath, fileName);
        rootFolderProperty.Value = fullPath;
        await rootFolderProperty.SaveProp(newSubItem, _mediator);
      }

      var rootNamespaceProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNamespaceRoot);
      if (rootNamespaceProperty != null ) {
        rootNamespaceProperty.Value = item.ResolveItemsNamespace("NoParentNamespace");
        await rootNamespaceProperty.SaveProp(newSubItem, _mediator);
      }

      var mediatorProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItHasMediator);
      if (mediatorProp != null) {
        mediatorProp.Value = "1";
        newSubItem = await _mediator.UpdateItemProp(newSubItem, mediatorProp);
      }

      var dbContextProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItHasDbContext);
      if (dbContextProp != null) {
        dbContextProp.Value = request.hasDbContext ? "0" : "1";
        newSubItem = await _mediator.Send(new UpdateItemPropertyCommand(dbContextProp.Id, dbContextProp.Value));
      }

      return await _mediator.Send(new GetItemByIdQuery(newId));
    }


  }
}
