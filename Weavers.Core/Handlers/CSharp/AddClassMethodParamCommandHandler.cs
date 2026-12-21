using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.CSharp {
  public record AddClassMethodParamCommand(int methodItemId, string paramName, int? paramTypeId, int? paramClassId) : IMcpRequest, IRequest<ItemDto?>;
  public class AddClassMethodParamCommandHandler : IRequestHandler<AddClassMethodParamCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddClassMethodParamCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }
    public async Task<ItemDto?> Handle(AddClassMethodParamCommand request, CancellationToken cancellationToken) {

      var methodItem = await _context.GetItemDtoById(request.methodItemId);
      if (methodItem == null) throw new InvalidOperationException($"Item with ID {request.methodItemId} not found.");
      if (methodItem.ItemTypeId != (int)WeItemType.ClassMethodModel) {
        throw new InvalidOperationException($"Item with ID {request.methodItemId} is not a valid class method model.");
      }

      var name = request.paramName;
      if (string.IsNullOrEmpty(name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(methodItem.Id)) + 1;
        name = $"Param{nextRank}";
      }

      var newSubItem = await _mediator.Send(new CreateRelatedItemCommand(methodItem.Id,
        (int)WeRelationTypes.Contains, (int)WeItemType.ClassMethodParameterModel, name, "", "{}"));
      if (newSubItem == null) {
        throw new InvalidOperationException($"Failed to create new class method parameter item under method with ID {request.methodItemId}.");
      }

      if (request.paramTypeId.HasValue) {
        var paramPropertyTypeId = request.paramTypeId.Value;
        var propTypeProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItPropertyDataType);
        if (propTypeProp != null) {
          propTypeProp.Value = paramPropertyTypeId.ToString();
          await propTypeProp.SaveProp(newSubItem, _mediator);
          
          if (paramPropertyTypeId == (int)WeItemType.CSharpClassType || paramPropertyTypeId == (int)WeItemType.CSharpRecordType || paramPropertyTypeId == (int)WeItemType.CSharpStructType) {
            if (request.paramClassId.HasValue) {
              var paramPropertyClassId = request.paramClassId.Value;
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
