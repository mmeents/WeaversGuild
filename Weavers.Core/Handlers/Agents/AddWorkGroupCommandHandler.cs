using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;


namespace Weavers.Core.Handlers.Agents {

  // workgroups are special folders that hold desks.
  public record AddWorkGroupCommand(int folderId, string workGroupName) : IMcpRequest, IRequest<ItemDto?>;
  public class AddWorkGroupCommandHandler : IRequestHandler<AddWorkGroupCommand, ItemDto?> {
    private IMediator _mediator;
    private FabricDbContext _dbContext;

    public AddWorkGroupCommandHandler(IMediator mediator, FabricDbContext dbContext) {
      _mediator = mediator;
      _dbContext = dbContext;
    }

    public async Task<ItemDto?> Handle(AddWorkGroupCommand request, CancellationToken cancellationToken) {
      var item = await _dbContext.GetItemDtoById(request.folderId);
      if ( item == null ) throw new InvalidOperationException($"Parent folder item with ID {request.folderId} not found.");
      if ( (item.ItemTypeId != (int)WeItemType.OrganizationModel)
        && (item.ItemTypeId != (int)WeItemType.ProjectFolderModel)
        && (item.ItemTypeId != (int)WeItemType.RelativeFolderModel)
        && (item.ItemTypeId != (int)WeItemType.WorkGroupModel)) {
        throw new InvalidOperationException("Invalid item type for adding an organization workgroup.");
      }

      var name = request.workGroupName ?? "";
      if (string.IsNullOrWhiteSpace(request.workGroupName)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(item.Id)) + 1;
        name = $"Work Group {nextRank}";
      }           
      
      var newWorkGroup = await _mediator.Send(new CreateRelatedItemCommand(item.Id, 
        (int)WeRelationTypes.Contains, (int)WeItemType.WorkGroupModel, name, "", "{}"));

      if (newWorkGroup == null) throw new InvalidOperationException("Failed to create new workgroup item.");

      var rootFolderProperty = newWorkGroup.Properties.FirstOrDefault(p => p.Name == Cx.ItRelativeFolder);
      if (rootFolderProperty != null && string.IsNullOrEmpty(rootFolderProperty.Value)) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        rootFolderProperty.Value = Path.Combine(parentFolderPath, newWorkGroup.Name.UrlSafe());
        await rootFolderProperty.SaveProp(newWorkGroup, _mediator);
      }
      return newWorkGroup;
    }
  }
}
