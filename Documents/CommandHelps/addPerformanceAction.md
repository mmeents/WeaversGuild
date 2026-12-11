# addPerformanceAction
storytime

## Description
Adds a new character action item to an actor's performance. Use it to record something a character does, described in text. The action can be linked to the todo item the agent is working from, for tracking and chaining.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| actorPerformanceId | number | Id of the actor performance item. |
| action | string | Describes the action performed by the character. |
| todoId | number | Id of the todo item the agent is working from, used for tracking and chaining. Use zero if there is no todo. |
