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
using Microsoft.AspNetCore.Connections.Features;


namespace Weavers.Core.Handlers.Survey {

  public record AddQuestionCommand(int SurveyId, string QuestionNum, int QuestionTypeId, string QuestionText, bool Required) : IMcpRequest, IRequest<ItemDto?>;
  public class AddQuestionCommandHandler : IRequestHandler<AddQuestionCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    private readonly ISessionItemCacheService _sessionCache;
    private readonly ILogger<AddQuestionCommandHandler> _logger;

    public AddQuestionCommandHandler(IMediator mediator, FabricDbContext context, ISessionItemCacheService sessionCache, ILogger<AddQuestionCommandHandler> logger) {
      _mediator = mediator;
      _context = context;
      _sessionCache = sessionCache;
      _logger = logger;
    }

    public async Task<ItemDto?> Handle(AddQuestionCommand request, CancellationToken cancellationToken) {
      var surveyItem = await _context.GetItemDtoById(request.SurveyId);
      if (surveyItem == null) { throw new Exception($"Parent item with id {request.SurveyId} not found"); }
      if (surveyItem.ItemTypeId != (int)WeItemType.SurveyModel) {
        throw new Exception($"Invalid parent item type {(WeItemType)surveyItem.ItemTypeId} valid types are {WeItemType.SurveyModel}");
      }

      var statusProp = surveyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
      if (statusProp == null) { throw new Exception($"Failed to find status property for survey item with id {surveyItem.Id}"); }
      if (statusProp.Value != ((int)WeItemType.SurveyDraftState).ToString()) {
        throw new Exception($"Cannot modify because survey with id {surveyItem.Id} is not in draft status");
      }

      if (string.IsNullOrEmpty(request.QuestionNum.Trim())) { throw new Exception($"Question number cannot be empty"); }
      if (string.IsNullOrEmpty(request.QuestionText.Trim())) { throw new Exception($"Question text cannot be empty"); }
      if (request.QuestionTypeId != (int)WeItemType.QuestionSingleChoice && request.QuestionTypeId != (int)WeItemType.QuestionOpenEnded) { 
        throw new Exception($"Invalid question type id {request.QuestionTypeId} valid types are {(int)WeItemType.QuestionSingleChoice}, {(int)WeItemType.QuestionOpenEnded}  "); }

      var questionName = StringExt.Blurb($"{request.QuestionNum} - {request.QuestionText}");
      var newItem = await _mediator.Send(
        new CreateRelatedItemCommand(surveyItem.Id, (int)WeRelationTypes.Contains,
          (int)WeItemType.QuestionModel, questionName, "", "{}"));

      if (newItem == null) { throw new Exception($"Failed to create new item for parent item with id {request.SurveyId}"); }

      var numProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNumber);
      if (numProp != null) {
        numProp.Value = request.QuestionNum;
        await numProp.SaveProp(newItem, _mediator);
      }

      var typeProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItType);
      if (typeProp != null) {
        typeProp.Value = request.QuestionTypeId.ToString();
        await typeProp.SaveProp(newItem, _mediator);
      }

      var textProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItQuestion);
      if (textProp != null) {
        textProp.Value = request.QuestionText;
        await textProp.SaveProp(newItem, _mediator);
      }

      var requiredProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRequired);
      if (requiredProp != null) {
        requiredProp.Value = request.Required ? "1" : "0";
        await requiredProp.SaveProp(newItem, _mediator);
      }

      try {
        var result = await _sessionCache.GetItemAsync(newItem.Id, cancellationToken, true);
        return result;
      } catch (Exception ex) {
        _logger.LogError(ex, "Failed to retrieve newly created related item with id {ItemId}", newItem.Id);
        throw new Exception($"Failed to retrieve newly created related item with id {newItem.Id}");
      }
    }


  }
}
