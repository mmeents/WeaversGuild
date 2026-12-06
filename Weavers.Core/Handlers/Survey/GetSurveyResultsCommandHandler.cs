using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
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
  public record GetSurveyResultsCommand(int SurveyId) : IMcpRequest, IRequest<SurveyResultStats>;
  public class GetSurveyResultsCommandHandler : IRequestHandler<GetSurveyResultsCommand, SurveyResultStats> {
    private const int MaxTextLen = 1000;   // per text entry; keeps results readable across many models

    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;

    public GetSurveyResultsCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<SurveyResultStats> Handle(GetSurveyResultsCommand request, CancellationToken cancellationToken) {
      // ---- 1. get survey and validate ----
      var surveyItem = await _context.GetItemDtoById(request.SurveyId, cancellationToken);
      if (surveyItem == null) { throw new Exception($"Survey item with id {request.SurveyId} not found"); }
      if (surveyItem.ItemTypeId != (int)WeItemType.SurveyModel) {
        throw new Exception($"Invalid survey item type {(WeItemType)surveyItem.ItemTypeId} valid types are {WeItemType.SurveyModel}");
      }
      var surveyStatus = surveyItem.PropInt(Cx.ItStatus);
 //     if (surveyStatus == (int)WeItemType.SurveyDraftState) {
 //       throw new Exception($"Survey {surveyItem.Id} is still in draft; open it before requesting results.");
 //     }

      // ---- 2. batch load: 4 queries total, regardless of submission count ----
      var submissionIds = surveyItem.RelIds(WeItemType.SubmissionModel);
      var submissions = await _mediator.Send(new GetItemsByIdsQuery(submissionIds), cancellationToken);

      var responseIds = submissions.SelectMany(s => s.RelIds(WeItemType.ResponseModel)).ToList();
      var responses = await _mediator.Send(new GetItemsByIdsQuery(responseIds), cancellationToken);

      var questionIds = surveyItem.Relations
        .Where(r => r.RelatedItemTypeId == (int)WeItemType.QuestionModel && r.RelatedItemId.HasValue)
        .OrderBy(r => r.Rank)
        .Select(r => r.RelatedItemId!.Value).ToList();
      var questions = await _mediator.Send(new GetItemsByIdsQuery(questionIds), cancellationToken);

      var optionIds = questions.SelectMany(q => q.RelIds(WeItemType.OptionModel)).ToList();
      var options = await _mediator.Send(new GetItemsByIdsQuery(optionIds), cancellationToken);

      // ---- 3. lookups (never trust query result order) ----
      var questionById = questions.ToDictionary(q => q.Id);
      var optionById = options.ToDictionary(o => o.Id);
      var responseById = responses.ToDictionary(r => r.Id);

      // ---- 4. build empty result skeleton, questions in rank order, options in rank order ----
      var result = new SurveyResultStats {
        surveyId = surveyItem.Id,
        name = surveyItem.Name,
        version = surveyItem.Prop(Cx.ItVersion),
        status = surveyStatus == (int)WeItemType.SurveyDraftState ? "Draft" : 
          surveyStatus == (int)WeItemType.SurveyOpenState ? "Open" : "Closed",
        partial = surveyStatus == (int)WeItemType.SurveyOpenState
      };

      var questionResults = new Dictionary<int, SurveyQuestionResults>();   // questionId -> bucket
      var optionResults = new Dictionary<int, SurveyOptionResults>();       // optionId   -> bucket

      foreach (var qid in questionIds) {
        if (!questionById.TryGetValue(qid, out var q)) { continue; }
        var qr = new SurveyQuestionResults {
          id = q.Id,
          required = q.Prop(Cx.ItRequired) == "1",
          number = q.Prop(Cx.ItNumber),
          text = q.Prop(Cx.ItQuestion),
          type = q.PropInt(Cx.ItType) == (int)WeItemType.QuestionOpenEnded ? "OpenEnded" : "Choice"
        };

        var qOptions = q.RelIds(WeItemType.OptionModel)
          .Where(optionById.ContainsKey)
          .Select(id => optionById[id])
          .OrderBy(o => o.IncomingRelations.FirstOrDefault()?.Rank ?? 0);
        foreach (var o in qOptions) {
          var nextq = o.PropInt(Cx.ItNextQuestion);
          var or = new SurveyOptionResults { 
            code = o.Prop(Cx.ItCode), 
            text = o.Prop(Cx.ItOption),
            score = o.PropInt(Cx.ItScore),
            next = nextq == 0 ? null : nextq,
            endsSurvey = o.Prop(Cx.ItEndsSurvey) == "1" ? true : null,
          };
          qr.options.Add(or);
          optionResults[o.Id] = or;
        }

        questionResults[qid] = qr;
        result.questions.Add(qr);
      }

      // ---- 5. single pass over submissions -> responses, filling buckets ----
      if (surveyStatus != (int)WeItemType.SurveyDraftState) {


        var anyScored = options.Any(o => o.PropInt(Cx.ItScore) != 0);

        foreach (var sub in submissions) {
          var subStatus = sub.PropInt(Cx.ItStatus);
          var subModel = sub.Prop(Cx.ItAddedBy);
          var scoreTotal = 0;
          var knockedOut = false;

          foreach (var respId in sub.RelIds(WeItemType.ResponseModel)) {
            if (!responseById.TryGetValue(respId, out var resp)) { continue; }

            var qid = resp.PropInt(Cx.ItQuestion);
            if (!questionResults.TryGetValue(qid, out var qr)) { continue; }  // response to a question no longer in the survey

            var oid = resp.PropInt(Cx.ItOption);
            var text = resp.Prop(Cx.ItResponse).Trim();
            var model = FirstNonEmpty(resp.Prop(Cx.ItAddedBy), subModel, "unknown");

            // skip rows: no option and no text
            if (oid == 0 && text.Length == 0) { qr.skipped++; continue; }

            qr.answered++;

            if (oid > 0 && optionResults.TryGetValue(oid, out var or)) {
              or.count++;
              or.byModel[model] = or.byModel.GetValueOrDefault(model) + 1;

              var opt = optionById[oid];
              scoreTotal += opt.PropInt(Cx.ItScore);
              if (opt.Prop(Cx.ItEndsSurvey) == "1") { knockedOut = true; }
            }

            // open-ended answers AND choice rationales
            if (text.Length > 0) {
              qr.texts.Add(new SurveyTextResults {
                submissionId = sub.Id,
                addedBy = model,
                text = Clip(text)
              });
            }
          }

          // submission tallies
          result.submissions.total++;
          if (subStatus == (int)WeItemType.SubmissionInProgress) {
            result.submissions.inProgress++;
          } else if (subStatus == (int)WeItemType.SubmissionCompleted) {
            result.submissions.completed++;
          } else if (subStatus == (int)WeItemType.SubmissionAbandoned) {
            result.submissions.abandoned++;
          }

          if (knockedOut) { result.submissions.knockedOut++; }   // subset of completed

          if (anyScored) {
            result.scores.Add(new SurveyScoreResults {
              submissionId = sub.Id,
              addedBy = FirstNonEmpty(subModel, "unknown"),
              total = scoreTotal,
              status = knockedOut ? "KnockedOut" : StatusName(subStatus)
            });
          }
        }

        result.scores = result.scores.OrderByDescending(s => s.total).ThenBy(s => s.submissionId).ToList();
      }
      return result;
    }


    // "" and garbage -> 0, so empty Score / NextQuestion / Option props are safe

    private static string FirstNonEmpty(params string[] values) =>
      values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v)) ?? "";

    private static string Clip(string text) =>
      text.Length <= MaxTextLen ? text : text.Substring(0, MaxTextLen) + "…";

    private static string StatusName(int status) =>
      status == (int)WeItemType.SubmissionInProgress ? "InProgress"
      : status == (int)WeItemType.SubmissionCompleted ? "Completed"
      : status == (int)WeItemType.SubmissionAbandoned ? "Abandoned"
      : status.ToString();
  }

  public class SurveyResultStats {
    public int surveyId { get; set; } = 0;
    public string name { get; set; } = "";
    public string version { get; set; } = "";
    public string status { get; set; } = "";          // Open|Closed
    public bool partial { get; set; } = false;        // true while the survey is still open
    public SurveySubmissionResults submissions { get; set; } = new SurveySubmissionResults();
    public List<SurveyQuestionResults> questions { get; set; } = new List<SurveyQuestionResults>();
    public List<SurveyScoreResults> scores { get; set; } = new List<SurveyScoreResults>();   // empty when no option carries a score
  }

  public class SurveySubmissionResults {
    public int total { get; set; } = 0;
    public int inProgress { get; set; } = 0;
    public int completed { get; set; } = 0;
    public int abandoned { get; set; } = 0;
    public int knockedOut { get; set; } = 0;          // subset of completed
  }

  public class SurveyQuestionResults {
    public int id { get; set; } = 0;
    public string number { get; set; } = "";
    public string type { get; set; } = "";
    public string text { get; set; } = "";
    public bool required { get; set; } = false;
    public int answered { get; set; } = 0;
    public int skipped { get; set; } = 0;
    public int reached => answered + skipped;         // percentage base under branching
    public List<SurveyOptionResults> options { get; set; } = new List<SurveyOptionResults>();
    public List<SurveyTextResults> texts { get; set; } = new List<SurveyTextResults>();
  }

  public class SurveyOptionResults {
    public string code { get; set; } = "";
    public string text { get; set; } = "";    
    public int score { get; set; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? next { get; set; } = null;   // next question id, if any

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? endsSurvey { get; set; } 

    public int count { get; set; } = 0;
    public Dictionary<string, int> byModel { get; set; } = new Dictionary<string, int>();
  }

  public class SurveyTextResults {
    public int submissionId { get; set; } = 0;
    public string addedBy { get; set; } = "";
    public string text { get; set; } = "";
  }

  public class SurveyScoreResults {
    public int submissionId { get; set; } = 0;
    public string addedBy { get; set; } = "";
    public int total { get; set; } = 0;
    public string status { get; set; } = "";          // InProgress|Completed|Abandoned|KnockedOut
  }

}
