using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;
using Weavers.Core.Service;
using Microsoft.Extensions.Logging;

namespace Weavers.Core.Handlers.Survey {
  public record AddSurveyCommand(int folderId, string name, string version, int refItemId) : IMcpRequest, IRequest<ItemDto?>;
  public class AddSurveyCommandHandler : IRequestHandler<AddSurveyCommand, ItemDto?> {

    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    private readonly ISessionItemCacheService _sessionCache;
    private readonly ILogger<AddSurveyCommandHandler> _logger;
    public AddSurveyCommandHandler(IMediator mediator, FabricDbContext context, ISessionItemCacheService sessionCache, ILogger<AddSurveyCommandHandler> logger) {
      _mediator = mediator;
      _context = context;
      _sessionCache = sessionCache;
      _logger = logger;
    }
    public async Task<ItemDto?> Handle(AddSurveyCommand request, CancellationToken cancellationToken) {

      ItemDto? refItem = null;
      if (request.refItemId > 0) {
        refItem = await _context.GetItemDtoById(request.refItemId);
        if (refItem == null) { throw new Exception($"Reference item with id {request.refItemId} not found"); }        
      }

      var parentItem = await _context.GetItemDtoById(request.folderId);
      if (parentItem == null) { throw new Exception($"Parent item with id {request.folderId} not found"); }
      if (!parentItem.ItemTypeId.IsFolderType()) {
        throw new Exception($"Invalid parent item type {(WeItemType)parentItem.ItemTypeId} Survey needs a folder type as parent");
      }

      var surveyItem = await _mediator.Send(
        new CreateRelatedItemCommand(parentItem.Id, (int)WeRelationTypes.Contains,
          (int)WeItemType.SurveyModel, request.name, "", "{}"));
      if (surveyItem == null) { throw new Exception($"Failed to create new item for parent item with id {request.folderId}"); }

      if (!string.IsNullOrEmpty(request.version)) {
        var versionProp = surveyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItVersion);
        if (versionProp == null) { throw new Exception($"Failed to find version property for survey item with id {surveyItem.Id}"); }
        versionProp.Value = request.version;
        await versionProp.SaveProp(surveyItem, _mediator);
      }

      if (refItem != null) {
        var refProp = surveyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItReferenceItem);
        if (refProp == null) { throw new Exception($"Failed to find reference item property for survey item with id {surveyItem.Id}"); }
        refProp.Value = refItem.Id.ToString();
        refProp.ReferenceItemTypeId = refItem.ItemTypeId;
        await refProp.SaveProp(surveyItem, _mediator);
      }

      try {
        var result = await _sessionCache.GetItemAsync(surveyItem.Id, cancellationToken, true);
        return result;
      } catch (Exception ex) {
        _logger.LogError(ex, "Failed to retrieve newly created related item with id {ItemId}", surveyItem.Id);
        throw new Exception($"Failed to retrieve newly created related item with id {surveyItem.Id}");
      }

    }
  }
}
