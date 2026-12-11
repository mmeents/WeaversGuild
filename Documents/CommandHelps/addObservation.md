# addObservation
storytime

## Description
Adds a new observation item to a scene. The observation has a name and contents, and is attached under the parent performance specified by `performanceId`. It can also be linked to the todo the agent is working from, for tracking and chaining.

## Parameters

| Parameter Name | Type | Description |
|---|---|---|
| name | string | Name of the new observation. |
| contents | string | Contents of the new observation. |
| performanceId | number | Id of the parent performance item to add to. |
| todoId | number | Id of the todo item the agent is working from, used for tracking and chaining. Use zero if there is no todo. |
