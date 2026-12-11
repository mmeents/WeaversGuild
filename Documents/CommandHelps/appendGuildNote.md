# appendGuildNote
rss

## Description
Appends a note to the GuildNote property of an RSS item. The new content is added through an append operation, so use it when you want to add to an item's guild notes.

Works with the following item types:
- `RssLinkedHtmlModel`
- `RssItemModel`
- `RssChannelModel`
- `RssFolderModel`

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| rssItemId | number | The Item Id of the RSS item to append the note to. |
| noteContent | string | The content of the note to append. |
