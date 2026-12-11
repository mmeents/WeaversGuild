# addStory
storytime

## Description
Adds a new story item to a realm. You can give the story a name and details, set a default point of view for the story and its scenes, and set a target number of scenes. A todo ID can be passed to track which todo the work came from.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| name | string | Name of the story. |
| details | string | Details of the story. |
| realmId | number | ID of the parent realm item. |
| povTypeId | number | Default point of view type ID for the story and scenes: PovUndefined = 291, PovFirstPerson = 292, PovThirdPersonLimited = 294, PovThirdPersonOmniscient = 295. |
| targetSceneCount | number | Target number of scenes for the story. |
| todoId | number | ID of the todo item the agent is working from, used for tracking and chaining. Use 0 if there is no todo. |
