using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.CSharp {
  public record AddClassMethodCommand(int classItemId, string methodName, bool? isAsync, int? returnTypeId, int? returnClassId) : IMcpRequest, IRequest<ItemDto?>;
  public class AddClassMethodCommandHandler : IRequestHandler<AddClassMethodCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddClassMethodCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddClassMethodCommand request, CancellationToken cancellationToken) {

      var classItem = await _context.GetItemDtoById(request.classItemId);
      if (classItem == null) throw new InvalidOperationException($"Item with ID {request.classItemId} not found.");
      if (classItem.ItemTypeId != (int)WeItemType.ClassModel) {
        throw new InvalidOperationException($"Item with ID {request.classItemId} is not a valid class model.");
      }

      var name = request.methodName;
      if (string.IsNullOrEmpty(name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(classItem.Id)) + 1;
        name = $"Method{nextRank}";
      }

      var newSubItem = await _mediator.Send(new CreateRelatedItemCommand(classItem.Id,
        (int)WeRelationTypes.Contains, (int)WeItemType.ClassMethodModel, name, "", "{}"));
      if (newSubItem == null) {
        throw new InvalidOperationException($"Failed to create new class method item under class with ID {request.classItemId}.");
      }

      var classIsStatic = classItem.Properties.FirstOrDefault(p => p.Name == Cx.ItIsStatic)?.Value.AsBoolean();
      if (classIsStatic != null && classIsStatic.Value) { // default is false.
        var methodStaticProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItIsStatic);
        if (methodStaticProp != null) {
          methodStaticProp.Value = "true";
          await methodStaticProp.SaveProp(newSubItem, _mediator);
        }
      }
      if (request.isAsync != null && request.isAsync.Value) {  // default is false.
        var methodAsyncProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItIsAsync);
        if (methodAsyncProp != null) {
          methodAsyncProp.Value = "1";
          await methodAsyncProp.SaveProp(newSubItem, _mediator);
        }
      }

      if (request.returnTypeId.HasValue) {
        var returnTypeProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItReturnDataType);
        if (returnTypeProperty != null) {
          returnTypeProperty.Value = request.returnTypeId.Value.ToString();
          await returnTypeProperty.SaveProp(newSubItem, _mediator);

          if (request.returnTypeId == (int)WeItemType.CSharpClassType 
            || request.returnTypeId == (int)WeItemType.CSharpRecordType 
            || request.returnTypeId == (int)WeItemType.CSharpStructType) {
            if (request.returnClassId.HasValue) {
              var propClassProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItReturnClassType);
              if (propClassProperty != null) {
                propClassProperty.Value = request.returnClassId.Value.ToString();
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
