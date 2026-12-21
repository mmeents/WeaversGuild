using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Rss {
  public record AddLinkedHtmlCommand(int parentId, string name, string url) : IMcpRequest, IRequest<ItemDto?>;
  public class AddLinkedHtmlCommandHandler : IRequestHandler<AddLinkedHtmlCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddLinkedHtmlCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddLinkedHtmlCommand request, CancellationToken cancellationToken) {
      var item = await _context.GetItemDtoById(request.parentId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.parentId} not found.");
      if (!item.IsValidRssFolderParent()) throw new InvalidOperationException($"Item with ID {request.parentId} is not a valid folder parent.");
      var nextRank = 1;
      if (string.IsNullOrEmpty(request.name)) nextRank = await _mediator.Send(new GetNextItemRankQuery(item.Id)) + 1;
      var name = request.name == null ? $"LinkedHtml{nextRank}" : request.name;
      var newSubItem = await _mediator.Send(new CreateRelatedItemCommand(item.Id, 
        (int)WeRelationTypes.Contains, (int)WeItemType.RssLinkedHtmlModel, name, "", "{}"));
      if (newSubItem == null) {
        throw new InvalidOperationException("Failed to create new linked HTML item.");
      }

      var rootFolderProperty = newSubItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      if (rootFolderProperty != null && string.IsNullOrEmpty(rootFolderProperty.Value)) {
        string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var fullPath = Path.Combine(parentFolderPath, newSubItem.Name.UrlSafe());
        rootFolderProperty.Value = fullPath;
        await rootFolderProperty.SaveProp(newSubItem, _mediator);
      }
      return newSubItem;
    }

  }
}
