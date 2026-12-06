using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MCPSharp;
using Weavers.Core.Constants;
using Weavers.Core.Service;

namespace Weavers.Core.Tools {
  public class SurveyTools {
    private static ISurveyToolsHandler GetTools() => DiBridgeService.GetService<ISurveyToolsHandler>();

    [McpTool(Cx.CmdAddSurvey, Cx.CmdAddSurveyDesc)]
    public static async Task<string> AddSurvey(
      [Description("Folder Id to add survey to")] int folderId,
      [Description("Name of the survey")] string name,
      [Description("Version of the survey")] string version,
      [Description("Reference item id for the survey")] int refItemId
    ) => await GetTools().AddSurvey(folderId, name, version, refItemId);

    [McpTool(Cx.CmdAddQuestion, Cx.CmdAddQuestionDesc)]
    public static async Task<string> AddQuestion(
      [Description("Survey Id to add question to")] int surveyId,
      [Description("Question number")] string questionNum,
      [Description("Question type id; either  QuestionSingleChoice = 361 or QuestionOpenEnded = 363")] int questionTypeId,
      [Description("Question text")] string questionText,
      [Description("Is the question required?")] bool required
    ) => await GetTools().AddQuestion(surveyId, questionNum, questionTypeId, questionText, required);

    [McpTool(Cx.CmdAddQuestionOption, Cx.CmdAddQuestionOptionDesc)]
    public static async Task<string> AddQuestionOption(
      [Description("Question Id to add option to")] int questionId,
      [Description("Option code")] string optionCode,
      [Description("Option text")] string optionText,
      [Description("Option score. Amount to add if selected.")] int score,
      [Description("Next question Id, for branching beyond normal next question. Use zero if there is no next question. Question must be a member of the survey.")] int nextQuestionId,
      [Description("Does this option end the survey? For knock out questions beyond normal last question ends.")] bool endsSurvey
    ) => await GetTools().AddQuestionOption(questionId, optionCode, optionText, score, nextQuestionId, endsSurvey);

    [McpTool(Cx.CmdOpenSurvey, Cx.CmdOpenSurveyDesc)]
    public static async Task<string> OpenSurvey(
      [Description("Survey Id to open")] int surveyId      
    ) => await GetTools().OpenSurvey(surveyId);

    [McpTool(Cx.CmdAddSubmission, Cx.CmdAddSubmissionDesc)]
    public static async Task<string> AddSurveySubmission(
      [Description("Survey Id to add submission to")] int surveyId,
      [Description("The Todo Id your working for desk attribution.")] int todoId
    ) => await GetTools().AddSurveySubmission(surveyId, todoId);

    [McpTool(Cx.CmdAddAnswer, Cx.CmdAddAnswerDesc)]
    public static async Task<string> AddSurveyAnswer(
      [Description("Submission Id to add answer to")] int submissionId,
      [Description("Question Id to add answer to")] int questionId,
      [Description("Answer code, leave empty string if not applicable, this is the options code string.")] string answerCode,
      [Description("Answer text, required for open ended questions, accepted for both.")] string answerText
    ) => await GetTools().AddSurveyAnswer(submissionId, questionId, answerCode, answerText);

    [McpTool(Cx.CmdSkipAnswer, Cx.CmdSkipAnswerDesc)]
    public static async Task<string> SkipSurveyAnswer(
      [Description("Submission Id to skip answer for")] int submissionId,
      [Description("Question Id to skip answer for, question must not be required.")] int questionId
    ) => await GetTools().SkipSurveyAnswer(submissionId, questionId);

    [McpTool(Cx.CmdCloseSurvey, Cx.CmdCloseSurveyDesc)]
    public static async Task<string> CloseSurvey(
      [Description("Survey Id to close")] int surveyId
    ) => await GetTools().CloseSurvey(surveyId);

    [McpTool(Cx.CmdSurveyResults, Cx.CmdSurveyResultsDesc)]
    public static async Task<string> GetSurveyResults(
      [Description("Survey Id to get results for")] int surveyId
    ) => await GetTools().GetSurveyResults(surveyId);

  }
}
