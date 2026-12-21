using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Weavers.Core.Models {
  // folder index level
  public class FolderEntryClass {

    [JsonPropertyName("id")]
    public int Id { get; init; } = 0;

    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("file")]
    public string File { get; init; } = "";

    [JsonPropertyName("folders")]
    public List<FolderEntryClass> Folders { get; init; } = new();

    [JsonPropertyName("realms")]
    public List<RealmIndexEntry> Realms { get; init; } = new();

  }
  public class RealmIndexEntry {

    [JsonPropertyName("id")]
    public int Id { get; init; } = 0;

    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("file")]
    public string File { get; init; } = "";


    [JsonPropertyName("coverImage")]
    public string CoverImage { get; init; } = "";

    [JsonPropertyName("blurb")]
    public string Blurb { get; init; } = "";

  }

  // realm level
  public class RealmEntryClass {

    [JsonPropertyName("id")]
    public int Id { get; init; } = 0;

    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("file")]
    public string File { get; init; } = "";

    [JsonPropertyName("blurb")]
    public string Blurb { get; init; } = "";

    [JsonPropertyName("content")]
    public string Content { get; init; } = "";

    [JsonPropertyName("images")]
    public List<MediaEntryClass> Images { get; init; } = new();

    [JsonPropertyName("links")]
    public List<LinkEntryClass> Links { get; init; } = new();

    [JsonPropertyName("entries")]
    public List<RealmItemEntryClass> Entries { get; init; } = new();

  }

  // either a album or story exists in a realm
  public class RealmItemEntryClass {

    // item id of the album or story
    [JsonPropertyName("id")]
    public int Id { get; init; } = 0;

    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    // album or story
    [JsonPropertyName("kind")]
    public string Kind { get; init; } = "";

    [JsonPropertyName("published")]
    public string Published { get; init; } = "";

    [JsonPropertyName("blurb")]
    public string Blurb { get; init; } = "";

    [JsonPropertyName("words")]
    public int Words { get; init; }

    // computed A for album or S for story followed by the Id with .json extension
    [JsonPropertyName("file")]
    public string File { get; init; } = "";

    [JsonPropertyName("cover")]
    public string CoverImgUrl { get; init; } = "";

  }

  public class StoryEntryClass {
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("slug")] public string Slug { get; init; } = "";
    [JsonPropertyName("name")] public string Name { get; init; } = "";
    [JsonPropertyName("kind")] public string Kind { get; init; } = "story";
    [JsonPropertyName("file")] public string File { get; init; } = "";
    [JsonPropertyName("published")] public string Published { get; init; } = "";
    [JsonPropertyName("blurb")] public string Blurb { get; init; } = "";
    [JsonPropertyName("words")] public int Words { get; init; }
    [JsonPropertyName("content")] public string Content { get; init; } = "";
    [JsonPropertyName("credits")] public string Credits { get; init; } = "";
    [JsonPropertyName("realmName")] public string RealmName { get; init; } = "";
    [JsonPropertyName("realmFile")] public string RealmFile { get; init; } = "";
    [JsonPropertyName("realmNote")] public string RealmNote { get; init; } = "";
    [JsonPropertyName("cover")] public string Cover { get; init; } = "";
    [JsonPropertyName("media")] public List<MediaEntryClass> Media { get; init; } = new();
    [JsonPropertyName("links")] public List<LinkEntryClass> Links { get; init; } = new();
  }

  // Album-Story level
  public class AlbumEntryClass {
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("slug")] public string Slug { get; init; } = "";
    [JsonPropertyName("name")] public string Name { get; init; } = "";
    [JsonPropertyName("kind")] public string Kind { get; init; } = "album";
    [JsonPropertyName("file")] public string File { get; init; } = "";
    [JsonPropertyName("published")] public string Published { get; init; } = "";
    [JsonPropertyName("blurb")] public string Blurb { get; init; } = "";
    [JsonPropertyName("content")] public string Content { get; init; } = "";   // liner notes (Description)
    [JsonPropertyName("credits")] public string Credits { get; init; } = "";
    [JsonPropertyName("realmName")] public string RealmName { get; init; } = "";
    [JsonPropertyName("realmFile")] public string RealmFile { get; init; } = "";
    [JsonPropertyName("cover")] public string Cover { get; init; } = "";
    [JsonPropertyName("media")] public List<MediaEntryClass> Media { get; init; } = new();
    [JsonPropertyName("links")] public List<LinkEntryClass> Links { get; init; } = new();
    [JsonPropertyName("tracks")] public List<AlbumTrackEntry> Tracks { get; init; } = new();
  }

  public class AlbumTrackEntry {
    [JsonPropertyName("id")]
    public int Id { get; init; } = 0;

    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("credits")]
    public string Credits { get; init; } = "";

    [JsonPropertyName("content")]
    public string Content { get; init; } = "";   // lyrics / notes (Description)

    [JsonPropertyName("media")]
    public List<MediaEntryClass> Media { get; init; } = new();

    [JsonPropertyName("links")]
    public List<LinkEntryClass> Links { get; init; } = new();

  }


  // media level
  public class MediaEntryClass {
    [JsonPropertyName("id")]
    public int Id { get; init; } = 0;

    [JsonPropertyName("kind")]
    public string Kind { get; init; } = "";

    [JsonPropertyName("src")]
    public string Src { get; init; } = "";
  }

  public class LinkEntryClass {
    [JsonPropertyName("id")]
    public int Id { get; init; } = 0;

    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("url")]
    public string Url { get; init; } = "";

    [JsonPropertyName("iconUrl")]
    public string IconUrl { get; init; } = "";

    [JsonPropertyName("embed")]
    public string Embed { get; init; } = "";
  }
}
