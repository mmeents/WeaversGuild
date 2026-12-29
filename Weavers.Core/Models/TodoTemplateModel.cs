using Weavers.Core.Extensions;

namespace Weavers.Core.Models {
  public class TodoTemplateModel {    
    public ItemSummaryDto? Todo { get; set; }
    public ItemSummaryDto? Target { get; set; }

  }


  public static class TodoExts { 
    public static async Task<TodoTemplateModel> TodoToTemplateModel(this FabricDbContext context, ItemDto TodoItem, ItemDto? refItem, CancellationToken cancellationToken) {      
      var todoItem = await context.GetSummaryDtoById(TodoItem.Id, false, true, cancellationToken);
      var refModel = refItem != null ? await context.GetSummaryDtoById(refItem.Id, true, true, cancellationToken) : null;      
      var result = new TodoTemplateModel {        
        Todo = todoItem,
        Target = refModel,
      };
      return result;
    }
    
  }


}


