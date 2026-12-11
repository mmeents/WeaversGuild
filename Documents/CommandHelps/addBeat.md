# addBeat
storytime

## Description
Adds a new beat to an existing scene. Provide the parent scene's ID, a name for the beat, and its details. A todo ID can also be passed to track which todo the work came from.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| sceneId | number | Id of the parent scene item. Required. |
| name | string | Name of the new beat. Required. |
| details | string | Details of the new beat. Required. |
| todoId | number | Id of the todo item the agent is working from, used for tracking and chaining. Use zero if there is no todo. |
