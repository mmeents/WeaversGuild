using MediatR;
using Weavers.Core.Handlers.Survey;

namespace Weavers.Api.Extensions {
  public static class SurveyEndpoints {

    public static WebApplication MapSurveyEndpoints(this WebApplication app) {
      var group = app.MapGroup("/api/survey").WithTags("Survey");

      group.MapPost("/openSurvey", async (OpenSurveyCommand command, IMediator mediator) => {
        var result = await mediator.Send(command);
        return Results.Ok(result);
      }).WithName("OpenSurvey").WithOpenApi();

      group.MapPost("/addSubmission", async (AddSurveySubmissionCommand command, IMediator mediator) => {
        try { 
        var result = await mediator.Send(command);

        return Results.Ok(result);
        } catch (Exception ex) {
          return Results.Problem(ex.Message);
        }
      }).WithName("AddSurveySubmission").WithOpenApi();

      group.MapPost("/addAnswer", async (AddAnswerCommand command, IMediator mediator) => {
        try {
          var result = await mediator.Send(command);
          return Results.Ok(result);
        } catch (Exception ex) {
          return Results.Problem(ex.Message);
        }
      }).WithName("AddSurveyAnswer").WithOpenApi();

      group.MapPost("/skipAnswer", async (SkipAnswerCommand command, IMediator mediator) => {
        try {
          var result = await mediator.Send(command);
          return Results.Ok(result);
        } catch (Exception ex) {
          return Results.Problem(ex.Message);
        }
      }).WithName("SkipSurveyAnswer").WithOpenApi();

      group.MapGet("/SurveyResults/{surveyId:int}", async (int surveyId, IMediator mediator) => {
        try {
          var result = await mediator.Send(new GetSurveyResultsCommand(surveyId));
          return Results.Ok(result);
        } catch (Exception ex) {
          return Results.Problem(ex.Message);
        }
      }).WithName("GetSurveyResults").WithOpenApi();

      return app;
    }

  }
}
