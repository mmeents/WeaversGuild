# addStoryRollup
storytime

## Description
Adds a new story rollup item for a story, with a realm that sets the target for the rollup's production prose. The new item is added under the story's parent, so it sits alongside the target story as a sibling rather than as its child.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| storyId | number | Item Id of the story to add the rollup for. The new rollup is created as a sibling of this story. |
| realm | string | Realm property of the new story rollup: the target realm for the production prose with respect to the story. |
| todoId | number | Id of the todo item the agent is working from, used for tracking and chaining. Use zero if there is no todo. |
