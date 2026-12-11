# updateGuildNote
rss

## Description
Updates the note stored in the GuildNote property of an RSS item, using the content you supply. To add to a note rather than update it, see `appendGuildNote`.

Works with the following item types:
- `RssLinkedHtmlModel`
- `RssItemModel`
- `RssChannelModel`
- `RssFolderModel`

## Parameters
| Parameter Name | Type | Description |
|---|---|---|
| noteContent | string | The new content of the note. |
| rssItemId | number | The Item Id of the rss item to update the note in. |
