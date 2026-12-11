# addCallSheet
storytime

## Description
Adds a new call sheet item under an existing beat. Use it to create a named call sheet for a beat, optionally linking it to the todo being worked for tracking and chaining.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| beatId | number | Id of the parent beat item. |
| name | string | Name of the new call sheet. |
| todoId | number | Id of the todo item the agent is working from, used for tracking and chaining. Use zero if there is no todo. |
