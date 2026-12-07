using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Entities;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Items {
  public record DuplicateItemCommand(int ItemId) : IMcpRequest, IRequest<ItemDto?>;
  public class DuplicateItemCommandHandler : IRequestHandler<DuplicateItemCommand, ItemDto?> {
    private readonly FabricDbContext _context;
    private readonly IMediator _mediator;
    public DuplicateItemCommandHandler(FabricDbContext context, IMediator mediator) {
      _context = context;
      _mediator = mediator;
    }
    public async Task<ItemDto?> Handle(DuplicateItemCommand request, CancellationToken cancellationToken) {

      var item = await _context.GetItemDtoById(request.ItemId, cancellationToken);
      if (item == null) { 
        throw new Exception($"Item with ID {request.ItemId} not found.");
      }

      if (item.ItemTypeId.CanDuplicate() == false) {
        throw new Exception($"Item with ID {request.ItemId} cannot be duplicated.");
      }

      var parentItemId = item.GetParentId();
      var parent = await _context.GetItemDtoById(parentItemId, cancellationToken);
      if (parent == null) { 
        throw new Exception($"Parent item with ID {parentItemId} not found.");
      }

      if (item.ItemTypeId == (int)WeItemType.QuestionModel || item.ItemTypeId == (int)WeItemType.OptionModel) {
        var owningSurvey = item.ItemTypeId == (int)WeItemType.QuestionModel
          ? parent
          : await _context.GetItemDtoById(parent.GetParentId(), cancellationToken);   // option -> question -> survey
        if (owningSurvey == null || owningSurvey.ItemTypeId != (int)WeItemType.SurveyModel) {
          throw new Exception($"Could not find the survey that owns item {item.Id}.");
        }
        if (owningSurvey.PropInt(Cx.ItStatus) != (int)WeItemType.SurveyDraftState) {
          throw new Exception($"Survey {owningSurvey.Id} is not in Draft; duplicate the survey to make a new version instead.");
        }
      }

      var ir = item.IncomingRelations.FirstOrDefault(r => r.RelationTypeId == (int)WeRelationTypes.Contains && r.ItemId == parentItemId);
      
      var newItem = await _mediator.Send(
        new CreateRelatedItemCommand(parentItemId,
          ir?.RelationTypeId ?? (int)WeRelationTypes.Contains, 
          item.ItemTypeId,       
          item.Name, 
          item.Description, 
          item.Data));

      if (newItem == null) { throw new Exception($"Failed to duplicate item {item.Id}."); }

      foreach (var prop in item.Properties) {
        var itemProp = newItem.Properties.FirstOrDefault(p => p.Name == prop.Name);
        await _mediator.Send(new AddUpdateItemPropertyCommand(
            itemProp?.Id ?? 0, newItem.Id, prop.Name, prop.Value, prop.ValueDataTypeId, prop.EditorTypeId, prop.ReferenceItemTypeId, prop.Rank));

      }
      

      if (item.ItemTypeId == (int)WeItemType.ComfyOpTodoModel) { 
        var itemPropIds = item.Relations.Where(r => r.RelatedItemTypeId == (int)WeItemType.ComfyOpParamModel).Select(r => r.RelatedItemId).ToList();               
        List<int> ids = itemPropIds.Where(i => i.HasValue).Select(i => i!.Value).ToList();
        var items = await _mediator.Send(new GetItemsByIdsQuery(ids), cancellationToken);
        foreach (var itemPropId in itemPropIds) {
          int id = itemPropId ?? 0;
          if (id != 0) {
            var itemProp = items.FirstOrDefault(i => i.Id == id);

            if (itemProp != null) {
              var newItemProp = await _mediator.Send(
                new CreateRelatedItemCommand(newItem!.Id,
                  (int)WeRelationTypes.Contains,
                  itemProp.ItemTypeId,
                  itemProp.Name,
                  itemProp.Description,
                  itemProp.Data));
              if (newItemProp != null) {
                foreach (var prop in itemProp.Properties) {
                  var itemProp2 = newItemProp.Properties.FirstOrDefault(p => p.Name == prop.Name);
                  await _mediator.Send(new AddUpdateItemPropertyCommand(
                      itemProp2?.Id ?? 0, newItemProp.Id, prop.Name, prop.Value, prop.ValueDataTypeId, prop.EditorTypeId, prop.ReferenceItemTypeId, prop.Rank));
                }
              }
            }

          }
        }
      }

      if (item.ItemTypeId == (int)WeItemType.SurveyModel) {
        // the copy is a new version: always starts in Draft, version marked as a copy
        await _mediator.SetProperty(newItem, Cx.ItStatus, ((int)WeItemType.SurveyDraftState).ToString());
        var oldVersion = item.Prop(Cx.ItVersion);
        await _mediator.SetProperty(newItem, Cx.ItVersion, string.IsNullOrWhiteSpace(oldVersion) ? "copy" : $"{oldVersion}-copy");

        var questionIds = item.RelIds(WeItemType.QuestionModel);                       // rank order
        var questions = await _mediator.Send(new GetItemsByIdsQuery(questionIds), cancellationToken);
        var questionById = questions.ToDictionary(q => q.Id);

        var optionIds = questions.SelectMany(q => q.RelIds(WeItemType.OptionModel)).ToList();
        var options = await _mediator.Send(new GetItemsByIdsQuery(optionIds), cancellationToken);
        var optionById = options.ToDictionary(o => o.Id);

        var questionMap = new Dictionary<int, int>();                                  // old qid -> new qid
        var pendingJumps = new List<(ItemDto newOption, int oldNext)>();

        // pass 1: copy questions and options in rank order (CreateRelatedItem appends rank +1)
        foreach (var qid in questionIds) {
          if (!questionById.TryGetValue(qid, out var q)) { continue; }
          var newQuestion = await CopyChildAsync(newItem.Id, q, cancellationToken);
          questionMap[q.Id] = newQuestion.Id;

          foreach (var oid in q.RelIds(WeItemType.OptionModel)) {
            if (!optionById.TryGetValue(oid, out var o)) { continue; }
            var newOption = await CopyChildAsync(newQuestion.Id, o, cancellationToken);
            var oldNext = o.PropInt(Cx.ItNextQuestion);
            if (oldNext > 0) { pendingJumps.Add((newOption, oldNext)); }
          }
        }

        // pass 2: point jumps at the copied questions; anything outside the survey is cleared
        foreach (var (newOption, oldNext) in pendingJumps) {
          var newNext = questionMap.TryGetValue(oldNext, out var mapped) ? mapped.ToString() : "";
          await _mediator.SetProperty(newOption, Cx.ItNextQuestion, newNext);
        }
      } // end if survey

      if (item.ItemTypeId == (int)WeItemType.QuestionModel) {
        var optionIdsForQuestion = item.RelIds(WeItemType.OptionModel);               // rank order
        if (optionIdsForQuestion.Count > 0) {
          var options = await _mediator.Send(new GetItemsByIdsQuery(optionIdsForQuestion), cancellationToken);
          var optionById = options.ToDictionary(o => o.Id);
          foreach (var oid in optionIdsForQuestion) {
            if (!optionById.TryGetValue(oid, out var o)) { continue; }
            await CopyChildAsync(newItem.Id, o, cancellationToken);
          }
        }
      } // end if question

      return await _context.GetItemDtoById(newItem!.Id, cancellationToken);

    }

    private async Task<ItemDto> CopyChildAsync(int newParentId, ItemDto src, CancellationToken cancellationToken) {
      var copy = await _mediator.Send(
        new CreateRelatedItemCommand(newParentId, (int)WeRelationTypes.Contains,
          src.ItemTypeId, src.Name, src.Description, src.Data), cancellationToken);
      if (copy == null) { throw new Exception($"Failed to copy item {src.Id} under {newParentId}."); }

      foreach (var prop in src.Properties) {
        var target = copy.Properties.FirstOrDefault(p => p.Name == prop.Name);
        var saved = await _mediator.Send(new AddUpdateItemPropertyCommand(
          target?.Id ?? 0, copy.Id, prop.Name, prop.Value,
          prop.ValueDataTypeId, prop.EditorTypeId, prop.ReferenceItemTypeId, prop.Rank), cancellationToken);
        if (saved != null) { copy.AddOrUpdateProperty(saved); }
      }
      return copy;
    }

  }
}
