# replaceContent
modify

## Description
Replaces a piece of text in an item's content with new text. The text to be replaced must identify a single location: only one match can be available, otherwise the call fails. If the text appears more than once, include more of the surrounding content in `oldText` to make it unique.

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| itemId | number | Item Id to replace content for |
| oldText | string | The old text to be replaced |
| newText | string | The new text to replace with |
| expectedHash | string | The expected hash of the content, use empty string to disregard. |
