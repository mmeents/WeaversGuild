# rejectDraw
pattern

## Description
Rejects a draw for a pattern when the drawn result should not be used. The draw's status is set to DrawRejected (id: 315), then a replacement draw is issued and returned.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| drawId | number | The ID of the draw |
| todoId | number | The ID of the todo |
