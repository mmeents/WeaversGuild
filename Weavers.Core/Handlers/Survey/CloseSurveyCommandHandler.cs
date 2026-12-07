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
using Weavers.Core.Service;

namespace Weavers.Core.Handlers.Survey {
  public record CloseSurveyCommand(int SurveyId) : IMcpRequest, IRequest<ItemDto?>;
  public class CloseSurveyCommandHandler : IRequestHandler<CloseSurveyCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public CloseSurveyCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(CloseSurveyCommand request, CancellationToken cancellationToken) {
      var surveyItem = await _context.GetItemDtoById(request.SurveyId);
      if (surveyItem == null) { throw new Exception($"Survey item with id {request.SurveyId} not found"); }
      if (surveyItem.ItemTypeId != (int)WeItemType.SurveyModel) {
        throw new Exception($"Invalid survey item type {(WeItemType)surveyItem.ItemTypeId} valid types are {WeItemType.SurveyModel}");
      }

      var submissionIds = surveyItem.RelIds(WeItemType.SubmissionModel);
      var submissions = await _mediator.Send(new GetItemsByIdsQuery(submissionIds), cancellationToken);
      foreach(var submission in submissions) {
        if (submission.PropInt(Cx.ItStatus) != (int)WeItemType.SubmissionCompleted) {
          var subProp = submission.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
          if (subProp != null) {
            subProp.Value = WeItemType.SubmissionAbandoned.AsIntString();
            await subProp.SaveProp(submission, _mediator);
          }
        }
      }

      // set status to closed
      var statusProp = surveyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
      if (statusProp == null) { throw new Exception($"Failed to find status property for survey item with id {surveyItem.Id}"); }
      if (statusProp.Value != ((int)WeItemType.SurveyClosedState).ToString()) {
        statusProp.Value = ((int)WeItemType.SurveyClosedState).ToString();
        await statusProp.SaveProp(surveyItem, _mediator);
      }

      return surveyItem;
    }



  }
}
