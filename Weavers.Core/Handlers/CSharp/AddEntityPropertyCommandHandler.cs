using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;


namespace Weavers.Core.Handlers.CSharp {
  public record AddEntityPropertyCommand(int classItemId, string propertyName, int? propertyTypeId, bool isNav, int? navEntityClassId) : IMcpRequest, IRequest<ItemDto?>;
  public class AddEntityPropertyCommandHandler : IRequestHandler<AddEntityPropertyCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddEntityPropertyCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddEntityPropertyCommand request, CancellationToken cancellationToken) {

      var classItem = await _context.GetItemDtoById(request.classItemId);
      if (classItem == null || classItem.ItemTypeId != (int)WeItemType.EntityClassModel) {
        throw new InvalidOperationException($"Item with ID {request.classItemId} is not a valid entity class.");
      }
      var name = request.propertyName;
      if (string.IsNullOrEmpty(name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(classItem.Id)) + 1;
        name = $"Property{nextRank}";
      }
      var newSubItem = await _mediator.Send(new CreateRelatedItemCommand(classItem.Id,
        (int)WeRelationTypes.Contains, (int)WeItemType.EntityPropertyModel, name, "", "{}"));
      if (newSubItem == null) {
        throw new InvalidOperationException($"Failed to create new entity class property item under class with ID {request.classItemId}.");
      }
      var newSubItemId = newSubItem.Id;

      if (request.propertyTypeId.HasValue) {
        var paramPropertyTypeId = request.propertyTypeId.Value;
        var propTypeProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItPropertyDataType);
        if (propTypeProp != null) {
          propTypeProp.Value = paramPropertyTypeId.ToString();
          await propTypeProp.SaveProp(newSubItem, _mediator);      
        }
      }

      if (request.isNav) {
        var navProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItHasNavigation);
        if (navProp != null) {
          navProp.Value = "1";
          await navProp.SaveProp(newSubItem, _mediator);
          await _mediator.Send(new UpdateItemPropertyCommand(navProp.Id, "1")); // this adds an extra navigation child item.
          newSubItem = await _mediator.Send(new GetItemByIdQuery(newSubItem.Id)); // this forces the item to reload with the new navigation child.
          if (request.navEntityClassId.HasValue && newSubItem != null) {
            var navEntityNavId = newSubItem.Relations.FirstOrDefault(r => r.RelatedItemTypeId == (int)WeItemType.EntityNavigationModel)?.RelatedItemId;
            if (navEntityNavId != null) {
              var navEntityNavItem = await _mediator.Send(new GetItemByIdQuery(navEntityNavId.Value));
              var propClassProperty = navEntityNavItem?.Properties.FirstOrDefault(p => p.Name == Cx.ItPropertyClassType);
              if (propClassProperty != null && navEntityNavItem != null) {
                propClassProperty.Value = request.navEntityClassId.Value.ToString();
                await propClassProperty.SaveProp(navEntityNavItem, _mediator);
                await _mediator.Send(new UpdateItemPropertyCommand(propClassProperty.Id, request.navEntityClassId.Value.ToString())); // this runs the sync on property which picks up on the class set.    
              }
            }
          }
        }
      }

      return await _context.GetItemDtoById(newSubItemId);
    }

  }
}
