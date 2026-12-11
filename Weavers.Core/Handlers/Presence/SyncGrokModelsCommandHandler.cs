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
using Weavers.Core.Models;
using Weavers.Core.Service;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Weavers.Core.Handlers.Presence {
  public record SyncGrokModelsCommand(int GatewayPresenceId) : IRequest<ItemDto?>;
  public class SyncGrokModelsCommandHandler : IRequestHandler<SyncGrokModelsCommand, ItemDto?> {
    private readonly IXAiGrokService _grokService;
    private readonly FabricDbContext _fabricDbContext;
    private readonly IMediator _mediator;
    public SyncGrokModelsCommandHandler(IXAiGrokService grokService,
      FabricDbContext fabricDbContext, IMediator mediator) {
      _grokService = grokService;
      _fabricDbContext = fabricDbContext;
      _mediator = mediator;
    }

    public async Task<ItemDto?> Handle(SyncGrokModelsCommand request, CancellationToken cancellationToken) {
      var gateway = await _fabricDbContext.GetItemDtoById(request.GatewayPresenceId, cancellationToken);
      if (gateway == null) {
        return null;
      }
      await _mediator.SetProperty(gateway, Cx.ItReSync, "0"); // Reset the re-sync flag

      if (gateway != null) {
        var models = await _grokService.GetLlmModelsAsync(cancellationToken);
        foreach (var model in models) {
          var existingModelItemId = gateway.Relations.FirstOrDefault(r => r.RelatedItemTypeId == (int)WeItemType.PresModelGrokModel && r.RelatedItemName == model.DisplayName)?.RelatedItemId ?? 0;
          if (model != null && existingModelItemId == 0) {
            var modelItem = await _mediator.Send(
              new CreateRelatedItemCommand(gateway.Id, (int)WeRelationTypes.Contains,
                (int)WeItemType.PresModelGrokModel, model.DisplayName, "", "{}"), cancellationToken);
            if (modelItem != null) {
              await _mediator.SetProperty(modelItem, Cx.ItModelKey, model.Key); // store the model name as property.                   
            }
          }
        }
      }

      return gateway;
    }

  }
}
