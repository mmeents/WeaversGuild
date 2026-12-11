# addPerformanceLine
storytime

## Description
Adds a new line of dialogue for a character to an actor's performance. Provide the actor performance to add to and the line the character speaks. A todo Id can be included to track and chain the work, or zero if there is no todo.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| actorPerformanceId | number | Id of the actor performance item |
| line | string | Line spoken by the character |
| todoId | number | Id of the todo item the agent is working from. For tracking and chaining, if no todo use zero. |
