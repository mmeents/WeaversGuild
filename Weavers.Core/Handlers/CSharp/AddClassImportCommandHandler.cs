using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.CSharp {
  public record AddClassImportCommand(int classItemId, int importClassId) : IMcpRequest, IRequest<ItemDto?>;
  public class AddClassImportCommandHandler : IRequestHandler<AddClassImportCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddClassImportCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddClassImportCommand request, CancellationToken cancellationToken) {

      var classItem = await _context.GetItemDtoById(request.classItemId);
      if (classItem == null ) throw new InvalidOperationException($"Item with ID {request.classItemId} not found.");

      if (classItem.ItemTypeId != (int)WeItemType.ClassModel) {
        throw new InvalidOperationException($"Item with ID {request.classItemId} is not a valid class model.");
      }

      var importClassItem = await _context.GetItemDtoById(request.importClassId);
      if (importClassItem == null) throw new InvalidOperationException($"Item with ID {request.importClassId} not found.");

      var importNamespace = importClassItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNamespace)?.Value ?? "missingNamespace";
      var importClassUsesInterface = importClassItem.Properties.FirstOrDefault(p => p.Name == Cx.ItGenerateInterface)?.Value == "1";
      
      var nextRank = 1;
      if (string.IsNullOrEmpty(importNamespace)) nextRank = await _mediator.Send(new GetNextItemRankQuery(classItem.Id)) + 1;
      var name = importNamespace == null ? $"Import{nextRank}" : importNamespace;
      var newSubItem = await _mediator.Send(new CreateRelatedItemCommand(classItem.Id, 
        (int)WeRelationTypes.Contains, (int)WeItemType.ClassImportModel, name, "", "{}"));

      if (newSubItem == null) {
        throw new InvalidOperationException($"Failed to create new class import item under class with ID {request.classItemId}.");
      }

      var importClassProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItImportObject);
      if (importClassProp != null) {
        importClassProp.Value = importClassItem.Id.ToString();
        newSubItem = await _mediator.UpdateItemProp(newSubItem, importClassProp);
      }

      var importClassInterfaceProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItImportUseInterface);
      if (importClassInterfaceProp != null) {
        importClassInterfaceProp.Value = importClassUsesInterface ? "1" : "0";
        newSubItem = await _mediator.UpdateItemProp(newSubItem, importClassInterfaceProp);
      }

      return await _context.GetItemDtoById(newSubItem.Id);
    }
  }
}
