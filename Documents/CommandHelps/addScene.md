# addScene
storytime

## Description
Adds a new scene to an existing story. The scene is created under the parent story and can be given a name, an entry state (how things stand when the scene opens) and an exit state (how things stand when it ends). A todo ID can be passed to track and chain the work.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| storyId | number | Id of the parent story item. |
| name | string | Name of the new scene. |
| entryState | string | Entry state of the new scene. |
| exitState | string | Exit state of the new scene. |
| todoId | number | Id of the todo item the agent is working from, used for tracking and chaining. Use `0` if there is no todo. |
