using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Storytime;
using Weavers.Core.Handlers.Survey;
using Weavers.Core.Models;

namespace Weavers.Core.Tools {

  public interface ISurveyToolsHandler {
    Task<string> AddSurvey(int folderId, string name, string version, int refItemId);
    Task<string> AddQuestion(int surveyId, string questionNum, int questionTypeId, string questionText, bool required);
    Task<string> AddQuestionOption(int questionId, string optionCode, string optionText, int score, int nextQuestionId, bool endsSurvey);
    Task<string> OpenSurvey(int surveyId);
    Task<string> AddSurveySubmission(int surveyId, int todoId);
    Task<string> AddSurveyAnswer(int submissionId, int questionId, string answerCode, string answerText);
    Task<string> SkipSurveyAnswer(int submissionId, int questionId);
    Task<string> CloseSurvey(int surveyId);
    Task<string> GetSurveyResults(int surveyId);

  }
  public class SurveyToolsHandler : ISurveyToolsHandler {

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SurveyToolsHandler> _logger;
    public SurveyToolsHandler(IServiceScopeFactory scopeFactory, ILogger<SurveyToolsHandler> logger) {
      _scopeFactory = scopeFactory;
      _logger = logger;
    }
    public async Task<string> AddSurvey(int folderId, string name, string version, int refItemId) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();        
        var result = await mediator.Send(new AddSurveyCommand(folderId, name, version, refItemId));
        if (result == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddSurvey, 0);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddSurvey, await context.ToSummary(result, false));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddSurvey, 0, $"Failed to add survey {name} {ex.Message}");
      }
    }

    public async Task<string> AddQuestion(int surveyId, string questionNum, int questionTypeId, string questionText, bool required) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var result = await mediator.Send(new AddQuestionCommand(surveyId, questionNum, questionTypeId, questionText, required));
        if (result == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddQuestion, 0);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddQuestion, await context.ToSummary(result, false));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddQuestion, 0, $"Failed to add question {questionNum} {ex.Message}");
      }
    }

    public async Task<string> AddQuestionOption(int questionId, string optionCode, string optionText, int score, int nextQuestionId, bool endsSurvey) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var result = await mediator.Send(new AddQuestionOptionCommand(questionId, optionCode, optionText, score, nextQuestionId, endsSurvey));
        if (result == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddQuestionOption, 0);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddQuestionOption, await context.ToSummary(result, false));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddQuestionOption, 0, $"Failed to add question option {optionCode} {ex.Message}");
      }
    }

    public async Task<string> OpenSurvey(int surveyId) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var result = await mediator.Send(new OpenSurveyCommand(surveyId));
        if (result == null) return _logger.DefaultAddEmptyMessage(Cx.CmdOpenSurvey, 0);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdOpenSurvey, await context.ToSummary(result, false));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdOpenSurvey, 0, $"Failed to open survey {surveyId} {ex.Message}");
      }
    }


    public async Task<string> AddSurveySubmission(int surveyId, int todoId) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var result = await mediator.Send(new AddSurveySubmissionCommand(surveyId, todoId));
        if (result == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddSubmission, 0);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddSubmission, result);
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddSubmission, 0, $"Failed to add survey submission {surveyId} {ex.Message}");
      }
    }

    public async Task<string> AddSurveyAnswer(int submissionId, int questionId, string answerCode, string answerText) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var result = await mediator.Send(new AddAnswerCommand(submissionId, questionId, answerCode, answerText));
        if (result == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddAnswer, 0);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddAnswer, result);
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddAnswer, 0, $"Failed to add survey answer {submissionId} {ex.Message}");
      }
    }

    public async Task<string> SkipSurveyAnswer(int submissionId, int questionId) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var result = await mediator.Send(new SkipAnswerCommand(submissionId, questionId));
        if (result == null) return _logger.DefaultAddEmptyMessage(Cx.CmdSkipAnswer, 0);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdSkipAnswer, result);
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdSkipAnswer, 0, $"Failed to skip survey answer {submissionId} {ex.Message}");
      }
    }

    public async Task<string> CloseSurvey(int surveyId) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var result = await mediator.Send(new CloseSurveyCommand(surveyId));
        if (result == null) return _logger.DefaultAddEmptyMessage(Cx.CmdCloseSurvey, 0);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdCloseSurvey, await context.ToSummary(result, false));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdCloseSurvey, 0, $"Failed to close survey {surveyId} {ex.Message}");
      }
    }

    public async Task<string> GetSurveyResults(int surveyId) {
      try {
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var result = await mediator.Send(new GetSurveyResultsCommand(surveyId));
        if (result == null) return _logger.DefaultAddEmptyMessage(Cx.CmdSurveyResults, 0);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdSurveyResults, result);
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdSurveyResults, 0, $"Failed to get survey results {surveyId} {ex.Message}");
      }
    }



  }
}
