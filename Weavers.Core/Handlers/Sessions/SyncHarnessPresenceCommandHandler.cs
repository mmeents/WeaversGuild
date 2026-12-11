using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Weavers.Core;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Models;
using Weavers.Core.Service;

namespace Weavers.Core.Handlers.Sessions {
  public record SyncHarnessPresenceCommand(int HarnessGatewayId, bool? HasLmStudio, bool? HasClaude, bool? HasComfy, bool? HasGrok) : IRequest<bool>;
  public class SyncHarnessPresenceCommandHandler : IRequestHandler<SyncHarnessPresenceCommand, bool> {
    private readonly FabricDbContext _dbContext;
    private readonly IMediator _mediator;
    private readonly IClaudeCodeService _claudeCodeService;
    private readonly IXAiGrokService _grokService;
    public SyncHarnessPresenceCommandHandler(FabricDbContext dbContext, IMediator mediator, IClaudeCodeService claudeCodeService, IXAiGrokService grokService) {
      _dbContext = dbContext;
      _mediator = mediator;
      _claudeCodeService = claudeCodeService;
      _grokService = grokService;
    }

    public async Task<bool> Handle(SyncHarnessPresenceCommand request, CancellationToken cancellationToken) {

      // ---- validate the request and harness item ----
      if (request == null || request.HasLmStudio == null) return false;
      var harness = await _dbContext.GetItemDtoById(request.HarnessGatewayId);
      if (harness == null) { return false; }


      // ---- set up the LmStudio presence if needed ----
      var hasLmStudioProp = harness.Properties.FirstOrDefault(p => p.Name == Cx.ItHasLmStudioPresence);
      if (hasLmStudioProp != null) {
        var hasLmStudioValue = hasLmStudioProp.Value.AsBoolean();
        if (hasLmStudioValue != request.HasLmStudio) {  // different
          hasLmStudioProp.Value = request.HasLmStudio.ToString();
          await hasLmStudioProp.SaveProp(harness, _mediator);
        }

        var presenceItemId = harness.Relations.FirstOrDefault(r => r.RelatedItemTypeId == (int)WeItemType.PresenceLmStudioGatewayModel)?.RelatedItemId ?? 0;
        if (request.HasLmStudio.Value) {            
          if (presenceItemId == 0) {
            var presenceItem = await _mediator.Send(
              new CreateRelatedItemCommand(harness.Id, (int)WeRelationTypes.Contains,
                (int)WeItemType.PresenceLmStudioGatewayModel, "LmStudio Gateway", "", "{}"), cancellationToken).ConfigureAwait(false);
          }
        } else {
          if (presenceItemId != 0) {
            await _mediator.Send(new DeleteItemCommand(presenceItemId), cancellationToken);
          }
        }        
      }

      // setukp the Claude presence if needed

      var hasClaudeProp = harness.Properties.FirstOrDefault(p => p.Name == Cx.ItHasClaudePresence);
      var hasClaudeValue = hasClaudeProp?.Value.AsBoolean() ?? false;
      if (hasClaudeProp != null) {        

        var gatewayItemId = harness.Relations.FirstOrDefault(r => r.RelatedItemTypeId == (int)WeItemType.PresenceClaudeGatewayModel)?.RelatedItemId ?? 0;

        if (hasClaudeValue) {            
          if (gatewayItemId == 0) {
            var presenceItem = await _mediator.Send(
              new CreateRelatedItemCommand(harness.Id, (int)WeRelationTypes.Contains,
                (int)WeItemType.PresenceClaudeGatewayModel, "Claude Gateway", "", "{}"), cancellationToken).ConfigureAwait(false);

            if (presenceItem != null) {
              var models = await _claudeCodeService.GetLlmModelsAsync(harness.Id, cancellationToken);
              foreach (var model in models) {
                if (model != null) {
                  var modelItem = await _mediator.Send(
                    new CreateRelatedItemCommand(presenceItem.Id, (int)WeRelationTypes.Contains,
                      (int)WeItemType.PresModelClaudeModel, model.DisplayName, "", "{}"), cancellationToken).ConfigureAwait(false);
                  if (modelItem != null) {
                    await _mediator.SetProperty(modelItem, Cx.ItModelKey, model.Key); // store the model name as property.                   
                  }
                }
              }
            }

          }
        } else { 
          if (gatewayItemId != 0) {
            await _mediator.Send(new DeleteItemCommand(gatewayItemId), cancellationToken);
          }
        }      
      }


      // setup the Grok presence if needed
      var requestGrokBoolValue = request.HasGrok ?? false;
      var hasGrokProp = harness.Properties.FirstOrDefault(p => p.Name == Cx.ItHasGrokPresence);
      if (hasGrokProp == null) { // first time the property may not be there yet add it as it was upgraded in.
        hasGrokProp = await _mediator.Send(new AddUpdateItemPropertyCommand(0, harness.Id, Cx.ItHasGrokPresence, requestGrokBoolValue ? "1" : "0",
          (int)WeDataType.Boolean, (int)WeEditorType.Boolean, null, 4), cancellationToken);
      } else { // else get saved values.
        var propHasGrokBoolValue = hasGrokProp.Value.AsBoolean();
        if (propHasGrokBoolValue != requestGrokBoolValue) {  // different
          hasGrokProp.Value = requestGrokBoolValue ? "1" : "0";
          await hasGrokProp.SaveProp(harness, _mediator);
        }
      }

      if (requestGrokBoolValue) {
        var gatewayItemId = harness.Relations.FirstOrDefault(r => r.RelatedItemTypeId == (int)WeItemType.PresenceGrokGatewayModel)?.RelatedItemId ?? 0;
        ItemDto? presenceItem = null;
        if (gatewayItemId == 0) {
          presenceItem = await _mediator.Send(
            new CreateRelatedItemCommand(harness.Id, (int)WeRelationTypes.Contains,
              (int)WeItemType.PresenceGrokGatewayModel, "Grok Gateway", "", "{}"), cancellationToken);
          gatewayItemId = presenceItem?.Id ?? 0;
        } else {
          presenceItem = await _dbContext.GetItemDtoById(gatewayItemId, cancellationToken);
        }

        if (presenceItem != null) {
          var models = await _grokService.GetLlmModelsAsync(cancellationToken);
          foreach (var model in models) {
            var existingModelItemId = presenceItem.Relations.FirstOrDefault(r => r.RelatedItemTypeId == (int)WeItemType.PresModelGrokModel && r.RelatedItemName == model.DisplayName)?.RelatedItemId ?? 0;
            if (model != null && existingModelItemId == 0) {
              var modelItem = await _mediator.Send(
                new CreateRelatedItemCommand(presenceItem.Id, (int)WeRelationTypes.Contains,
                  (int)WeItemType.PresModelGrokModel, model.DisplayName, "", "{}"), cancellationToken);
              if (modelItem != null) {
                await _mediator.SetProperty(modelItem, Cx.ItModelKey, model.Key); // store the model name as property.                   
              }
            }
          }
        }
      } else {
        var gatewayItemId = harness.Relations.FirstOrDefault(r => r.RelatedItemTypeId == (int)WeItemType.PresenceGrokGatewayModel)?.RelatedItemId ?? 0;
        if (gatewayItemId != 0) {
          await _mediator.Send(new DeleteItemCommand(gatewayItemId), cancellationToken);
        }
      }
      

      // setup the Comfy presence if needed
      var hasComfyProp = harness.Properties.FirstOrDefault(p => p.Name == Cx.ItHasComfyPresence);
      var hasComfyValue = hasComfyProp?.Value.AsBoolean() ?? false;

      if (hasComfyProp != null && hasComfyValue != request.HasComfy) {  // different
        hasComfyValue = request.HasComfy ?? false;
        hasComfyProp.Value = hasComfyValue.ToString();
        await hasComfyProp.SaveProp(harness, _mediator);
      }

      if (hasComfyProp != null) {        

        var gatewayItemId = harness.Relations.FirstOrDefault(r => r.RelatedItemTypeId == (int)WeItemType.ComfyServiceModel)?.RelatedItemId ?? 0;

        if (hasComfyValue) {            
          if (gatewayItemId == 0) {
            var presenceItem = await _mediator.Send(
              new CreateRelatedItemCommand(harness.Id, (int)WeRelationTypes.Contains,
                (int)WeItemType.ComfyServiceModel, "Comfy Gateway", "", "{}"), cancellationToken).ConfigureAwait(false);
            if (presenceItem != null) {

              var WorkflowFolderItem = await _mediator.Send(
                new CreateRelatedItemCommand(presenceItem.Id, (int)WeRelationTypes.Contains,
                  (int)WeItemType.ComfyWorkflowFolderModel, "Configured Workflows", "", "{}"), cancellationToken).ConfigureAwait(false);

              var OperationsFolderItem = await _mediator.Send(
                new CreateRelatedItemCommand(presenceItem.Id, (int)WeRelationTypes.Contains,
                  (int)WeItemType.ComfyOperationsModel, "Operations", "", "{}"), cancellationToken).ConfigureAwait(false);

            }
          }
        } else { 
          if (gatewayItemId != 0) {
            await _mediator.Send(new DeleteItemCommand(gatewayItemId), cancellationToken);
          }
        }        
      }     

      return true;
    }
  }
}
