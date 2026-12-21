using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.FileSystem {

  public record AddMdFileCommand(int parentId, string name, string content) : IMcpRequest, IRequest<ItemDto?>;
  public class AddMdFileCommandHandler : IRequestHandler<AddMdFileCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _dbContext;
    public AddMdFileCommandHandler(IMediator mediator, FabricDbContext dbContext) {
      _mediator = mediator;
      _dbContext = dbContext;
    }

    public async Task<ItemDto?> Handle(AddMdFileCommand request, CancellationToken cancellationToken) {

      var folder = await _dbContext.GetItemDtoById(request.parentId);
      if (folder == null) throw new InvalidOperationException($"Folder item with ID {request.parentId} not found.");
      if (!folder.IsValidFolderParent()) throw new InvalidOperationException($"Item with ID {request.parentId} is not a valid folder parent.");

      string name = request.name;
      if (string.IsNullOrWhiteSpace(request.name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(folder.Id)) + 1;
        name = $"File {nextRank}";
      }     

      var newSubItem = await _mediator.Send(
        new CreateRelatedItemCommand(folder.Id, (int)WeRelationTypes.Contains, (int)WeItemType.FileMdModel, name, request.content ?? "", "{}"));
      if (newSubItem == null) { throw new InvalidOperationException("Failed to create new markdown file item."); }

      var rootFolderProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      if (rootFolderProperty != null && string.IsNullOrEmpty(rootFolderProperty.Value)) {
        string parentFolderPath = folder.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var fileExt = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFileExt)?.Value ?? ".md";
        var filesName = newSubItem.Name.Contains('.') ? newSubItem.Name : newSubItem.Name.UrlSafe() + fileExt;
        var fullPath = Path.Combine(parentFolderPath, filesName);
        rootFolderProperty.Value = fullPath;
        await rootFolderProperty.SaveProp(newSubItem, _mediator);
      }
      return newSubItem;
      
    }
  }
}
