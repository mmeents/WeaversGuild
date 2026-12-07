using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using TheLoomApp.Services;
using Weavers.Core.Constants;
using Weavers.Core.Entities;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.AssetArchive;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Models;
using Weavers.Core.Service;

namespace TheLoomApp.Extensions {
  public static class WebView2Exts {

    public static void SetupHtmlViewForItem(this WebView2 webView, ItemDto item, IAppDataService appDataService, TimelineHost timelineHost) {
      if (item.ItemTypeId == (int)WeItemType.FileHtmlModel) {
        if (!string.IsNullOrEmpty(item.Description)) {
          webView.NavigateToHtmlString(item.Description);
        } else {
          webView.NavigateToMdString(item.ToMdString());
        }
      } else if (item.ItemTypeId == (int)WeItemType.RssItemModel || item.ItemTypeId == (int)WeItemType.RssLinkedHtmlModel) {
        if (!string.IsNullOrEmpty(item.Description)) {
          var contenttypeProp = item.Properties.FirstOrDefault(p => p.Name == Cx.ItMediaType);
          var contenttype = contenttypeProp?.Value ?? "text/html";
          if (contenttype.Contains("html")) {
            webView.NavigateToHtmlString(item.Description);
          } else {
            webView.NavigateToMdString(item.Description);
          }
        } else {
          webView.NavigateToMdString(item.ToMdString());
        }
      } else if (item.ItemTypeId == (int)WeItemType.FileMdModel || item.ItemTypeId == (int)WeItemType.OrgFileModel) {
        if (!string.IsNullOrEmpty(item.Description)) {
          webView.NavigateToMdString(item.Description);
        } else {
          webView.NavigateToMdString(item.ToMdString());
        }
      } else if (item.ItemTypeId == (int)WeItemType.GitFileModel) {
        var extension = System.IO.Path.GetExtension(item.Name).ToLower();
        if (extension == ".md" || extension == ".markdown") {
          webView.NavigateToMdString(item.Description);
        } else {
          webView.NavigateToGitFile(item);
        }
      } else if (item.ItemTypeId == (int)WeItemType.ComfyMediaFileModel) {
        webView.NavigateToMediaFile(item);
      } else if (item.ItemTypeId >= (int)WeItemType.RealmModel && item.ItemTypeId <= (int)WeItemType.StoryRollupModel) {
        if (string.IsNullOrEmpty(item.Description)) {
          webView.NavigateToMdString(item.ToMdString());
        } else {
          webView.NavigateToMdString(item.Description);
        }
      } else if (item.ItemTypeId == (int)WeItemType.AssetArchiveModel) {
        webView.NavigateToArchiveReport(item, timelineHost);
      } else if (item.ItemTypeId == (int)WeItemType.SurveyModel) {
        webView.NavigateToSurvey(item, appDataService);
      } else {
        webView.NavigateToMdString(item.ToMdString());
      }
    }

    public static void NavigateToHtmlString(this WebView2 webView, string htmlString) {
      webView.CoreWebView2.NavigateToString(htmlString);
    }

    public static void NavigateToMediaFile(this WebView2 webView, ItemDto item) {
      var path = item.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath)?.Value;
      if (string.IsNullOrEmpty(path) || !File.Exists(path)) {
        webView.NavigateToMdString(item.ToMdString() + $"\n\n> **File not found:** `{path}`");
        return;
      }

      const string host = "comfy-media.local";
      var core = webView.CoreWebView2;
      core.ClearVirtualHostNameToFolderMapping(host);
      core.SetVirtualHostNameToFolderMapping(host, Path.GetDirectoryName(path)!, CoreWebView2HostResourceAccessKind.Allow);
      var src = $"https://{host}/{Uri.EscapeDataString(Path.GetFileName(path))}";

      var player = Path.GetExtension(path).ToLowerInvariant() switch {
        ".png" or ".jpg" or ".jpeg" or ".webp" or ".gif" => $"<img src=\"{src}\" style=\"max-width:100%\">",
        ".mp4" or ".webm" => $"<video src=\"{src}\" controls style=\"max-width:100%\"></video>",
        ".mp3" or ".wav" or ".flac" or ".ogg" or ".opus" or ".m4a" => $"<audio src=\"{src}\" controls style=\"width:100%\"></audio>",
        var ext => $"<p>No inline preview for <code>{WebUtility.HtmlEncode(ext)}</code>.</p>"
      };

      var detailsJson = JsonSerializer.Serialize(item.ToMdString());
      webView.NavigateToHtmlSnippet($"{player}<hr><div id=\"md\"></div>" +
        $"<script>document.getElementById('md').innerHTML = marked.parse({detailsJson});</script>");
    }


    public static void NavigateToHtmlSnippet(this WebView2 webView, string htmlSnippet) {
      var htmlContent = $@"<!DOCTYPE html>
<html>
<head>
  <script src=""https://cdn.jsdelivr.net/npm/marked/marked.min.js""></script>
  <style>
    html, body {{
      background-color: #ffffff; color: #1e1e1e; font-family: Segoe UI, sans-serif;
      font-size: 14px; padding: 1rem 1.5rem; margin: 0;
    }}
    h1, h2, h3 {{ color: #2c2c2c; margin-top: 1.2em; }}
    h2 {{ border-bottom: 1px solid #ddd; padding-bottom: 4px; }}
    table {{ border-collapse: collapse; width: 100%; margin: 0.8em 0; }}
    td, th {{ border: 1px solid #ccc; padding: 6px 10px; text-align: left; }}
    th {{ background-color: #f0f0f0; font-weight: 600; }}
    tr:nth-child(even) {{ background-color: #f9f9f9; }}
    code {{ background: #f4f4f4; padding: 2px 5px; border-radius: 3px; font-size: 13px; }}
    pre {{ background: #f4f4f4; padding: 0.8rem; border-radius: 4px; overflow-x: auto; }}
    hr {{ border: none; border-top: 1px solid #e0e0e0; margin: 1.2em 0; }}
    li {{ margin: 0.3em 0; }}
    strong {{ color: #1a1a1a; }}
  </style>
</head>
<body id=""content"">
{htmlSnippet}
</body>
</html>";
      webView.CoreWebView2.NavigateToString(htmlContent);      
    }


    public static void NavigateToMdString(this WebView2 webView, string mdString) {

      var htmlContent2 = @"<!DOCTYPE html>
<html>
<head>
  <script src=""https://cdn.jsdelivr.net/npm/marked/marked.min.js""></script>
  <style>
    html, body {
      background-color: #ffffff; color: #1e1e1e; font-family: Segoe UI, sans-serif;
      font-size: 14px; padding: 1rem 1.5rem; margin: 0;
    }
    h1, h2, h3 { color: #2c2c2c; margin-top: 1.2em; }
    h2 { border-bottom: 1px solid #ddd; padding-bottom: 4px; }
    table { border-collapse: collapse; width: 100%; margin: 0.8em 0; }
    td, th { border: 1px solid #ccc; padding: 6px 10px; text-align: left; }
    th { background-color: #f0f0f0; font-weight: 600; }
    tr:nth-child(even) { background-color: #f9f9f9; }
    code { background: #f4f4f4; padding: 2px 5px; border-radius: 3px; font-size: 13px; }
    pre { background: #f4f4f4; padding: 0.8rem; border-radius: 4px; overflow-x: auto; }
    hr { border: none; border-top: 1px solid #e0e0e0; margin: 1.2em 0; }
    li { margin: 0.3em 0; }
    strong { color: #1a1a1a; }
  </style>
</head>
<body id=""content""></body>
<script>  
  function renderMarkdown(md) {
    document.getElementById('content').innerHTML = marked.parse(md);
  }" + Environment.NewLine +
  $"renderMarkdown({JsonSerializer.Serialize(mdString)})" + Environment.NewLine +
@"</script>
</html>";
      webView.NavigateToString(htmlContent2);
      //webView.CoreWebView2.NavigateToString(htmlContent2);
    }

    public static void NavigateToGitFile(this WebView2 webView2, ItemDto item) {
      var htmlContent2 = @"<!DOCTYPE html>
<html>
<head>
  
  <style>
    html, body {
      background-color: #ffffff; color: #1e1e1e; font-family: Segoe UI, sans-serif;
      font-size: 14px; padding: 1rem 1.5rem; margin: 0;
    }
    h1, h2, h3 { color: #2c2c2c; margin-top: 1.2em; }
    h2 { border-bottom: 1px solid #ddd; padding-bottom: 4px; }
    table { border-collapse: collapse; width: 100%; margin: 0.8em 0; }
    td, th { border: 1px solid #ccc; padding: 6px 10px; text-align: left; }
    th { background-color: #f0f0f0; font-weight: 600; }
    tr:nth-child(even) { background-color: #f9f9f9; }
    code { background: #f4f4f4; padding: 2px 5px; border-radius: 3px; font-size: 13px; }
    pre { background: #f4f4f4; padding: 0.8rem; border-radius: 4px; overflow-x: auto; }
    hr { border: none; border-top: 1px solid #e0e0e0; margin: 1.2em 0; }
    li { margin: 0.3em 0; }
    strong { color: #1a1a1a; }
  </style>
</head>
<body id=""content"">
  <link rel=""stylesheet"" href=""https://cdnjs.cloudflare.com/ajax/libs/highlight.js/11.11.1/styles/default.min.css"">
  <script src=""https://cdnjs.cloudflare.com/ajax/libs/highlight.js/11.11.1/highlight.min.js""></script>  
  <pre><code>" + item.Description + @"</code></pre>
  <script>hljs.highlightAll();</script>
</body>
</html>";
      webView2.NavigateToString(htmlContent2);



    }

    public static string ToMdString(this ItemDto item) {

      StringBuilder sb = new StringBuilder();
      sb.AppendLine($"# {item.Name}");

      sb.AppendLine("## Item Type");
      WeItemType itemTypeEnum = (WeItemType)item.ItemTypeId;
      sb.AppendLine($"ItemType ID: {item.ItemTypeId}, Description: {itemTypeEnum.Description()}");

      sb.AppendLine("## Items Properties");
      foreach(var prop in item.Properties) {
        if (prop.EditorTypeId.HasValue && prop.EditorTypeId.Value == (int)WeEditorType.Password) {
          sb.AppendLine($"- {prop.Name}: ******");
        //} else if (prop.EditorTypeId.HasValue && prop.EditorTypeId.Value == (int)WeEditorType.LookupTypeEditor) {
          
        //} else if (prop.EditorTypeId.HasValue && prop.EditorTypeId.Value == (int)WeEditorType.Password) {
        } else {
          sb.AppendLine($"- {prop.Name}: {prop.Value}");
        }
      }


      sb.AppendLine("## Inbound Parent Relations");
      foreach(var rel in item.IncomingRelations) {
        sb.AppendLine($"- {rel.ItemId} ({rel.ItemName})");
      }

      sb.AppendLine("## Outbound Child Relations");
      foreach(var rel in item.Relations) {
        sb.AppendLine($"- {rel.RelatedItemId} ({rel.RelatedItemName})");
      }



      return sb.ToString();
    }

    public async static void NavigateToArchiveReport(this WebView2 webView, ItemDto item, TimelineHost timelineHost) {
      var rootFolder = item.Properties.FirstOrDefault(p => p.Name == Cx.ItRootFolder)?.Value ?? "";
      await timelineHost.ShowArchiveAsync(item.Id, item.Name, rootFolder);
    }

    public static async Task NavigateToSurvey(this WebView2 webView, ItemDto item, IAppDataService appDataService) {
      try {
        var ss = await appDataService.GetSurveyResultStats(item.Id);
        var draft = ss.status == "Draft";
        var sb = new StringBuilder();

        sb.AppendLine($"# {ss.name.Md()} — {ss.version.Md()}");
        sb.AppendLine($"Survey {ss.surveyId} · **{ss.status}**{(ss.partial ? " · *partial results*" : "")}");
        if (!draft) {
          var s = ss.submissions;
          sb.AppendLine($"Submissions: {s.total} · completed {s.completed} (knocked out {s.knockedOut}) · in progress {s.inProgress} · abandoned {s.abandoned}");
        }
        sb.AppendLine();

        foreach (var q in ss.questions) {
          sb.AppendLine($"### {q.number.Md()} · {q.type}{(q.required ? " · required" : "")}");
          sb.AppendLine(q.text.Md());
          if (!draft) sb.AppendLine($"*reached {q.reached} · answered {q.answered} · skipped {q.skipped}*");
          sb.AppendLine();

          foreach (var o in q.options) {
            var nextBlurb = "";
            if (o.next > 0) { 
              var nextq = ss.questions.FirstOrDefault(q2 => q2.id == o.next);
              if (nextq != null) {
                nextBlurb = $"{nextq.number.Md()} · {nextq.type}{(nextq.required ? " · required" : "")}";
              }
            }
            var route = o.endsSurvey ?? false ? " → **ends survey**" : nextBlurb;
            var score = o.score != 0 ? $" ({o.score:+#;-#})" : "";
            var line = $"- **{o.code.Md()}**{score} {o.text.Md()}{route}";
            if (!draft) {
              var pct = q.reached > 0 ? $" {100.0 * o.count / q.reached:0}%" : "";
              var byModel = o.byModel.Count > 0 ? " — " + string.Join(", ", o.byModel.Select(b => $"{b.Key.Md()} {b.Value}")) : "";
              line += $" · **{o.count}**{pct}{byModel}";
            }
            sb.AppendLine(line);
          }

          if (!draft && q.texts.Count > 0) {
            sb.AppendLine();
            sb.AppendLine("**Responses**");
            foreach (var t in q.texts) sb.AppendLine($"- `{t.submissionId}` *{t.addedBy.Md()}*: {t.text.Md()}");
          }
          sb.AppendLine();
        }

        if (!draft && ss.scores.Count > 0) {
          sb.AppendLine("## Scores");
          sb.AppendLine("|Submission|Model|Total|Status|");
          sb.AppendLine("|---|---|---|---|");
          foreach (var s in ss.scores) sb.AppendLine($"|{s.submissionId}|{s.addedBy.Md()}|{s.total}|{s.status}|");
        }

        webView.NavigateToMdString(sb.ToString());
      } catch (Exception ex) {
        webView.NavigateToMdString($"# Survey view failed\n\n{ex.Message.Md()}");
      }
    }

  }
}
