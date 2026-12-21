using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Agents {

  public record AddOrgDeskCommand(int workGroupItemId, string deskName) : IMcpRequest, IRequest<ItemDto?>;

  public class AddOrgDeskCommandHandler : IRequestHandler<AddOrgDeskCommand, ItemDto?> {
    private IMediator _mediator;
    private FabricDbContext _dbContext;
    public AddOrgDeskCommandHandler(IMediator mediator, FabricDbContext dbContext) {
      _mediator = mediator;
      _dbContext = dbContext;
    }

    public async Task<ItemDto?> Handle(AddOrgDeskCommand request, CancellationToken cancellationToken) {

      var item = await _dbContext.GetItemDtoById(request.workGroupItemId);
      if (item == null) throw new InvalidOperationException($"Workgroup item with ID {request.workGroupItemId} not found.");
      if (item.ItemTypeId != (int)WeItemType.WorkGroupModel) throw new InvalidOperationException($"Item with ID {request.workGroupItemId} is not a workgroup item.");

      var name = request.deskName;
      if (string.IsNullOrWhiteSpace(name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(request.workGroupItemId)) + 1;
        name = request.deskName == null ? $"Desk {nextRank}" : request.deskName;
      }

      var newItem = await _mediator.Send(
        new CreateRelatedItemCommand(request.workGroupItemId, (int)WeRelationTypes.Contains,
          (int)WeItemType.DeskModel, name, "", "{}"));

      if (newItem == null) throw new InvalidOperationException("Failed to create new desk item.");

      var itsFilePathProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      if (itsFilePathProp != null && string.IsNullOrEmpty(itsFilePathProp.Value)) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var fullPath = Path.Combine(parentFolderPath, newItem.Name.UrlSafe() + ".json");
        itsFilePathProp.Value = fullPath;
        await itsFilePathProp.SaveProp(newItem, _mediator);
      }

      return newItem;

    }
  }
}
