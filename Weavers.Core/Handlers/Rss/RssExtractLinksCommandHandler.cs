using AngleSharp;
using MediatR;
using System.Text.RegularExpressions;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Rss {
  public record RssExtractLinksCommand(int itemId) : IMcpRequest, IRequest<ItemDto?>;
  public class RssExtractLinksCommandHandler : IRequestHandler<RssExtractLinksCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public RssExtractLinksCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(RssExtractLinksCommand request, CancellationToken cancellationToken) {

      var item = await _context.GetItemDtoById(request.itemId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.itemId} not found.");
      if (item.ItemTypeId != (int)WeItemType.RssLinkedHtmlModel && item.ItemTypeId != (int)WeItemType.RssItemModel) {
        throw new InvalidOperationException($"Item with ID {request.itemId} is not a valid RSS linked HTML or RSS item.");
      }

      var sanitizedHtml = item.Description ?? "";
      var baseUrl = item.Properties.FirstOrDefault(p => p.Name == Cx.ItHasUrl)?.Value ?? "";
      var results = new List<string>();
      var mediaTypeProp = item.Properties.FirstOrDefault(p => p.Name == Cx.ItMediaType);
      var mediaType = mediaTypeProp?.Value ?? "text/markdown";

      var maxLinks = item.Properties.FirstOrDefault(p => p.Name == Cx.ItMaxLinks)?.Value.AsInt() ?? 20;
      var context = BrowsingContext.New(Configuration.Default);
      var doc = await context.OpenAsync(req => req.Content(sanitizedHtml));

      var extractedLinksProp = item.Properties.FirstOrDefault(p => p.Name == Cx.ItExtractLink);
      if (extractedLinksProp != null && extractedLinksProp.Value.AsBoolean()) {
        extractedLinksProp.Value = "0";
        await extractedLinksProp.SaveProp(item, _mediator);
      }

      var baseUri = new Uri(baseUrl);
      var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

      if (!mediaType.Contains("html")) {
        string pattern = @"https?://[^\s""<>]+|www\.[^\s""<>]+";
        MatchCollection matches = Regex.Matches(sanitizedHtml, pattern, RegexOptions.IgnoreCase);
        foreach (Match match in matches) {
          var clean = match.Value.TrimEnd('.').TrimEnd(':').TrimEnd(',').TrimEnd('`').TrimEnd(')');
          if (seen.Add(clean)) results.Add(clean);
        }
      } else {
        foreach (var href in doc.QuerySelectorAll("a[href]").Select(a => a.GetAttribute("href"))) {
          if (string.IsNullOrWhiteSpace(href)) continue;
          if (!Uri.TryCreate(baseUri, href, out var abs)) continue;
          if (abs.Scheme is not ("http" or "https")) continue;        // mailto:, tel:, #frag
          var clean = abs.GetLeftPart(UriPartial.Query);              // drop fragment
          if (clean.Equals(baseUrl, StringComparison.OrdinalIgnoreCase)) continue; // self-link
          if (seen.Add(clean)) results.Add(clean);
        }
      }

      var linksAdded = 0;
      foreach (string link in results) {

        var existingId = await _mediator.Send(new GetRssLinkedHtmlByUrlQuery(link));

        if (existingId.ItemId == null) {
          linksAdded++;
          if (linksAdded > maxLinks) break;
          var newLinkItem = await _mediator.Send(
            new CreateRelatedItemCommand(item.Id, (int)WeRelationTypes.Contains,
             (int)WeItemType.RssLinkedHtmlModel, link.UrlSafe(), "", "{}"));
          if (newLinkItem != null) {
            var linkName = $"Link_{newLinkItem.Id}";

            var itsLinkFilePathProp = newLinkItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
            if (itsLinkFilePathProp != null && string.IsNullOrEmpty(itsLinkFilePathProp.Value)) {
              string parentFolderPath = item.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
              var fileExt = ".json";
              var filesName = linkName + fileExt;
              var fullPath = Path.Combine(parentFolderPath, filesName);
              itsLinkFilePathProp.Value = fullPath;
              await itsLinkFilePathProp.SaveProp(newLinkItem, _mediator);
            }
            var itsLinkItemProp = newLinkItem.Properties.FirstOrDefault(p => p.Name == Cx.ItHasUrl);
            if (itsLinkItemProp != null && string.IsNullOrEmpty(itsLinkItemProp.Value)) {
              itsLinkItemProp.Value = link;
              await itsLinkItemProp.SaveProp(newLinkItem, _mediator);
            }
          }
        }
      }
            
      return await _mediator.Send(new GetItemByIdQuery(item.Id));

    }
  }
}
