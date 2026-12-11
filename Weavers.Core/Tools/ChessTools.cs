using System;
using System.Threading.Tasks;
using MCPSharp;
using Weavers.Core.Service;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using System.ComponentModel;

namespace Weavers.Core.Tools {
  public class ChessTools {
    private static IChessToolsHandler GetTools() => DiBridgeService.GetService<IChessToolsHandler>();

    [McpTool(Cx.CmdAddGameRoomModel, Cx.CmdAddGameRoomModelDesc)]
    public static Task<string> AddGameRoom(
      [Description("Folder item Id to add the game room to")] int parentId, 
      [Description("Name of the game room")] string name)
      => GetTools().AddGameRoom(parentId, name);

    [McpTool(Cx.CmdAddChessGameModel, Cx.CmdAddChessGameModelDesc)]
    public static Task<string> AddChessGame(
      [Description("Game room Id to add the chess game to")] int gameRoomId, 
      [Description("Name of the chess game")] string name, 
      [Description("Desk Id for the white player")] int whiteDeskId, 
      [Description("Desk Id for the black player")] int blackDeskId)
      => GetTools().AddChessGame(gameRoomId, name, whiteDeskId, blackDeskId);

    [McpTool(Cx.CmdChessGetGame, Cx.CmdChessGetGameDesc)]
    public static Task<string> GetChessGame(
      [Description("Id of the chess game to retrieve")] int chessGameId)
      => GetTools().GetChessGame(chessGameId);

    [McpTool(Cx.CmdChessStartGame, Cx.CmdChessStartGameDesc)]
    public static Task<string> ChessStartGame(
      [Description("Id of the chess game to start")] int chessGameId)
      => GetTools().ChessStartGame(chessGameId);

    [McpTool(Cx.CmdChessMakeMove, Cx.CmdChessMakeMoveDesc)]
    public static Task<string> ChessMakeMove(
      [Description("Id of the chess game to make a move in")] int chessGameId, 
      [Description("The move to make in standard chess notation")] string move, 
      [Description("Todo Id associated with the move")] int todoId)
      => GetTools().ChessMakeMove(chessGameId, move, todoId);

  }
}
