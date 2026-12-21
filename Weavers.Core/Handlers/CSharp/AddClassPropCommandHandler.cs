using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.CSharp {
  public record AddClassPropCommand(int classItemId, string propertyName, int? propertyTypeId, int? propertyClassId) : IMcpRequest, IRequest<ItemDto?>;

  public class AddClassPropCommandHandler : IRequestHandler<AddClassPropCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddClassPropCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddClassPropCommand request, CancellationToken cancellationToken) {

      var classItem = await _context.GetItemDtoById(request.classItemId);
      if (classItem == null) throw new InvalidOperationException($"Item with ID {request.classItemId} not found.");
      if (classItem.ItemTypeId != (int)WeItemType.ClassModel) {
        throw new InvalidOperationException($"Item with ID {request.classItemId} is not a valid class model.");
      }
      var name = request.propertyName;
      if (string.IsNullOrEmpty(name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(classItem.Id)) + 1;
        name = $"Property{nextRank}";
      }

      var newSubItem = await _mediator.Send(new CreateRelatedItemCommand(classItem.Id,
        (int)WeRelationTypes.Contains, (int)WeItemType.ClassPropertyModel, name, "", "{}"));
      if (newSubItem == null) {
        throw new InvalidOperationException($"Failed to create new class property item under class with ID {request.classItemId}.");
      }

      if (request.propertyTypeId.HasValue) {
        var paramPropertyTypeId = request.propertyTypeId.Value;        
        var propTypeProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItPropertyDataType);
        if (propTypeProp != null) {
          propTypeProp.Value = paramPropertyTypeId.ToString();
          newSubItem = await _mediator.UpdateItemProp(newSubItem, propTypeProp);

          if (paramPropertyTypeId == (int)WeItemType.CSharpClassType || paramPropertyTypeId == (int)WeItemType.CSharpRecordType || paramPropertyTypeId == (int)WeItemType.CSharpStructType) {
            if (request.propertyClassId.HasValue) {
              var paramPropertyClassId = request.propertyClassId.Value;
              var propClassProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItPropertyClassType);
              if (propClassProperty != null) {
                propClassProperty.Value = paramPropertyClassId.ToString();
                await propClassProperty.SaveProp(newSubItem, _mediator);
              }
            }
          }
        }
      }

      return await _context.GetItemDtoById(newSubItem.Id);
    }


  }
}
