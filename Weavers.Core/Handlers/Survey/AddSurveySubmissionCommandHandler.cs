using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Handlers.Todo;
using Weavers.Core.Models;
using Weavers.Core.Service;

namespace Weavers.Core.Handlers.Survey {
  public record AddSurveySubmissionCommand(int surveyId, int todoId) : IMcpRequest, IRequest<SubmissionResponse>;
  public class AddSurveySubmissionCommandHandler : IRequestHandler<AddSurveySubmissionCommand, SubmissionResponse> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    private readonly ISessionItemCacheService _sessionCache;
    private readonly ILogger<AddSurveySubmissionCommandHandler> _logger;

    public AddSurveySubmissionCommandHandler(IMediator mediator, FabricDbContext context, ISessionItemCacheService sessionCache, ILogger<AddSurveySubmissionCommandHandler> logger) {
      _mediator = mediator;
      _context = context;
      _sessionCache = sessionCache;
      _logger = logger;
    }

    public async Task<SubmissionResponse> Handle(AddSurveySubmissionCommand request, CancellationToken cancellationToken) {
      
      var surveyItem = await _context.GetItemDtoById(request.surveyId, cancellationToken);
      if (surveyItem == null) { throw new Exception($"Survey item with id {request.surveyId} not found"); }
      if (surveyItem.ItemTypeId != (int)WeItemType.SurveyModel) {
        throw new Exception($"Invalid survey item type {(WeItemType)surveyItem.ItemTypeId} valid types are {WeItemType.SurveyModel}");
      }
      var statusProp = surveyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
      if (statusProp == null) { throw new Exception($"Failed to find status property for survey item with id {surveyItem.Id}"); }
      if (statusProp.Value != ((int)WeItemType.SurveyOpenState).ToString()) {
        throw new Exception($"Cannot submit because survey with id {surveyItem.Id} is not in open status");
      }
      var refItemId = surveyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItReferenceItem)?.Value.AsInt() ?? 0;
      ItemSummaryDto? surveyReguarding = null;
      if (refItemId > 0) {
        var refItem = await _context.GetItemDtoById(refItemId, cancellationToken);
        if (refItem == null) { throw new Exception($"Reference item with id {refItemId} not found"); }
        bool isConentShow = refItem.ItemTypeId.IsContentType();
        surveyReguarding = await _context.ToSummary(refItem, isConentShow, cancellationToken);
      }

      ResolveAttributionQueryResult? attribution = null;
      if (request.todoId > 0) {
        attribution = await _mediator.Send(new ResolveAttributionQuery(request.todoId), cancellationToken);
      }
      if (attribution == null) {
        throw new Exception($"Failed to resolve attribution for todo id {request.todoId}");
      }
      var todoIdrs = request.todoId.ToString();
      bool isNewSubmission = true;      
      ItemDto? existingSub = null;
      var existingSubmissionIds = surveyItem.Relations
        .Where(r => r.RelatedItemTypeId == (int)WeItemType.SubmissionModel && r.RelatedItemId.HasValue)
        .Select(r => r.RelatedItemId!.Value).ToList();
      if (existingSubmissionIds.Count > 0) {
        var existingId = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(
           _context.Items
             .Where(s => s.IsActive && existingSubmissionIds.Contains(s.Id)
               && s.Properties.Any(p => p.Name == Cx.ItTodoItem && p.Value == todoIdrs))
             .Select(s => (int?)s.Id), cancellationToken);
        if (existingId.HasValue) {
          isNewSubmission = false;
          existingSub = await _context.GetItemDtoById(existingId.Value, cancellationToken);
          var id = existingSub!.Properties.FirstOrDefault(p => p.Name == Cx.ItWaitingOn)?.Value.AsInt();
          if (id == 0) {  // is finished...
            var statusPropSubmission = existingSub.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
            if (statusPropSubmission != null) {
              statusPropSubmission.Value = ((int)WeItemType.SubmissionCompleted).ToString();
              await statusPropSubmission.SaveProp(existingSub, _mediator);
              throw new Exception($"Existing submission for todo id {request.todoId} is already completed.");
            }
          }
        }
      }

      var questionIds = surveyItem.Relations
        .Where(r => r.RelatedItemTypeId == (int)WeItemType.QuestionModel && r.RelatedItemId.HasValue)
        .OrderBy(r => r.Rank)
        .Select(r => r.RelatedItemId!.Value).ToList();
      if (questionIds.Count == 0) { throw new Exception($"Survey with id {surveyItem.Id} has no questions"); }

      ItemDto? submissionItem = null;
      if (!isNewSubmission) {
        submissionItem = existingSub;
        if (submissionItem == null) { throw new Exception($"Failed to find existing submission item for survey item with id {request.surveyId}"); }
      } else {
        // Create a new submission item for the survey
        var submissionName = StringExt.Blurb($"{attribution.PresenceModelKey} Submission");
        submissionItem = await _mediator.Send(
          new CreateRelatedItemCommand(surveyItem.Id, (int)WeRelationTypes.Contains,
            (int)WeItemType.SubmissionModel, submissionName, "", "{}"), cancellationToken);
        if (submissionItem == null) { throw new Exception($"Failed to create submission item for survey item with id {request.surveyId}"); }
      
        var surveyIdProp = submissionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItSurvey);
        if (surveyIdProp != null) { 
          surveyIdProp.Value = surveyItem.Id.ToString();
          await surveyIdProp.SaveProp(submissionItem, _mediator);
        }

        var statusPropSubmission = submissionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
        if (statusPropSubmission != null) {
          statusPropSubmission.Value = ((int)WeItemType.SubmissionInProgress).ToString();
          await statusPropSubmission.SaveProp(submissionItem, _mediator);
        }

        var waitingOnProp = submissionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItWaitingOn);
        if (waitingOnProp != null) {
          waitingOnProp.Value = questionIds[0].ToString();
          await waitingOnProp.SaveProp(submissionItem, _mediator);
        }

        var todoProp = submissionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItTodoItem);
        if (todoProp != null) {
          todoProp.Value = request.todoId.ToString();
          await todoProp.SaveProp(submissionItem, _mediator);
        }

        var addedByProp = submissionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItAddedBy);
        if (addedByProp != null) {
          addedByProp.Value = attribution.PresenceModelKey;
          await addedByProp.SaveProp(submissionItem, _mediator);
        }
      }

      
      ItemDto? questionDto = null;
      if (questionIds.Count == 0) { throw new Exception($"Survey with id {surveyItem.Id} has no questions"); }
      if (!isNewSubmission) {      
        var id = submissionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItWaitingOn)?.Value.AsInt();
        if (id == null || id == 0) {          
          return new SubmissionResponse {
            submissionId = submissionItem.Id,
            status = "Finished",
            answered = submissionItem.Relations.Count(r => r.RelatedItemTypeId == (int)WeItemType.ResponseModel && r.RelatedItemId.HasValue),
            regarding = surveyReguarding,            
            message = "Thanks looks good, dont forget to use completeTodo to mark your todo as complete."
          };
        } else {
          questionDto = await _context.GetItemDtoById(id.Value, cancellationToken);
          if (questionDto == null) { throw new Exception($"Failed to find question item for survey item with id {request.surveyId}"); }
        }        
      } else {
        questionDto = await _context.GetItemDtoById(questionIds[0], cancellationToken);
        if (questionDto == null) { throw new Exception($"Failed to find question item for survey item with id {request.surveyId}"); }
      }         

      var optionIds = questionDto.Relations
        .Where(r => r.RelatedItemTypeId == (int)WeItemType.OptionModel && r.RelatedItemId.HasValue)        
        .Select(r => r.RelatedItemId!.Value).ToList();
      var options = await _mediator.Send(new GetItemsByIdsQuery(optionIds), cancellationToken);
      var sortedOptions = options.OrderBy(o => o.IncomingRelations.FirstOrDefault()?.Rank ?? 0).ToList();
      var listOptions = sortedOptions.Select(o => new SubmissionOption {
        code = o.Properties.FirstOrDefault(p => p.Name == Cx.ItCode)?.Value ?? "",
        text = o.Properties.FirstOrDefault(p => p.Name == Cx.ItOption)?.Value ?? ""
      }).ToList();
      var isRequired = questionDto.Properties.FirstOrDefault(p => p.Name == Cx.ItRequired)?.Value.AsBoolean() ?? false;

      return new SubmissionResponse {
        submissionId = submissionItem.Id,
        status = "InProgress",
        answered = submissionItem.Relations.Count(r => r.RelatedItemTypeId == (int)WeItemType.ResponseModel && r.RelatedItemId.HasValue),
        regarding = surveyReguarding,
        question = new SubmissionQuestion() {
          id = questionDto.Id,
          number = questionDto.Properties.FirstOrDefault(p => p.Name == Cx.ItNumber)?.Value ?? "",
          text = questionDto.Properties.FirstOrDefault(p => p.Name == Cx.ItQuestion)?.Value ?? "",
          type = questionDto.Properties.FirstOrDefault(p => p.Name == Cx.ItType)?.Value == ((int)WeItemType.QuestionOpenEnded).ToString() ? "OpenEnded" : "Choice",
          required = isRequired,
          options = listOptions
        },
        message = "Please use addAnswer "+(isRequired?"":"or skipAnswer ")+"tool to submit your response."
      };
    }

  }

  public class SubmissionResponse {
    public int submissionId { get; set; }
    public string status { get; set; } = "InProgress"; // InProgress|Finished
    public int answered { get; set; } = 0;                       // no "of m" — branching makes totals lie
    public ItemSummaryDto? regarding { get; set; }                // on start/resume only
    public SubmissionQuestion? question { get; set; }
    public string? error { get; set; }
    public string? message { get; set; }
  }

  public class SubmissionQuestion {
    public int id { get; set; } = 0;
    public string number { get; set; } = ""; // optional, for display only
    public string text { get; set; } = "";
    public string type { get; set; } = "Choice"; // Choice|OpenEnded
    public bool required { get; set; } = false;
    public List<SubmissionOption> options { get; set; } = new List<SubmissionOption>();
  }

  public class SubmissionOption {
    public string code { get; set; } = "";
    public string text { get; set; } = "";
  }

}
