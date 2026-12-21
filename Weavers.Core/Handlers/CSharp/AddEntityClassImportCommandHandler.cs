using MediatR;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.CSharp {
  public record AddEntityClassImportCommand(int classItemId, string importNamespace) : IMcpRequest, IRequest<ItemDto?>;
  public class AddEntityClassImportCommandHandler : IRequestHandler<AddEntityClassImportCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddEntityClassImportCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddEntityClassImportCommand request, CancellationToken cancellationToken) {

      var classItem = await _context.GetItemDtoById(request.classItemId);
      if (classItem == null || classItem.ItemTypeId != (int)WeItemType.EntityClassModel) {
        throw new InvalidOperationException($"Item with ID {request.classItemId} is not a valid entity class.");
      }

      var name = request.importNamespace;
      if (string.IsNullOrEmpty(name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(classItem.Id)) + 1;
        name = $"Import{nextRank}";
      }

      var newSubItem = await _mediator.Send(new CreateRelatedItemCommand(classItem.Id, 
        (int)WeRelationTypes.Contains, (int)WeItemType.EntityClassImportModel, name, "", "{}"));
      if (newSubItem == null) {
        throw new InvalidOperationException($"Failed to create new entity class import item under class with ID {request.classItemId}.");
      }

      return await _context.GetItemDtoById(classItem.Id);
    }
  }
}
