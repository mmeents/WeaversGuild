using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Rss {
  public record UpdateGuildNoteCommand(int rssItemId, string noteContent) : IMcpRequest, IRequest<ItemDto?>;
  public class UpdateGuildNoteCommandHandler : IRequestHandler<UpdateGuildNoteCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public UpdateGuildNoteCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(UpdateGuildNoteCommand request, CancellationToken cancellationToken) {
      var item = await _context.GetItemDtoById(request.rssItemId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.rssItemId} not found.");
      if (item.ItemTypeId != (int)WeItemType.RssLinkedHtmlModel
        && item.ItemTypeId != (int)WeItemType.RssItemModel
        && item.ItemTypeId != (int)WeItemType.RssChannelModel
        && item.ItemTypeId != (int)WeItemType.RssFolderModel) {
        throw new InvalidOperationException($"Item with ID {request.rssItemId} is not a valid RSS linked HTML, RSS item, RSS channel, or RSS folder.");
      }
      var noteProp = item.Properties.FirstOrDefault(p => p.Name == Cx.ItGuildNotes);
      if (noteProp != null) {        
        noteProp.Value = request.noteContent ?? "";
        await noteProp.SaveProp(item, _mediator);
      }
      
      return item;
    }


  }
}
