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
  public record OpenSurveyCommand(int SurveyId) : IMcpRequest, IRequest<ItemDto?>;
  public class OpenSurveyCommandHandler : IRequestHandler<OpenSurveyCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    private readonly ISessionItemCacheService _sessionCache;
    private readonly ILogger<OpenSurveyCommandHandler> _logger;
    public OpenSurveyCommandHandler(IMediator mediator, FabricDbContext context, ISessionItemCacheService sessionCache, ILogger<OpenSurveyCommandHandler> logger) {
      _mediator = mediator;
      _context = context;
      _sessionCache = sessionCache;
      _logger = logger;
    }
    public async Task<ItemDto?> Handle(OpenSurveyCommand request, CancellationToken cancellationToken) {

      // get survey and validate
      var surveyItem = await _context.GetItemDtoById(request.SurveyId);
      if (surveyItem == null) { throw new Exception($"Survey item with id {request.SurveyId} not found"); }
      if (surveyItem.ItemTypeId != (int)WeItemType.SurveyModel) {
        throw new Exception($"Invalid survey item type {(WeItemType)surveyItem.ItemTypeId} valid types are {WeItemType.SurveyModel}");
      }

      // set status to open
      var statusProp = surveyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
      if (statusProp == null) { throw new Exception($"Failed to find status property for survey item with id {surveyItem.Id}"); }
      if (statusProp.Value != ((int)WeItemType.SurveyOpenState).ToString()) {
        statusProp.Value = ((int)WeItemType.SurveyOpenState).ToString();
        await statusProp.SaveProp(surveyItem, _mediator);
      }

      try {
        var result = await _sessionCache.GetItemAsync(surveyItem.Id, cancellationToken, true);
        return result;
      } catch (Exception ex) {
        _logger.LogError(ex, "Failed to retrieve related item with id {ItemId}", surveyItem.Id);
        throw new Exception($"Failed to retrieve related item with id {surveyItem.Id}");
      }
    }
  }
}
