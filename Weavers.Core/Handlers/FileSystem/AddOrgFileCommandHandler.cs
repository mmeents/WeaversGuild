using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;


namespace Weavers.Core.Handlers.FileSystem {

  public record AddOrgFileCommand(int parentId, string name, string content) : IMcpRequest, IRequest<ItemDto?>;
  internal class AddOrgFileCommandHandler : IRequestHandler<AddOrgFileCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddOrgFileCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddOrgFileCommand request, CancellationToken cancellationToken) {
      var item = await _context.GetItemDtoById(request.parentId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.parentId} not found.");
      if (!item.ItemTypeId.IsFolderType()) throw new InvalidOperationException($"Item with ID {request.parentId} is not a valid folder parent.");

      var name = request.name;
      if (string.IsNullOrEmpty(name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(item.Id)) + 1;;        
        name = $"File {nextRank}";
      }

      var newSubItem = await _mediator.Send(new CreateRelatedItemCommand(item.Id, 
        (int)WeRelationTypes.Contains, (int)WeItemType.OrgFileModel, name, request.content ?? "", "{}"));
      if (newSubItem == null) {
        throw new InvalidOperationException("Failed to create new organization file item.");
      }

      var rootFolderProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      if (rootFolderProperty != null && string.IsNullOrEmpty(rootFolderProperty.Value)) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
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
