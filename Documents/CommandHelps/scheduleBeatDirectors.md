# scheduleBeatDirectors
storytime

## Description
Schedules direction work for a scene. It adds a todo on the handler desk for each beat in the scene, asking for that beat to be directed. Beats that have already been requested, or that already have a call sheet, are skipped. Details of the outcome are returned in the results.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| fromTodoId | number | Id of the todo item the agent is working from. Used for tracking and chaining; use zero if there is no todo. |
| handlerDeskId | number | Id of the handler desk. |
| sceneId | number | Id of the scene item. |
