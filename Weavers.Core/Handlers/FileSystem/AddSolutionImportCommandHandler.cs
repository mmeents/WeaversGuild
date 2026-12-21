using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.FileSystem {
  public record AddSolutionImportCommand(int solutionItemId, int importLibraryId) : IMcpRequest, IRequest<ItemDto?>;
  public class AddSolutionImportCommandHandler : IRequestHandler<AddSolutionImportCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _dbContext;
    public AddSolutionImportCommandHandler(IMediator mediator, FabricDbContext dbContext) {
      _mediator = mediator;
      _dbContext = dbContext;
    }

    public async Task<ItemDto?> Handle(AddSolutionImportCommand request, CancellationToken cancellationToken) {
      var slnItem = await _dbContext.GetItemDtoById(request.solutionItemId);
      if (slnItem == null) throw new InvalidOperationException($"Solution item with ID {request.solutionItemId} not found.");
      if (slnItem.ItemTypeId != (int)WeItemType.SolutionModel) throw new InvalidOperationException($"Item with ID {request.solutionItemId} is not a solution item.");

      var importLibItem = await _dbContext.GetItemDtoById(request.importLibraryId);
      if (importLibItem == null) throw new InvalidOperationException($"Import library item with ID {request.importLibraryId} not found.");
      if (importLibItem.ItemTypeId != (int)WeItemType.SolutionImportModel) throw new InvalidOperationException($"Item with ID {request.importLibraryId} is not an import library item.");

      var newSubItem = await _mediator.Send(
        new CreateRelatedItemCommand(slnItem.Id, (int)WeRelationTypes.Contains, (int)WeItemType.SolutionImportModel, importLibItem.Name, "", "{}"));
      if (newSubItem == null) throw new InvalidOperationException("Failed to create new solution import item.");

      var projGuidProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItProjectGuid);
      if (projGuidProp != null) {
        string? val = projGuidProp?.Value ?? "";
        if (projGuidProp != null && string.IsNullOrEmpty(val)) {
          projGuidProp.Value = Guid.NewGuid().ToString("B").ToUpper();
          await projGuidProp.SaveProp(newSubItem, _mediator);
        }
      }

      var LibraryProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRegisterObject);
      if (LibraryProp != null && importLibItem != null) {
        LibraryProp.Value = importLibItem.Id.ToString();
        newSubItem = await _mediator.UpdateItemProp(newSubItem, LibraryProp);
      }

      return newSubItem;
    }



  }
}
