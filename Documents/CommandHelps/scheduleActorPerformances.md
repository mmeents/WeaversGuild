# scheduleActorPerformances
storytime

## Description
Schedules the acting work for a performance. It adds a todo on the handler desk for each role in the performance, directing that the role's acting performance be carried out. Roles that have already been requested, or that already have an ActorPerformance, are skipped, so no duplicate work is created for them. Details of the outcome are returned in the results.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| fromTodoId | number | Id of the todo item the agent is working from. Used for tracking and chaining; use zero if there is no todo. |
| handlerDeskId | number | Id of the handler desk. |
| performanceId | number | Id of the performance to schedule. |
