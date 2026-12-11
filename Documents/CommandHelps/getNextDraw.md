# getNextDraw
pattern

## Description
Gets the next draw for a given pattern and marks it as issued by setting its status to `DrawIssued` (id: 311). Because this changes the draw's status, it is not a read-only lookup. A todo ID can be supplied to attribute the request to the work being performed.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| patternId | number | The ID of the pattern. |
| todoId | number | The todoId you are working off for attribution. Use 0 for none. |
