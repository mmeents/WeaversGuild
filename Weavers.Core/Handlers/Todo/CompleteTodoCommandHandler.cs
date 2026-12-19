using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Handlers.Presence;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Todo {
  public record CompleteTodoCommand(int TodoId, string TodoNote, int? ProducedItemId) : IMcpRequest, IRequest<CompleteTodoCmdResult?>;

  public class CompleteTodoCmdResult {
    public bool Success { get; set; }
    public string Message { get; set; } = "";
  }


  public class CompleteTodoCommandHandler : IRequestHandler<CompleteTodoCommand, CompleteTodoCmdResult?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public CompleteTodoCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<CompleteTodoCmdResult?> Handle(CompleteTodoCommand request, CancellationToken cancellationToken) {
      var result = new CompleteTodoCmdResult();

      List<int> q1 = new List<int>();
      if (request.TodoId <= 0) {
        return result.CreateFailure("Invalid TodoId provided.");
      }
      q1.Add(request.TodoId);
      if (request.ProducedItemId != null && request.ProducedItemId != 0) {
        q1.Add(request.ProducedItemId.Value);
      }
      var q1r = await _mediator.Send(new GetItemsByIdsQuery(q1), cancellationToken);      

      int producedItemTypeId = 0;
      ItemDto? producedItem = null;
      if (request.ProducedItemId != null && request.ProducedItemId != 0) {
        producedItem = q1r.FirstOrDefault(i => i.Id == request.ProducedItemId.Value);
        if (producedItem == null) return result.CreateFailure("Produced item not found.");
        producedItemTypeId = producedItem.ItemTypeId;
      }

      // 1 load verify the todo item, ensure it's in progress, and get the parent desk and onSuccessDesk.      
      var todoItem = q1r.FirstOrDefault(i => i.Id == request.TodoId);
      if (todoItem == null) return result.CreateFailure("Todo item not found.");

      // verify status is in progress.
      var todoStatusProp = todoItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
      if (todoStatusProp == null || 
        (todoStatusProp.Value != ((int)WeItemType.TodoNotStarted).ToString() 
          && todoStatusProp.Value != ((int)WeItemType.TodoInProgress).ToString())) { 
        return result.CreateFailure("Todo item is not in progress.");
      }
      
      var parentId = todoItem.IncomingRelations.FirstOrDefault(r => r.ItemTypeId == (int)WeItemType.DeskModel)?.ItemId;
      if (parentId == null) return result.CreateFailure("Parent item not found for the todo item.");
            
      var parentDesk = await _context.GetItemDtoById(parentId.Value, cancellationToken);
      if (parentDesk == null) return result.CreateFailure("Parent desk not found for the todo item.");
      if (parentDesk.ItemTypeId != (int)WeItemType.DeskModel) return result.CreateFailure("Parent item is not a desk.");

      var currentDeskTodo = parentDesk.Properties.FirstOrDefault(p => p.Name == Cx.ItCurrentTodo && p.Value == todoItem.Id.ToString());
      if (currentDeskTodo == null) {
        return result.CreateFailure("The parent desk does not have a current todo property matching the todo item.");
      }

      var OnSuccessProp = parentDesk.Properties.FirstOrDefault(p => p.Name == Cx.ItOnSuccessSendTo);
      if (OnSuccessProp == null) return result.CreateFailure("OnSuccessSendTo property not found on the parent desk.");

      var onSuccessDeskId = int.TryParse(OnSuccessProp.Value, out var parsedId) ? parsedId : (int?)null;
      if (onSuccessDeskId == null) return result.CreateFailure("Invalid OnSuccessSendTo property value.");

      var onSuccessDesk = await _context.GetItemDtoById(onSuccessDeskId.Value, cancellationToken);
      if (onSuccessDesk == null) return result.CreateFailure("OnSuccessSendTo desk not found.");
      var isDeskActive = onSuccessDesk.Properties.FirstOrDefault(p => p.Name == Cx.ItEnabled)?.Value.AsBoolean();
      


      // create new todo on the onSuccessDesk with the same note and link it to the completed todo item.
      var name = "";
      if (producedItem?.Id != null ) {
        name = $"{producedItem.ItemTypeName} item Id:{producedItem.Id} {producedItem.Name} from previous todo id {todoItem.Id}.";
      } else if (todoItem.Name != null) {        
        var baseName = todoItem.Name.Split(" fromId:", StringSplitOptions.None)[0];
        name = $"{baseName} fromId:{todoItem.Id}";
      } else {
        var nextRank = await _mediator.Send(new GetNextItemRankQuery(onSuccessDesk.Id)) + 1;
        name = $"Todo {nextRank} fromId:{todoItem.Id}";
      }

      // create new todo item on the onSuccessDesk.
      var newTodoItem = await _mediator.Send(
        new CreateRelatedItemCommand(onSuccessDesk.Id, (int)WeRelationTypes.Contains,
          (int)WeItemType.TodoModel, name, "", "{}"));

      if (newTodoItem == null) {
        return result.CreateFailure("Failed to create new todo item on the OnSuccessSendTo desk.");
      }

      try {
        // find inprogress TodoAttempt relation and update it's ItContinueTodo property.
        string runInProgressType = WeItemType.RunInProgress.AsIntString();
        ItemDto? inProgressTodoAttempt = null;
        List<int> attemptIds = new List<int>();
        foreach (var rel in todoItem.Relations.Where(r => r.RelatedItemTypeId == (int)WeItemType.TodoAttemptModel)) {
          var attemptId = rel?.RelatedItemId ?? 0;
          if (attemptId > 0) {
            attemptIds.Add(attemptId);
          }
        }
        List<ItemDto> attemptItems = new List<ItemDto>();
        if (attemptIds.Count != 0) {
          attemptItems = await _mediator.Send(new GetItemsByIdsQuery(attemptIds), cancellationToken);
        }
        foreach (var attemptItem in attemptItems) {
          if (attemptItem != null) {
            var attemptStatusStr = attemptItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus)?.Value;
            if (attemptStatusStr != null && attemptStatusStr == runInProgressType) {
              inProgressTodoAttempt = attemptItem; // found.
              break;
            }
          }
        }

        // if in progress found update it.      
        if (inProgressTodoAttempt != null) {
          var itContinueTodoProp = inProgressTodoAttempt.Properties.FirstOrDefault(p => p.Name == Cx.ItContinueTodo);
          if (itContinueTodoProp != null) {
            itContinueTodoProp.Value = newTodoItem.Id.ToString();
            await itContinueTodoProp.SaveProp(inProgressTodoAttempt, _mediator);
          }
        }
      } catch {
        // still need to attempt to set other objects 
      }

      try {
        // update the todo item save the note, status at end.
        var todoCloseReasonProp = todoItem.Properties.FirstOrDefault(p => p.Name == Cx.ItCloseReason);
        if (todoCloseReasonProp != null) {
          todoCloseReasonProp.Value = request.TodoNote;
          await todoCloseReasonProp.SaveProp(todoItem, _mediator);
        }

        // update the original todo item status to completed.      
        if (todoStatusProp != null) {
          todoStatusProp.Value = ((int)WeItemType.TodoCompleteForward).ToString();
          await todoStatusProp.SaveProp(todoItem, _mediator);
        }
      } catch {}

      try { 
        // update parent desk
        var currentDeskTodoProp = parentDesk.Properties.FirstOrDefault(p => p.Name == Cx.ItCurrentTodo && p.Value == todoItem.Id.ToString());
        if (currentDeskTodoProp != null) {
          currentDeskTodoProp.Value = ""; // clear current todo on the parent desk.
          await currentDeskTodoProp.SaveProp(parentDesk, _mediator);
        }
      } catch { }


      try { 

        // new todo properties setup.
        bool newTodoPromptSet = false;
        var newTodoPromptProp = newTodoItem.Properties.FirstOrDefault(p => p.Name == Cx.ItUserPromptTemplate);
        if (newTodoPromptProp != null) {        
          newTodoPromptProp.Value =
            "TodoId: {{model.todo.id}} {{model.todo.name}}" + Environment.NewLine +
            (producedItem?.Id != null ? $"Working on {producedItem.ItemTypeName} item Id:{producedItem.Id} {producedItem.Name} from previous todo id {todoItem.Id}." : "")+
            Environment.NewLine+"Previous todo Notes given: " + request.TodoNote;          
          await newTodoPromptProp.SaveProp(newTodoItem, _mediator);
          newTodoPromptSet = true;
        }           

        bool newTodoRefItemSet = false;
        var newTodoRefItemIdProp = newTodoItem.Properties.FirstOrDefault(p => p.Name == Cx.ItReferenceItem);
        if (newTodoRefItemIdProp != null) {
          if (request.ProducedItemId != null && request.ProducedItemId != 0) {
            newTodoRefItemIdProp.ReferenceItemTypeId = producedItemTypeId;
            newTodoRefItemIdProp.Value = request.ProducedItemId.ToString();
          } else {
            var todoRefItemProp = todoItem.Properties.FirstOrDefault(p => p.Name == Cx.ItReferenceItem);
            if (todoRefItemProp != null) {
              newTodoRefItemIdProp.Value = todoRefItemProp.Value;
              newTodoRefItemIdProp.ReferenceItemTypeId = todoRefItemProp.ReferenceItemTypeId;
            } else {
              newTodoRefItemIdProp.ReferenceItemTypeId = (int)WeItemType.TodoModel;
              newTodoRefItemIdProp.Value = todoItem.Id.ToString();
            }          
          }
          await newTodoRefItemIdProp.SaveProp(newTodoItem, _mediator);
          newTodoRefItemSet = true;
        }

        var itFromTodoProp = newTodoItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFromTodo);
        if (itFromTodoProp != null) {        
          itFromTodoProp.Value = todoItem.Id.ToString();
          await itFromTodoProp.SaveProp(newTodoItem, _mediator);
        }

        var itTodoDepthProp = newTodoItem.Properties.FirstOrDefault(p => p.Name == Cx.ItTodoDepth);
        if (itTodoDepthProp != null) {
          var parentTodoDepth = todoItem.Properties.FirstOrDefault(p => p.Name == Cx.ItTodoDepth)?.Value;
          int newDepth = 1;
          if (parentTodoDepth != null && int.TryParse(parentTodoDepth, out var parsedDepth)) {
            newDepth = parsedDepth + 1;
          }
          itTodoDepthProp.Value = newDepth.ToString();
          await itTodoDepthProp.SaveProp(newTodoItem, _mediator);
        }

        var newTodoStatusProp = newTodoItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
        if (newTodoStatusProp != null) {
          newTodoStatusProp.Value = ((int)WeItemType.TodoNotStarted).ToString();
          await newTodoStatusProp.SaveProp(newTodoItem, _mediator);
        }

        if (isDeskActive.HasValue && isDeskActive.Value && newTodoPromptSet && newTodoRefItemSet) {
          var isReadyProp = newTodoItem.Properties.FirstOrDefault(p => p.Name == Cx.ItConfirmedReady);
          if (isReadyProp != null) {
            isReadyProp.Value = "1";
            await isReadyProp.SaveProp(newTodoItem, _mediator);
          }
        }

      } catch { }

      return result.CreateSuccess(newTodoItem);

    }
  }



  public static class CompleteTodoCmdResultExts {
    public static CompleteTodoCmdResult CreateSuccess(this CompleteTodoCmdResult result, ItemDto? newTodo) {
      result.Success = true;
      result.Message = $"Todo item completed successfully. New forward todo Id: {(newTodo != null ? newTodo.Id.ToString() : "N/A")} was also created.";
      return result;
    }

    public static CompleteTodoCmdResult CreateFailure(this CompleteTodoCmdResult result, string errorMessage) {
      result.Success = false;
      result.Message = errorMessage;
      return result;
    }
  }


}
