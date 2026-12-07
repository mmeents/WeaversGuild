using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;
using Weavers.Core.Service;
using Microsoft.Extensions.Logging;

namespace Weavers.Core.Handlers.Survey {

  public record AddQuestionOptionCommand(int QuestionId, string OptionCode, string OptionText, int Score, int NextQuestionId, bool EndsSurvey) : IMcpRequest, IRequest<ItemDto?>;
  public class AddQuestionOptionCommandHandler : IRequestHandler<AddQuestionOptionCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    private readonly ISessionItemCacheService _sessionCache;
    private readonly ILogger<AddQuestionOptionCommandHandler> _logger;

    public AddQuestionOptionCommandHandler(IMediator mediator, FabricDbContext context, ISessionItemCacheService sessionCache, ILogger<AddQuestionOptionCommandHandler> logger) {
      _mediator = mediator;
      _context = context;
      _sessionCache = sessionCache;
      _logger = logger;
    }
    public async Task<ItemDto?> Handle(AddQuestionOptionCommand request, CancellationToken cancellationToken) {
      var questionItem = await _context.GetItemDtoById(request.QuestionId);
      if (questionItem == null) { throw new Exception($"Parent item with id {request.QuestionId} not found"); }
      if (questionItem.ItemTypeId != (int)WeItemType.QuestionModel) {
        throw new Exception($"Invalid parent item type {(WeItemType)questionItem.ItemTypeId} valid types are {WeItemType.QuestionModel}");
      }
      if (questionItem.PropInt(Cx.ItType) == (int)WeItemType.QuestionOpenEnded) { 
        throw new Exception($"Cannot add option to open-ended question with id {questionItem.Id}"); 
      }

      var parentId = questionItem.GetParentId();
      if (parentId == 0) { throw new Exception($"Failed to find parent survey"); }

      var surveyItem = await _context.GetItemDtoById(parentId);
      if (surveyItem == null) { throw new Exception($"Parent item with id {parentId} not found"); }
      if (surveyItem.ItemTypeId != (int)WeItemType.SurveyModel) {
        throw new Exception($"Invalid parent item type {(WeItemType)surveyItem.ItemTypeId} valid types are {WeItemType.SurveyModel}");
      }

      var statusProp = surveyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
      if (statusProp == null) { throw new Exception($"Failed to find status property for survey item with id {surveyItem.Id}"); }
      if (statusProp.Value != ((int)WeItemType.SurveyDraftState).ToString()) {
        throw new Exception($"Cannot modify because survey with id {surveyItem.Id} is not in draft status");
      }

      var codeChk = request.OptionCode.Trim();
      if (string.IsNullOrEmpty(codeChk)) { throw new Exception($"Option code cannot be empty"); }
      var optionIds = questionItem.RelIds(WeItemType.OptionModel);
      var existingOptions = await _mediator.Send(new GetItemsByIdsQuery(optionIds), cancellationToken);
      var optionCodeExists = existingOptions.Any(o => string.Compare(o.Prop(Cx.ItCode), codeChk, StringComparison.OrdinalIgnoreCase) == 0);
      if (optionCodeExists) { throw new Exception($"Option code {codeChk} already exists for question with id {questionItem.Id}"); }

      var optionTextChk = request.OptionText.Trim();
      if (string.IsNullOrEmpty(optionTextChk)) { throw new Exception($"Option text cannot be empty"); }

      var optionName = StringExt.Blurb($"{codeChk} - {optionTextChk}");
      if (request.NextQuestionId != 0 && !surveyItem.RelIds(WeItemType.QuestionModel).Contains(request.NextQuestionId)) {
        throw new Exception($"Next question with id {request.NextQuestionId} is not a valid question for survey with id {surveyItem.Id}");
      }

      var newItem = await _mediator.Send(
        new CreateRelatedItemCommand(questionItem.Id, (int)WeRelationTypes.Contains,
          (int)WeItemType.OptionModel, optionName, "", "{}"));
      if (newItem == null) { throw new Exception($"Failed to create new item for parent item with id {request.QuestionId}"); }

      var codeProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItCode);
      if (codeProp != null) { 
        codeProp.Value = codeChk;
        await codeProp.SaveProp(newItem, _mediator);
      }

      var textProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItOption);
      if (textProp != null) { 
        textProp.Value = optionTextChk;
        await textProp.SaveProp(newItem, _mediator);
      }

      if (request.Score != 0) {
        var scoreProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItScore);
        if (scoreProp != null) {
          scoreProp.Value = request.Score.ToString();
          await scoreProp.SaveProp(newItem, _mediator);
        }
      }

      if(request.NextQuestionId != 0) {
        var nextQuestionProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNextQuestion);
        if (nextQuestionProp != null) {
          nextQuestionProp.Value = request.NextQuestionId.ToString();
          await nextQuestionProp.SaveProp(newItem, _mediator);
        }
      }      

      if (request.EndsSurvey) {
        var endsSurveyProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItEndsSurvey);
        if (endsSurveyProp != null) {
          endsSurveyProp.Value = "1";
          await endsSurveyProp.SaveProp(newItem, _mediator);
        }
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
