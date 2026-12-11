# addCallSheetRole
storytime

## Description
Adds a character role to a call sheet, along with directions for how that character should play it. The character is identified by name, and if they are not already part of the scene, they are added to it.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| callSheetId | number | Id of the call sheet item. |
| character | string | Name of the character. |
| directions | string | Directions for the character's role. |
| todoId | number | Id of the todo item the agent is working from, used for tracking and chaining. Use zero if there is no todo. |
