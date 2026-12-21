using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;


namespace Weavers.Core.Handlers.FileSystem {

  public record AddSolutionCommand(int parentId, string? name) : IMcpRequest, IRequest<ItemDto?>;

  public class AddSolutionCommandHandler : IRequestHandler<AddSolutionCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _dbContext;
    public AddSolutionCommandHandler(IMediator mediator, FabricDbContext dbContext) {
      _mediator = mediator;
      _dbContext = dbContext;
    }

    public async Task<ItemDto?> Handle(AddSolutionCommand request, CancellationToken cancellationToken) {
      
      var item = await _dbContext.GetItemDtoById(request.parentId);
      if (item == null) throw new Exception($"Item with ID {request.parentId} not found.");
      if (!item.IsValidFolderParent()) throw new Exception($"Item with ID {request.parentId} is not a valid folder parent.");

      string name = request.name ?? "";
      if (string.IsNullOrWhiteSpace(request.name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(item.Id)) + 1;
        name = $"{item.Name.UrlSafe()}{nextRank}";
      }

      var newSubItem = await _mediator.Send(
        new CreateRelatedItemCommand(item.Id, (int)WeRelationTypes.Contains, (int)WeItemType.SolutionModel, name, "", "{}"));
      if (newSubItem == null) { throw new InvalidOperationException("Failed to create new solution item."); }

      var rootFolderProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      if (rootFolderProperty != null && string.IsNullOrEmpty(rootFolderProperty.Value)) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var fileName = newSubItem.Name.UrlSafe() + ".sln";
        var fullPath = Path.Combine(parentFolderPath, fileName);
        rootFolderProperty.Value = fullPath;
        await rootFolderProperty.SaveProp(newSubItem, _mediator);
      }

      var slnGuidProp = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItSolutionGuid);
      if (slnGuidProp != null) {
        string? val = slnGuidProp?.Value ?? "";
        if (slnGuidProp != null && string.IsNullOrEmpty(val)) {
          slnGuidProp.Value = Guid.NewGuid().ToString("B").ToUpper();
          await slnGuidProp.SaveProp(newSubItem, _mediator);
        }
      }

      return newSubItem;

    }
  }
}
