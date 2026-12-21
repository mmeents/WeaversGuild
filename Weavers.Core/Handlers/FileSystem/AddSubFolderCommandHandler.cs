using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.FileSystem {
  public record AddSubFolderCommand(int parentId, string name) : IMcpRequest, IRequest<ItemDto>;
  public class AddSubFolderCommandHandler : IRequestHandler<AddSubFolderCommand, ItemDto> {
    
    private IMediator _mediator;
    private FabricDbContext _dbContext;
    public AddSubFolderCommandHandler(IMediator mediator, FabricDbContext dbContext) {
      _mediator = mediator;
      _dbContext = dbContext;
    }

    public async Task<ItemDto> Handle(AddSubFolderCommand request, CancellationToken cancellationToken) {
      var parentItem = await _dbContext.GetItemDtoById(request.parentId);
      if (parentItem == null) throw new InvalidOperationException("Parent folder item not found.");
      if (!parentItem.IsValidFolderParent()) throw new InvalidOperationException("Invalid parent folder item.");

      
      var name = request.name;
      if (string.IsNullOrEmpty(name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(parentItem.Id)) + 1;
        name = $"SubFolder {nextRank}";
      }

      var newItem = await _mediator.Send(new CreateRelatedItemCommand(parentItem.Id, (int)WeRelationTypes.Contains,
        (int)WeItemType.ProjectFolderModel, name, "", "{}"));

      if (newItem == null) throw new InvalidOperationException("Failed to create new subfolder item.");

      var rootFolderProperty = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRelativeFolder);
      if (rootFolderProperty != null && string.IsNullOrEmpty(rootFolderProperty.Value)) {
        string parentFolderPath = parentItem.ResolveParentFolderPath(WeaverExt.AppProjectsPath);        
        rootFolderProperty.Value = Path.Combine(parentFolderPath, newItem.Name.UrlSafe());
        await rootFolderProperty.SaveProp(newItem, _mediator);
      }

      return newItem;
    }
  }
}
