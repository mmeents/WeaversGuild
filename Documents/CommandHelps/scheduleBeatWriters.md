# scheduleBeatWriters
storytime

## Description
Schedules beat writing for a story. It adds a todo on the handler desk for each scene in the story, asking for that scene's beats to be written. Scenes that already have beats, or that have already had a request made, are skipped. Details are returned in the results.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| storyId | number | Id of the story item. |
| handlerDeskId | number | Id of the handler desk. |
| fromTodoId | number | Id of the todo item the agent is working from, used for tracking and chaining. Use zero if there is no todo. |
