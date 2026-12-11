# chessMakeMove
game

## Description
Makes a move in an existing chess game. After the move is made, a todo is issued on the opponent's desk to signal their turn, and the current todo is marked as done.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| chessGameId | number | The Id of the chess game in which to make the move. |
| move | string | The chess move to make. |
| todoId | number | The Id of the todo for the current turn, which is marked as done by this command. |
