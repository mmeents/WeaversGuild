using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.DepItems;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.CSharp {

  public record AddClassCommand(int parentItemId, string className, bool generateInterface, bool registerDI) : IMcpRequest, IRequest<ItemDto?>;
  public class AddClassCommandHandler : IRequestHandler<AddClassCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddClassCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddClassCommand request, CancellationToken cancellationToken) {

      var item = await _context.GetItemDtoById(request.parentItemId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.parentItemId} not found.");
      if (item.ItemTypeId != (int)WeItemType.NamespaceModel && item.ItemTypeId != (int)WeItemType.LibraryModel) {
        throw new InvalidOperationException($"Parent with ID {request.parentItemId} is not a valid namespace or library model.");
      }
      var name = request.className;
      if (string.IsNullOrEmpty(name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(item.Id)) + 1;
        name = $"Class{nextRank}";
      }

      var newSubItem = await _mediator.Send(new CreateRelatedItemCommand(item.Id,
        (int)WeRelationTypes.Contains, (int)WeItemType.ClassModel, name, "", "{}"));

      if (newSubItem == null) {
        throw new InvalidOperationException($"Failed to create new class item under parent with ID {request.parentItemId}.");
      }

      var classFilePathProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      var fileExtProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFileExt);
      if (classFilePathProperty != null && fileExtProperty != null) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var newFileExt = fileExtProperty.Value ?? ".cs";
        var newFolderName = newSubItem.Name.UrlSafe();
        var fullPath = Path.Combine(parentFolderPath, newFolderName + newFileExt);
        if (classFilePathProperty.Value != fullPath) {
          classFilePathProperty.Value = fullPath;
          await classFilePathProperty.SaveProp(newSubItem, _mediator);
        }
      }

      var rootNamespaceProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNamespace);
      if (rootNamespaceProperty != null) {
        string newNamespace = item.ResolveItemsNamespace("NoParentNamespace");
        rootNamespaceProperty.Value = newNamespace + "." + newSubItem.Name.NameSafe();
        await rootNamespaceProperty.SaveProp(newSubItem, _mediator);
      }

      var propGenerateInterface = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItGenerateInterface);
      if (propGenerateInterface != null) {
        propGenerateInterface.Value = request.generateInterface ? "1" : "0";
        newSubItem = await _mediator.UpdateItemProp(newSubItem, propGenerateInterface);
      }

      var propRegisterDi = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRegisterDi);
      if (propRegisterDi != null) {
        propRegisterDi.Value = request.registerDI ? "1" : "0";
        newSubItem = await _mediator.UpdateItemProp(newSubItem, propRegisterDi);
        if (request.registerDI) {
          await _mediator.Send(new AddRemoveClassToLibDiCommand(newSubItem.Id, request.registerDI, request.generateInterface));
        }
      }

      return await _context.GetItemDtoById(newSubItem.Id);
    }


  }
}
