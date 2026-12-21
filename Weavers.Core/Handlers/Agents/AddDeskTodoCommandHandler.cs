using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Agents {
  public record AddDeskTodoCommand(int deskId, string todoName, int refId, string promptTemplate) : IMcpRequest, IRequest<ItemDto?>;

  public class AddDeskTodoCommandHandler : IRequestHandler<AddDeskTodoCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _dbContext;
    public AddDeskTodoCommandHandler(IMediator mediator, FabricDbContext dbContext) {
      _mediator = mediator;
      _dbContext = dbContext;
    }

    public async Task<ItemDto?> Handle(AddDeskTodoCommand request, CancellationToken cancellationToken) {

      var item = await _dbContext.GetItemDtoById(request.deskId);
      if (item == null) throw new InvalidOperationException($"Desk item with ID {request.deskId} not found.");
      if (item.ItemTypeId != (int)WeItemType.DeskModel && item.ItemTypeId != (int)WeItemType.DeskLogModel) throw new InvalidOperationException($"Item with ID {request.deskId} is not a DeskModel.");


      var name = request.todoName;
      if (string.IsNullOrWhiteSpace(request.todoName)) {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(request.deskId)) + 1;
        name = $"Todo {nextRank}";
      }

      var newItem = await _mediator.Send(
        new CreateRelatedItemCommand(request.deskId, (int)WeRelationTypes.Contains,
          (int)WeItemType.TodoModel, name, "", "{}"));

      if (newItem == null) { throw new Exception("Failed to create new item"); }

      var promptTemplateProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItUserPromptTemplate);
      if (promptTemplateProp != null && !string.IsNullOrEmpty(request.promptTemplate)) {
        promptTemplateProp.Value = request.promptTemplate;
        await promptTemplateProp.SaveProp(newItem, _mediator);
      }

      if (request.refId != 0) {
        var refItem = await _mediator.Send(new GetItemByIdQuery(request.refId));
        var refIdProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItReferenceItem);
        if (refIdProp != null && refItem != null) {
          refIdProp.ReferenceItemTypeId = refItem.ItemTypeId;
          refIdProp.Value = request.refId.ToString();
          await refIdProp.SaveProp(newItem, _mediator);
        }
      }      

      return newItem;
    }
  }

}
