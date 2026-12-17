using System.ComponentModel;
using Weavers.Core.Service;
using MCPSharp;
using Weavers.Core.Constants;

namespace Weavers.Core.Tools {
  public class SummaryTools {
    private static ISummaryToolsHandler GetTools() => DiBridgeService.GetService<ISummaryToolsHandler>();

    [McpTool(Cx.CmdHelp, Cx.CmdHelpDesc)]
    public static async Task<string> Help() 
      => await GetTools().Help();

    [McpTool(Cx.CmdListProjects, Cx.CmdListProjectsDesc)]
    public static async Task<string> ListProjects() 
      => await GetTools().ListProjects();

    [McpTool(Cx.CmdSearch, Cx.CmdSearchDesc)]
    public static async Task<string> Search(
      [Description("The search query")] string query,
      [Description("The type of items to search for, 0 means all types")] int byType = 0,
      [Description("Maximum number of results to return")] int maxResults = 10
    ) => await GetTools().Search(query, byType, maxResults);

    [McpTool(Cx.CmdGetSummaryById, Cx.CmdGetSummaryByIdDesc)]
    public static async Task<string> GetSummaryById(
      [Description("Item Id to get")] int id,
      [Description("Include all child nodes")] bool nodesUp = false,
      [Description("Include item properties")] bool includeProps = true
    ) => await GetTools().GetSummaryDtoById(id, nodesUp, includeProps);

    [McpTool(Cx.CmdMoreNodes, Cx.CmdMoreNodesDesc)]
    public static async Task<string> MoreNodes(
      [Description("Item Id to get more nodes for")] int itemId,
      [Description("The starting node index")] int start
    ) => await GetTools().MoreNodes(itemId, start);

    [McpTool(Cx.CmdGetContentLines, Cx.CmdGetContentLinesDesc)]
    public static async Task<string> GetContentLines(
      [Description("Item Id to get content lines for")] int itemId,
      [Description("The starting line number")] int startLine,
      [Description("The number of lines to retrieve")] int count
    ) => await GetTools().GetContentLines(itemId, startLine, count);

    [McpTool(Cx.CmdReplaceContent, Cx.CmdReplaceContentDesc)]
    public static async Task<string> ReplaceContent(
      [Description("Item Id to replace content for")] int itemId,
      [Description("The old text to be replaced")] string oldText,
      [Description("The new text to replace with")] string newText,
      [Description("The expected hash of the content, use empty string to disregard.")] string expectedHash
    ) => await GetTools().ReplaceContent(itemId, oldText, newText, expectedHash);

    [McpTool(Cx.CmdGetTypeDetails, Cx.CmdGetTypeDetailsDesc)]
    public static async Task<string> GetTypeDetails(
      [Description("Item Type Id to lookup")] int itemTypeId = 0
    ) => await GetTools().GetTypeDetails(itemTypeId);

    [McpTool(Cx.CmdUpdateItemName, Cx.CmdUpdateItemNameDesc)]
    public static async Task<string> UpdateItemName(
      [Description("Item Id to update")] int id,
      [Description("New name for the item")] string newName
    ) => await GetTools().UpdateItemName(id, newName);

    [McpTool(Cx.CmdUpdateItemContent, Cx.CmdUpdateItemContentDesc)]
    public static async Task<string> UpdateItemContent(
      [Description("Item Id to update")] int id,
      [Description("Updated content for the item")] string content
    ) => await GetTools().UpdateItemContent(id, content);

    [McpTool(Cx.CmdDeleteItemContentLines, Cx.CmdDeleteItemContentLinesDesc)]
    public static async Task<string> DeleteItemContentLines(
      [Description("Item Id to update")] int id,
      [Description("The starting line number")] int startLine,
      [Description("The ending line number")] int endLine,
      [Description("The expected hash of the content, use empty string to disregard.")] string expectedHash
    ) => await GetTools().DeleteItemContentLines(id, startLine, endLine, expectedHash);

    [McpTool(Cx.CmdAppendItemContent, Cx.CmdAppendItemContentDesc)]
    public static async Task<string> AppendItemContent(
      [Description("Item Id to update")] int id,
      [Description("Content to append to the item")] string content
    ) => await GetTools().AppendItemContent(id, content);

    [McpTool(Cx.CmdUpdateItemProperty, Cx.CmdUpdateItemPropertyDesc)]
    public static async Task<string> UpdateItemProperty(
      [Description("Item Property Id to update")] int itemPropertyId,
      [Description("New value for the property")] string propertyValue
    ) => await GetTools().UpdateItemProperty(itemPropertyId, propertyValue);

    [McpTool(Cx.CmdDuplicateItem, Cx.CmdDuplicateItemDesc)]
    public static async Task<string> DuplicateItem(
      [Description("Item Id to duplicate")] int id
    ) => await GetTools().DuplicateItem(id);



  }
}
