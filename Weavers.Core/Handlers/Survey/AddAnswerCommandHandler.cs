using MediatR;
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


namespace Weavers.Core.Handlers.Survey {

  public record AddAnswerCommand(int submissionId, int questionId, string answerCode, string answerText) : IMcpRequest, IRequest<SubmissionResponse>;
  public class AddAnswerCommandHandler : IRequestHandler<AddAnswerCommand, SubmissionResponse> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;

    public AddAnswerCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<SubmissionResponse> Handle(AddAnswerCommand request, CancellationToken cancellationToken) {
      // load submission details
      var submissionItem = await _context.GetItemDtoById(request.submissionId);
      if (submissionItem == null) { throw new Exception($"Submission item with id {request.submissionId} not found"); }
      if (submissionItem.ItemTypeId != (int)WeItemType.SubmissionModel) {
        throw new Exception($"Invalid submission item type {(WeItemType)submissionItem.ItemTypeId} valid types are {WeItemType.SubmissionModel}");
      }
      var statusPropSub = submissionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
      if (statusPropSub == null) { throw new Exception($"Failed to find status property for submission item with id {submissionItem.Id}"); }
      if (statusPropSub.Value != ((int)WeItemType.SubmissionInProgress).ToString()) {
        throw new Exception($"Cannot add answer because submission with id {submissionItem.Id} is not in progress");
      }

      var subTodoId = submissionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItTodoItem)?.Value.AsInt() ?? 0;
      if (subTodoId == 0) { throw new Exception($"Failed to find todo item for submission {request.submissionId}"); }

      var surveyId = submissionItem.GetParentId();
      if (surveyId == 0) {
        throw new Exception($"Failed to find parent survey for submission {request.submissionId}");
      }

      // load survey details
      var surveyItem = await _context.GetItemDtoById(surveyId, cancellationToken);
      if (surveyItem == null) { throw new Exception($"Survey item with id {surveyId} not found"); }
      if (surveyItem.ItemTypeId != (int)WeItemType.SurveyModel) {
        throw new Exception($"Invalid survey item type {(WeItemType)surveyItem.ItemTypeId} valid types are {WeItemType.SurveyModel}");
      }

      var statusPropSurvey = surveyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
      if (statusPropSurvey == null) { throw new Exception($"Failed to find status property for survey item with id {surveyItem.Id}"); }
      if (statusPropSurvey.Value != ((int)WeItemType.SurveyOpenState).ToString()) {
        throw new Exception($"Cannot submit because survey with id {surveyItem.Id} is not in open status");
      }

    // if we decide to include the reguarding item per question re enable the code, here and in response.
    //  var refItemId = surveyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItReferenceItem)?.Value.AsInt() ?? 0;
    //  ItemSummaryDto? surveyReguarding = null;
    //  if (refItemId > 0) {
    //    var refItem = await _context.GetItemDtoById(refItemId, cancellationToken);
    //    if (refItem == null) { throw new Exception($"Reference item with id {refItemId} not found"); }
    //    bool isConentShow = refItem.ItemTypeId.IsContentType();
    //    surveyReguarding = await _context.ToSummary(refItem, isConentShow, cancellationToken);
    //  }

      ResolveAttributionQueryResult? attribution = null;
      if (subTodoId > 0) {
        attribution = await _mediator.Send(new ResolveAttributionQuery(subTodoId), cancellationToken);
      }
      if (attribution == null) {
        throw new Exception($"Failed to resolve attribution for todo id {subTodoId}");
      }

      // find and get the current question
      var waitingOnQuestonId = submissionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItWaitingOn)?.Value.AsInt() ?? 0;
      if (waitingOnQuestonId != request.questionId) { throw new Exception($"Submission item with id {submissionItem.Id} is not waiting on question with id {request.questionId}"); }

      var questionIds = surveyItem.Relations
       .Where(r => r.RelatedItemTypeId == (int)WeItemType.QuestionModel && r.RelatedItemId.HasValue)
       .OrderBy(r => r.Rank)
       .Select(r => r.RelatedItemId!.Value).ToList();
      if (questionIds.Count == 0) { throw new Exception($"Survey with id {surveyItem.Id} has no questions"); }

      var existingIndex = questionIds.IndexOf(request.questionId);
      if (existingIndex == -1) { throw new Exception($"Question with id {request.questionId} not found in survey with id {surveyItem.Id}"); } 
      
      // load question details vaidate
      var questionItem = await _context.GetItemDtoById(request.questionId);
      if (questionItem == null) { throw new Exception($"Question item with id {request.questionId} not found"); }
      if (questionItem.ItemTypeId != (int)WeItemType.QuestionModel) {
        throw new Exception($"Invalid question item type {(WeItemType)questionItem.ItemTypeId} valid types are {WeItemType.QuestionModel}");
      }
      var questionNumber = questionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNumber)?.Value ?? "";

      var optionIds = questionItem.Relations
        .Where(r => r.RelatedItemTypeId == (int)WeItemType.OptionModel && r.RelatedItemId.HasValue)
        .Select(r => r.RelatedItemId!.Value).ToList();

      // next question and find answer details from options.
      ItemDto? selectedOption = null;      
      string resText = "";
      int? nextQuestionId = null;
      int questionTypeId = questionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItType)?.Value.AsInt() ?? 0;
      if (questionTypeId == (int)WeItemType.QuestionOpenEnded) {
        var answerText = string.IsNullOrWhiteSpace(request.answerText) ? null : request.answerText;
        if (string.IsNullOrEmpty(answerText)) {
          throw new Exception($"Answer text cannot be empty for open-ended question with id {questionItem.Id}");
        }
        resText = StringExt.Blurb(answerText);
        // find next question
        if (existingIndex + 1 < questionIds.Count) {
          nextQuestionId = questionIds[existingIndex + 1];
        } else {
          nextQuestionId = 0;
        }
      } else if (questionTypeId == (int)WeItemType.QuestionSingleChoice) {
        var options = await _mediator.Send(new GetItemsByIdsQuery(optionIds), cancellationToken);
        var code = (request.answerCode ?? "").Trim();
        selectedOption = options.FirstOrDefault(o => string.Equals(
          (o.Properties.FirstOrDefault(p => p.Name == Cx.ItCode)?.Value ?? "").Trim(),
          code, StringComparison.OrdinalIgnoreCase));

        if (selectedOption == null) {
          var valid = string.Join(", ", options.Select(o => o.Properties.FirstOrDefault(p => p.Name == Cx.ItCode)?.Value));
          throw new Exception($"Code '{request.answerCode}' is not valid for question {questionNumber}. Valid codes: {valid}");
        }
        resText = selectedOption?.Properties.FirstOrDefault(p => p.Name == Cx.ItCode)?.Value ?? "";
        var endsSurvey = selectedOption?.Properties.FirstOrDefault(p => p.Name == Cx.ItEndsSurvey)?.Value.AsBoolean() ?? false;
        if (endsSurvey) {
          nextQuestionId = 0;
        } else {
          nextQuestionId = selectedOption?.Properties.FirstOrDefault(p => p.Name == Cx.ItNextQuestion)?.Value.AsInt() ?? 0;
          if (nextQuestionId == 0) {
            nextQuestionId = existingIndex + 1 < questionIds.Count ? questionIds[existingIndex + 1] : 0;
          } else {
            if (!questionIds.Contains(nextQuestionId.Value)) {
              throw new Exception($"Next question with id {nextQuestionId.Value} is not a valid question for survey with id {surveyItem.Id}");
            }
          }            
        }
      } else {
        throw new Exception($"Invalid question type id {questionTypeId} for question with id {questionItem.Id}");
      }

      ItemDto? nextQuestionItem = null;
      if (nextQuestionId.HasValue && nextQuestionId.Value > 0){
        nextQuestionItem = await _context.GetItemDtoById(nextQuestionId.Value);
        if (nextQuestionItem == null) { throw new Exception($"Next question item with id {nextQuestionId.Value} not found"); }
        if (nextQuestionItem.ItemTypeId != (int)WeItemType.QuestionModel) {
          throw new Exception($"Invalid next question item type {(WeItemType)nextQuestionItem.ItemTypeId} valid type is {WeItemType.QuestionModel}");
        }
      }

      var isSurveyCompleted = false;
      SubmissionQuestion? questionNext = null;
      if (nextQuestionItem != null) {
        var nextOptionIds = nextQuestionItem.Relations
          .Where(r => r.RelatedItemTypeId == (int)WeItemType.OptionModel && r.RelatedItemId.HasValue)
          .Select(r => r.RelatedItemId!.Value).ToList();
        var options = await _mediator.Send(new GetItemsByIdsQuery(nextOptionIds), cancellationToken);
        var sortedOptions = options.OrderBy(o => o.IncomingRelations.FirstOrDefault()?.Rank ?? 0).ToList();

        var listOptions = sortedOptions.Select(o => new SubmissionOption {
          code = o.Properties.FirstOrDefault(p => p.Name == Cx.ItCode)?.Value ?? "",
          text = o.Properties.FirstOrDefault(p => p.Name == Cx.ItOption)?.Value ?? ""
        }).ToList();

        var isRequired = nextQuestionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRequired)?.Value.AsBoolean() ?? false;

        questionNext = new SubmissionQuestion() {
          id = nextQuestionItem.Id,
          number = nextQuestionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNumber)?.Value ?? "",
          text = nextQuestionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItQuestion)?.Value ?? "",
          type = nextQuestionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItType)?.Value == ((int)WeItemType.QuestionOpenEnded).ToString() ? "OpenEnded" : "Choice",
          required = isRequired,
          options = listOptions
        };
      }

      // write the answer to graph 
      var AnswerName = StringExt.Blurb($"Question {questionNumber}: {resText}");
      var responseItem = await _mediator.Send(
        new CreateRelatedItemCommand(submissionItem.Id, (int)WeRelationTypes.Contains,
          (int)WeItemType.ResponseModel, AnswerName, "", "{}"), cancellationToken);
      if (responseItem == null) { throw new Exception($"Failed to create answer item for survey item with id {surveyId}"); }

      var numberProp = responseItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNumber);
      if (numberProp != null) {
        numberProp.Value = questionNumber;
        await numberProp.SaveProp(responseItem, _mediator);
      }

      var questionProp = responseItem.Properties.FirstOrDefault(p => p.Name == Cx.ItQuestion);
      if (questionProp != null) {
        questionProp.Value = questionItem.Id.ToString();        
        await questionProp.SaveProp(responseItem, _mediator);
      }

      var optionProp = responseItem.Properties.FirstOrDefault(p => p.Name == Cx.ItOption);
      if (optionProp != null) {
        optionProp.Value = selectedOption?.Id.ToString() ?? "";
        await optionProp.SaveProp(responseItem, _mediator);
      }

      var responseTextProp = responseItem.Properties.FirstOrDefault(p => p.Name == Cx.ItResponse);
      if (responseTextProp != null) {
        responseTextProp.Value = string.IsNullOrWhiteSpace(request.answerText) ? null : request.answerText;
        await responseTextProp.SaveProp(responseItem, _mediator);
      }

      var addedByProp = responseItem.Properties.FirstOrDefault(p => p.Name == Cx.ItAddedBy);
      if (addedByProp != null) {
        addedByProp.Value = attribution!.PresenceModelKey;
        await addedByProp.SaveProp(responseItem, _mediator);
      }

      // update submission waiting on and status

      if (nextQuestionId.HasValue && nextQuestionId.Value > 0) { 
        var nextQuestionWaitProp = submissionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItWaitingOn);
        if (nextQuestionWaitProp != null) {
          nextQuestionWaitProp.Value = nextQuestionId.Value.ToString();
          await nextQuestionWaitProp.SaveProp(submissionItem, _mediator);
        }
      } else {
        var nextQuestionWaitProp = submissionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItWaitingOn);
        nextQuestionWaitProp!.Value = "0";
        await nextQuestionWaitProp.SaveProp(submissionItem, _mediator);
        
        var statusProp = submissionItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
        if (statusProp != null) {
          statusProp.Value = ((int)WeItemType.SubmissionCompleted).ToString();
          await statusProp.SaveProp(submissionItem, _mediator);
        }
        isSurveyCompleted = true;
      }

      return new SubmissionResponse {
        submissionId = submissionItem.Id,
        status = isSurveyCompleted? "Finished" : "InProgress",
        answered = submissionItem.Relations.Count(r => r.RelatedItemTypeId == (int)WeItemType.ResponseModel && r.RelatedItemId.HasValue) +1,
     //   regarding = surveyReguarding,
        question = questionNext,
        message = isSurveyCompleted ? "Survey finished, reminder use completeTodo to mark your todo as complete before you go." 
        : "Please use addAnswer " + (questionNext?.required == true ? "" : "or skipAnswer ") + "tool to submit your response."
      };


    }
  }
}
