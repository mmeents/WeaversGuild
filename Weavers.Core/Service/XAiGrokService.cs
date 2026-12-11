using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Weavers.Core.Constants;
using Weavers.Core.Extensions;
using Weavers.Core.Interfaces;
using Weavers.Core.Models;

namespace Weavers.Core.Service {

  public interface IXAiGrokService {
    Task<List<LmModel>> GetLlmModelsAsync(CancellationToken ct = default);
    Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken ct = default);
  } 
  public class XAiGrokService : IXAiGrokService {
    private readonly ILogger<XAiGrokService> _logger;

    public XAiGrokService(ILogger<XAiGrokService> logger) {
      _logger = logger;
    }
    // grok is based on XAi Grok Cli; grok needs to be installed and in the path; 
    public async Task<List<LmModel>> GetLlmModelsAsync(CancellationToken ct = default) {

      var psi = new ProcessStartInfo {
        FileName = "grok",                          // resolved via system PATH
        WorkingDirectory = WeaverExt.ClaudeExecutablePath, // empty working folder w/ .mcp.json
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        CreateNoWindow = true,                         // harness runs headless lets see the window for testing
        StandardOutputEncoding = System.Text.Encoding.UTF8,
        StandardErrorEncoding = System.Text.Encoding.UTF8,
      };

      psi.ArgumentList.Add("models");

      using var process = new Process { StartInfo = psi };

      try {
        process.Start();

        // Read both pipes concurrently to avoid buffer-fill deadlock.
        var stdoutTask = process.StandardOutput.ReadToEndAsync(ct);
        var stderrTask = process.StandardError.ReadToEndAsync(ct);
        await process.WaitForExitAsync(ct);
        var stdout = await stdoutTask;
        var stderr = await stderrTask;

        if (process.ExitCode != 0)
          throw new Exception($"grok models exited with code {process.ExitCode}: {stderr}");

        // ---- map stdout into your WeaversGuild ChatResponse (ADJUST to real shape) ----
        List<LmModel> _models = new();
        var outString = stdout.Trim();
        var lines = outString.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        foreach(var line in lines) {
          var aline = line.Trim();
          if (aline.StartsWith('-') || aline.StartsWith('*')) { 
            var modelName = aline.Substring(1).Trim();
            if (!string.IsNullOrWhiteSpace(modelName)) {
              // first line is * model (default); we took out the * need to remove the "(default)" from the end of the model name if present
              if (modelName.EndsWith("(default)")) {
                modelName = modelName.Substring(0, modelName.Length - "(default)".Length).Trim();
              }
              _models.Add(new LmModel { Key = modelName, DisplayName = modelName });
            }              
          }
        }       

        return _models;
      } catch (OperationCanceledException) {
        KillTree(process);
        throw;
      } catch (Exception ex) {
        KillTree(process);
        _logger.LogError(ex, "Error in XAiGrokService.GetLlmModelsAsync: {Message}", ex.Message);
        throw;
      }      
    }
    
    public async Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken ct = default) {
      
      string model = request.Model; 
      string systemPrompt = request?.SystemPrompt ?? "";
      string userPrompt = request?.Input as string ?? "";
      if (string.IsNullOrWhiteSpace(model))
        throw new InvalidOperationException("Model cannot be null or empty.");

      if (string.IsNullOrWhiteSpace(userPrompt))
        throw new InvalidOperationException("UserPrompt cannot be null or empty.");

      // Prompt via file: sidesteps the Windows command-line length cap.
      string promptFile = Path.Combine(Path.GetTempPath(), $"grok-{Guid.NewGuid():N}.md");
      var promptContent = new StringBuilder();
      if (!string.IsNullOrWhiteSpace(systemPrompt)) {
        promptContent.AppendLine("## Desk Prompt");
        promptContent.AppendLine(systemPrompt);
        promptContent.AppendLine("## Todo Prompt");
      }      
      promptContent.AppendLine(userPrompt);
      await File.WriteAllTextAsync(promptFile, promptContent.ToString(), ct);

      var psi = new ProcessStartInfo {
        FileName = "grok",                                // Grok CLI must be installed and in the system PATH  
        WorkingDirectory = WeaverExt.GrokWorkingPath,     // its own folder; verify MCP discovery with `grok inspect`
        RedirectStandardInput = true,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        CreateNoWindow = false,                            // harness runs headless lets see the window anyway for testing
        StandardOutputEncoding = System.Text.Encoding.UTF8,
        StandardErrorEncoding = System.Text.Encoding.UTF8,
      };

      var a = psi.ArgumentList;
      a.Add("--prompt-file"); a.Add(promptFile);      
      a.Add("--model"); a.Add(model);
      a.Add("--output-format"); a.Add("plain");          // "json" once you've seen its shape
      a.Add("--no-memory");
      a.Add("--no-auto-update");
      a.Add("--no-plan");
      a.Add("--max-turns"); a.Add("40");
      a.Add("--permission-mode");
      a.Add( "dontAsk");      
      a.Add("--allow"); a.Add("mcp__theloommcp__*");    // allow theloommcp to run; adjust as needed for your MCPs
      a.Add("--disallowed-tools");
      // original: read_file,list_dir,grep,web_search,web_fetch,run_terminal_cmd,search_replace,todo_write,task 
      a.Add("web_search,web_fetch,run_terminal_cmd,search_replace,todo_write,task");

      using var process = new Process { StartInfo = psi };
      try {
        process.Start();
        process.StandardInput.Close();

        var stdoutTask = process.StandardOutput.ReadToEndAsync(ct);
        var stderrTask = process.StandardError.ReadToEndAsync(ct);
        await process.WaitForExitAsync(ct);
        var stdout = await stdoutTask;
        var stderr = await stderrTask;

        if (process.ExitCode != 0)
          throw new Exception($"grok exited with code {process.ExitCode}: {stderr}");

        return new ChatResponse {
          Output = new List<OutputItem> { new MessageOutputItem { Content = stdout.Trim() } }
        };
      } catch (OperationCanceledException) {
        KillTree(process);
        throw;
      } catch (Exception ex) {
        KillTree(process);
        _logger.LogError(ex, "Error in GrokBuildService.ChatAsync: {Message}", ex.Message);
        throw;
      } finally {
        try { File.Delete(promptFile); } catch { }
      }
    }

    private static void KillTree(Process process) {
      try { if (!process.HasExited) process.Kill(entireProcessTree: true); } catch { /* already gone */ }
    }
  }
}
