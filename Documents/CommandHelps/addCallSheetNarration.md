# addCallSheetNarration
storytime

## Description
Adds a new narration to an existing call sheet. You identify the target call sheet, give the narration a name, and supply the narration text. A todo ID can also be passed so the work can be tracked and chained.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| callSheetId | number | Id of the call sheet item. |
| name | string | Name of the new narration. |
| narration | string | The narration to add. |
| todoId | number | Id of the todo item the agent is working from, used for tracking and chaining. Use zero if there is no todo. |
