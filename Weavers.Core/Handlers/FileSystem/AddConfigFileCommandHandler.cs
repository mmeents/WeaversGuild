using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.FileSystem {
  public record AddConfigFileCommand(int parentId, string name, string content) : IMcpRequest, IRequest<ItemDto?>;
  public class AddConfigFileCommandHandler : IRequestHandler<AddConfigFileCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddConfigFileCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddConfigFileCommand request, CancellationToken cancellationToken) {

      var item = await _context.GetItemDtoById(request.parentId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.parentId} not found.");
      if (!item.ItemTypeId.IsFolderType()) throw new InvalidOperationException($"Item with ID {request.parentId} is not a valid folder parent.");

      if (!item.IsValidFolderParent()) return null;

      string name = request.name;
      if (string.IsNullOrWhiteSpace(request.name)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(item.Id)) + 1;
        name = $"AppSettings{nextRank}";
      }      

      var newSubItem = await _mediator.Send(new CreateRelatedItemCommand(item.Id, (int)WeRelationTypes.Contains, 
        (int)WeItemType.FileConfigModel, name, request.content ?? "", "{}"));
      if (newSubItem == null) {
        throw new InvalidOperationException("Failed to create new config file item.");
      }

      var rootFolderProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      if (rootFolderProperty != null && string.IsNullOrEmpty(rootFolderProperty.Value)) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var fileExt = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFileExt)?.Value ?? ".json";
        var filesName = newSubItem.Name.Contains('.') ? newSubItem.Name : newSubItem.Name.UrlSafe() + fileExt;
        var fullPath = Path.Combine(parentFolderPath, filesName);
        rootFolderProperty.Value = fullPath;
        await rootFolderProperty.SaveProp(newSubItem, _mediator);
      }

      return newSubItem;

    }
  }
}
