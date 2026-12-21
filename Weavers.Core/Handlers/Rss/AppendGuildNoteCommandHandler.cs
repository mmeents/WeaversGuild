using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Rss {
  public record AppendGuildNoteCommand(int rssItemId, string noteContent) : IMcpRequest, IRequest<ItemDto?>;
  public class AppendGuildNoteCommandHandler : IRequestHandler<AppendGuildNoteCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AppendGuildNoteCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AppendGuildNoteCommand request, CancellationToken cancellationToken) {

      var item = await _context.GetItemDtoById(request.rssItemId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.rssItemId} not found.");
      if (item.ItemTypeId != (int)WeItemType.RssLinkedHtmlModel
         && item.ItemTypeId != (int)WeItemType.RssItemModel
         && item.ItemTypeId != (int)WeItemType.RssChannelModel
         && item.ItemTypeId != (int)WeItemType.RssFolderModel) {       
        throw new InvalidOperationException($"Item with ID {request.rssItemId} is not a valid RSS linked HTML or RSS item.");
      }

      var noteContent = request.noteContent ?? "";
      const string Sep = "\n\n---\n\n";
      var existingNotesProp = item.Properties.FirstOrDefault(p => p.Name == Cx.ItGuildNotes);
      if (existingNotesProp != null) {
        existingNotesProp.Value = string.IsNullOrEmpty(existingNotesProp.Value) ? noteContent : $"{existingNotesProp.Value}{Sep}{noteContent}";
        await existingNotesProp.SaveProp(item, _mediator);
      }

      return item;
    }


  }
}
