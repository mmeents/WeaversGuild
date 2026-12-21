using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;


namespace Weavers.Core.Handlers.FileSystem {

  public record AddProjectRootCommand(string projectName, string projectPath) : IMcpRequest, IRequest<ItemDto?>;

  public class AddProjectRootCommandHandler : IRequestHandler<AddProjectRootCommand, ItemDto?> {
    private IMediator _mediator;
    private FabricDbContext _dbContext;
    public AddProjectRootCommandHandler(IMediator mediator, FabricDbContext dbContext) {
      _mediator = mediator;
      _dbContext = dbContext;
    }

    public async Task<ItemDto?> Handle(AddProjectRootCommand request, CancellationToken cancellationToken) {      
            
      var OrganizationId = _dbContext.Items.FirstOrDefault(i => i.ItemTypeId == (int)WeItemType.OrganizationModel)?.Id ?? 0;
      var OrgItem = await _dbContext.GetItemDtoById(OrganizationId);
      if (OrgItem == null) throw new InvalidOperationException("Organization item not found.");

      var rootFolder = request.projectPath;      
      rootFolder = OrgItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRootFolder)?.Value ?? request.projectPath;

      var name = request.projectName;
      if (string.IsNullOrWhiteSpace(name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery((int?)null)) + 1;
        name = $"Project {nextRank}";
      }
      
      var newItem = await _mediator.Send(new CreateRelatedItemCommand(OrganizationId, (int)WeRelationTypes.Contains,
        (int)WeItemType.ProjectFolderModel, name, "", "{}"));
      if (newItem == null) return null;

      var rootFolderProperty = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRelativeFolder);
      if (rootFolderProperty != null && string.IsNullOrEmpty(rootFolderProperty.Value)) {
        rootFolderProperty.Value = Path.Combine(rootFolder, newItem.Name.UrlSafe());
        await rootFolderProperty.SaveProp(newItem, _mediator);
      }

      return newItem;

    }
  }
}
