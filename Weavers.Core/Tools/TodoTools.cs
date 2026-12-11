using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MCPSharp;
using Weavers.Core.Constants;
using Weavers.Core.Service;
using System.ComponentModel;


namespace Weavers.Core.Tools {
  public class TodoTools {
    private static ITodoToolsHandler GetTools() => DiBridgeService.GetService<ITodoToolsHandler>();

    [McpTool(Cx.CmdSetTodoReady, Cx.CmdSetTodoReadyDesc)]
    public static Task<string> SetTodoReady(
      [Description("Id of the todo to set as ready")] int todoId)
      => GetTools().SetTodoReady(todoId);

    [McpTool(Cx.CmdCompleteTodo, Cx.CmdCompleteTodoDesc)]
    public static Task<string> CompleteTodo(
      [Description("Id of the todo to complete")] int todoId, 
      [Description("Note associated with the completion")] string todoNote, 
      [Description("Id of the produced item")] int producedItemId)
      => GetTools().CompletedTodo(todoId, todoNote, producedItemId);

    [McpTool(Cx.CmdRejectTodo, Cx.CmdRejectTodoDesc)]
    public static Task<string> RejectTodo(
      [Description("Id of the todo to reject")] int todoId, 
      [Description("Reason for rejecting the todo")] string reason)
      => GetTools().RejectTodo(todoId, reason);


    [McpTool(Cx.CmdReviewPass, Cx.CmdReviewPassDesc)]
    public static Task<string> ReviewPass(
      [Description("Id of the todo to review")] int todoId, 
      [Description("Notes associated with the review")] string reviewNotes)
      => GetTools().ReviewPass(todoId, reviewNotes);


    [McpTool(Cx.CmdReviewFail, Cx.CmdReviewFailDesc)]
    public static Task<string> ReviewFail(
      [Description("Id of the todo to review")] int todoId, 
      [Description("Notes associated with the review")] string reviewNotes, 
      [Description("Change request associated with the review failure")] string changeRequest)
      => GetTools().ReviewFail(todoId, reviewNotes, changeRequest);


  }
}
