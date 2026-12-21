using MediatR;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Models;


namespace Weavers.Core.Handlers.Builds {
  public class ExportResult {  
    public bool Success { get; set; } = true;
    public required string OutputFolder { get; init; }
    public string MediaFolderName => "media";
    public string MediaFolder => Path.Combine(OutputFolder, MediaFolderName);
    public HashSet<string> Written { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<string> Warnings { get; } = new();    
    public FolderEntryClass TheFolder { get; init; } = new();
    private static readonly HashSet<string> ReservedSlugs = new(StringComparer.OrdinalIgnoreCase) { "index", "loom", "realm", "story", "album", "media" };
    private readonly Dictionary<int, string> _slugById = new();
    private readonly HashSet<string> _slugs = new(ReservedSlugs, StringComparer.OrdinalIgnoreCase);

    // Stable within one export: an item related twice gets the same slug.
    public string SlugFor(int id, string kind) {
      if (_slugById.TryGetValue(id, out var existing)) return existing;
      var baseSlug = kind.ToUpper().Substring(0, 1) + id.ToString();
      if (string.IsNullOrWhiteSpace(baseSlug)) baseSlug = "item";
      var slug = _slugs.Add(baseSlug) ? baseSlug : $"{baseSlug}-{id}";
      _slugs.Add(slug);
      _slugById[id] = slug;
      return slug;
    }

    public ExportResult Fail(string message) {
      Success = false;
      Warnings.Add(message);
      return this;
    }
  }

  public record ExportRealmCommand(int folderItemId) : IRequest<ExportResult>;

  public class ExportRealmCommandHandler : IRequestHandler<ExportRealmCommand, ExportResult> {
    private readonly FabricDbContext _context;
    private readonly IMediator _mediator;
    public ExportRealmCommandHandler(FabricDbContext context, IMediator mediator) {
      _context = context;
      _mediator = mediator;
    }

    public async Task<ExportResult> Handle(ExportRealmCommand request, CancellationToken cancellationToken) {

      var folderItem = await _context.GetItemDtoById(request.folderItemId, cancellationToken);

      if (folderItem == null) return (new ExportResult() { OutputFolder = "0"})
          .Fail( $"Failed to lookup id {request.folderItemId}" );
      if (!folderItem.ItemTypeId.IsFolderType()) return (new ExportResult() { OutputFolder = "0" })
          .Fail($"Item {folderItem.Name} (id {folderItem.Id}) is not a folder type");
      
      string folderPath = folderItem.ResolveParentFolderPath("0");
      if (!folderPath.ValidatePath()) {
        return (new ExportResult() { OutputFolder = "0"})
          .Fail( $"Failed to resolve folder path for item {folderItem.Name} (id {folderItem.Id})" );
      }          

      var result = new ExportResult {
        OutputFolder = folderPath,      
        TheFolder = new FolderEntryClass {
          Id = folderItem.Id,
          Name = folderItem.Name,
          File = $"index.json"
        }
      };

      string mediaPath = result.MediaFolder;
      if (!mediaPath.ValidatePath()) {  // validate also creates if not there.
        return result.Fail($"Failed to resolve media folder path for item {folderItem.Name} (id {folderItem.Id})");
      }

      var relatedFolderItemIds = folderItem.Relations
        .Where(r => r.RelatedItemTypeId.HasValue && r.RelatedItemTypeId.Value.IsFolderType())
        .OrderBy(r => r.Rank)
        .Select(r => r.RelatedItemId!.Value)
        .ToList();

      if (relatedFolderItemIds.Count > 0) {
        foreach (var relatedFolderItemId in relatedFolderItemIds) {
          if (relatedFolderItemId <= 0) continue;
          var subResult = await _mediator.Send(new ExportRealmCommand(relatedFolderItemId), cancellationToken);
          result.Warnings.AddRange(subResult.Warnings);
          result.Written.UnionWith(subResult.Written);
          if (!subResult.Success) {
            result.Fail($"Failed to export related folder item id {relatedFolderItemId}");
            continue;
          }
          var rel = Path.GetRelativePath(result.OutputFolder, subResult.OutputFolder).Replace('\\', '/');
          result.TheFolder.Folders.AddRange(subResult.TheFolder.LiftInto(rel));
        }
      }

      List<int> relatedRealmIds = folderItem.Relations
        .Where(r => r.RelatedItemTypeId.HasValue && r.RelatedItemTypeId.Value == (int)WeItemType.RealmModel)
        .OrderBy(r => r.Rank)
        .Select(r => r.RelatedItemId!.Value)
        .ToList();

      bool realmsExported = false;
      if (relatedRealmIds.Count > 0) {
        var realms = await _mediator.Send(new GetItemsByIdsQuery(relatedRealmIds));
        foreach (var realmId in relatedRealmIds) { 
          var realm = realms.FirstOrDefault(r => r.Id == realmId);
          if (realm != null) {
            if (realm.Properties.FirstOrDefault(p => p.Name == Cx.ItExportOnWrite)?.Value.AsBoolean() == true) {
              realmsExported = true;

              var mediaItems = realm.Relations
              .Where(r => r.RelatedItemTypeId.HasValue && r.RelatedItemTypeId.Value == (int)WeItemType.ComfyMediaFileModel)
              .OrderBy(r => r.Rank)
              .Select(r => r.RelatedItemId!.Value)
              .ToList();

              var mediaEntries = await mediaItems.ToMediaList(result, _mediator, cancellationToken);
              var coverImg = mediaEntries.FirstOrDefault(m => m.Kind == "image");

              result.TheFolder.Realms.Add(new RealmIndexEntry {
                Id = realm.Id,
                Name = realm.Name,                
                File = $"R{realm.Id}.json",
                CoverImage = coverImg?.Src ?? "",
                Blurb = StringExt.Blurb(realm.Description)
              });

              var linkEntryIds = realm.Relations
                .Where(r => r.RelatedItemTypeId.HasValue && r.RelatedItemTypeId.Value == (int)WeItemType.LinkedOnModel)
                .OrderBy(r => r.Rank)
                .Select(r => r.RelatedItemId!.Value).ToList();
              var links = await linkEntryIds.ToLinksList(result, _mediator, cancellationToken);

              var entryIds = realm.Relations
                .Where(r => r.RelatedItemTypeId.HasValue && (
                  r.RelatedItemTypeId.Value == (int)WeItemType.MusicAlbumModel 
                  || r.RelatedItemTypeId.Value == (int)WeItemType.StoryRollupModel))
                .OrderBy(r => r.Rank)
                .Select(r => r.RelatedItemId!.Value).ToList();
              var entries = await entryIds.ToEntriesList(realm, $"R{realm.Id}.json", result, _mediator, cancellationToken);

              RealmEntryClass realmEntry = new RealmEntryClass {
                Id = realm.Id,
                Name = realm.Name,
                File = $"R{realm.Id}.json",
                Blurb = StringExt.Blurb(realm.Description),
                Content = realm.Description ?? "",
                Images = mediaEntries,
                Links = links,
                Entries = entries
              };
              result.Written.Add(realmEntry.WriteRealmEntry(result.OutputFolder));

            }            
          }
        }
        if (realmsExported) {
          result.Written.Add(result.TheFolder.WriteLoomCss(result.OutputFolder));
          result.Written.Add(result.TheFolder.WriteLoomJs(result.OutputFolder));
          result.Written.Add(result.TheFolder.WriteFolderEntry(result.OutputFolder));
          result.Written.Add(result.TheFolder.WriteIndexHtml(result.OutputFolder));
          result.Written.Add(result.TheFolder.WriteRealmHtml(result.OutputFolder));
          result.Written.Add(result.TheFolder.WriteStoryHtml(result.OutputFolder));
          result.Written.Add(result.TheFolder.WriteAlbumHtml(result.OutputFolder));

        }
      }
      return result;
    }
  }


}
