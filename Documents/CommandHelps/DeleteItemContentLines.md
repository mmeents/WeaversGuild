# deleteItemContentLines
modify

## Description
Deletes a range of lines from an item's description content. You identify the item by its Id and give the starting and ending line numbers of the range to remove. An expected content hash can also be supplied; pass an empty string to disregard it.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| id | number | Item Id to update |
| startLine | number | The starting line number |
| endLine | number | The ending line number |
| expectedHash | string | The expected hash of the content, use empty string to disregard. |
