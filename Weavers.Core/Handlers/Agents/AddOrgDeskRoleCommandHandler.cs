using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;


namespace Weavers.Core.Handlers.Agents {
  public record AddOrgDeskRoleCommand(int orgDeskRolesId, string roleName) : IMcpRequest, IRequest<ItemDto?>;
  public class AddOrgDeskRoleCommandHandler : IRequestHandler<AddOrgDeskRoleCommand, ItemDto?> {
    private IMediator _mediator;
    private FabricDbContext _dbContext;
    public AddOrgDeskRoleCommandHandler(IMediator mediator, FabricDbContext dbContext) {
      _mediator = mediator;
      _dbContext = dbContext;
    }

    public async Task<ItemDto?> Handle(AddOrgDeskRoleCommand request, CancellationToken cancellationToken) {
      var item = await _dbContext.GetItemDtoById(request.orgDeskRolesId);
      if ( item == null ) throw new InvalidOperationException($"Parent folder item with ID {request.orgDeskRolesId} not found.");
      if ( item.ItemTypeId != (int)WeItemType.OrgDeskRolesModel) {
        throw new InvalidOperationException("Invalid item type for adding an organization desk role.");
      }

      var name = request.roleName ?? "";
      if (string.IsNullOrWhiteSpace(request.roleName)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(item.Id)) + 1;
        name = $"Desk Role {nextRank}";
      }           
      
      var newDeskRole = await _mediator.Send(new CreateRelatedItemCommand(item.Id, 
        (int)WeRelationTypes.Contains, (int)WeItemType.DeskRoleModel, name, "", "{}"));

      if (newDeskRole == null) throw new InvalidOperationException("Failed to create new desk role item.");

      var itsFilePathProp = newDeskRole.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      if (itsFilePathProp != null && string.IsNullOrEmpty(itsFilePathProp.Value)) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var fullPath = Path.Combine(parentFolderPath, newDeskRole.Name.UrlSafe() + ".json");
        itsFilePathProp.Value = fullPath;
        await itsFilePathProp.SaveProp(newDeskRole, _mediator);
      }

      return newDeskRole;
    }
  }
}
