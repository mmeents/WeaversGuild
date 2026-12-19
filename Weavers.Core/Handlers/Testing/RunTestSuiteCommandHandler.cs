using LibGit2Sharp;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text;
using System.Xml.Linq;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Testing {

  /// <summary>
  /// Builds and tests the suite's project, and records the outcome as a TestResultModel child of the suite.
  /// A failing, broken or hung run is still a result: only a bad suite (wrong id, missing file) throws.
  /// TimeoutSec covers the build and the test run together.
  /// </summary>
  public record RunTestSuiteCommand(int TestSuiteId) : IRequest<ItemDto?>;

  public class RunTestSuiteCommandHandler : IRequestHandler<RunTestSuiteCommand, ItemDto?> {
    private const int DefaultTimeoutSec = 600;
    private const string TrxFileName = "run.trx";

    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    private readonly ILogger<RunTestSuiteCommandHandler> _logger;

    public RunTestSuiteCommandHandler(FabricDbContext context, ILogger<RunTestSuiteCommandHandler> logger, IMediator mediator) {
      _context = context;
      _logger = logger;
      _mediator = mediator;
    }

    public async Task<ItemDto?> Handle(RunTestSuiteCommand request, CancellationToken cancellationToken) {
      if (request.TestSuiteId <= 0) {
        throw new Exception($"Invalid Test Suite Id {request.TestSuiteId}");
      }
      var testSuite = await _context.GetItemDtoById(request.TestSuiteId, cancellationToken)
        ?? throw new Exception($"Test Suite with Id {request.TestSuiteId} not found");
      if (testSuite.ItemTypeId != (int)WeItemType.TestSuiteModel) {
        throw new Exception($"Item with Id {request.TestSuiteId} is not a Test Suite");
      }

      var projectPath = testSuite.Prop(Cx.ItFilePath);
      if (string.IsNullOrWhiteSpace(projectPath)) {
        throw new Exception($"Test Suite with Id {request.TestSuiteId} does not have a file path");
      }
      if (!File.Exists(projectPath)) {
        throw new Exception($"Test Suite with Id {request.TestSuiteId} has a file path that does not exist: {projectPath}");
      }
      var filter = testSuite.Prop(Cx.ItFilter).Trim();
      var timeoutSec = testSuite.PropInt(Cx.ItTimeoutSec);
      if (timeoutSec <= 0) timeoutSec = DefaultTimeoutSec;

      var workingFolder = Path.GetDirectoryName(projectPath)!;
      var projectFile = Path.GetFileName(projectPath);
      var commit = TryGetCommit(workingFolder);

      // Created up front, so a run in progress shows in the tree and a crashed run is left visibly unfinished.
      var runNumber = testSuite.RelIds(WeItemType.TestResultModel).Count + 1;
      var result = await _mediator.Send(new CreateRelatedItemCommand(testSuite.Id, (int)WeRelationTypes.Contains,
          (int)WeItemType.TestResultModel, $"Run {runNumber}", "", "{}"), cancellationToken)
        ?? throw new Exception($"Failed to create Test Result item for Test Suite {testSuite.Id}");
      await _mediator.SetProperty(result, Cx.ItCommitSha, commit);

      // A fresh folder per run, so an old trx can never be mistaken for this run's.
      var resultsFolder = Path.Combine(WeaverExt.CommonAppPath, "testruns", $"{testSuite.Id}", $"{result.Id}");
      Directory.CreateDirectory(resultsFolder);

      var log = new StringBuilder();
      var clock = Stopwatch.StartNew();
      using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
      deadline.CancelAfter(TimeSpan.FromSeconds(timeoutSec));

      WeItemType status;
      int? exitCode = null;
      TrxSummary? summary = null;
      try {
        exitCode = await RunDotnet(workingFolder, log, deadline.Token, "build", projectFile);
        if (exitCode != 0) {
          status = WeItemType.TestSuiteBuildFailed;
        } else {
          var testArgs = new List<string> {
            "test", projectFile, "--no-build",
            "--logger", $"trx;LogFileName={TrxFileName}",
            "--results-directory", resultsFolder,
          };
          if (filter.Length > 0) testArgs.AddRange(["--filter", filter]);

          exitCode = await RunDotnet(workingFolder, log, deadline.Token, [.. testArgs]);
          summary = ReadTrx(Path.Combine(resultsFolder, TrxFileName));
          status = exitCode == 0 ? WeItemType.TestSuitePassed : WeItemType.TestSuiteFailed;
        }
      } catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) {
        status = WeItemType.TestSuiteTimeOut;
        AppendLine(log, $"*** Timed out after {timeoutSec}s; process tree killed. ***");
        summary = ReadTrx(Path.Combine(resultsFolder, TrxFileName));   // usually absent, but take it if it got written
      } catch (OperationCanceledException) {
        // The caller (app shutdown, schedule stop) cancelled: record that, then let the cancel go on up.
        AppendLine(log, "*** Run cancelled by the caller. ***");
        await Finish(result, WeItemType.TestSuiteFailed, exitCode, clock.Elapsed, null, log);
        throw;
      } catch (Exception ex) {
        // dotnet missing from PATH, folder gone, etc. Still a run the reviewer should see.
        _logger.LogError(ex, "Test suite {TestSuiteId} could not be run", testSuite.Id);
        AppendLine(log, $"*** Could not run: {ex.Message} ***");
        status = WeItemType.TestSuiteBuildFailed;
      }

      return await Finish(result, status, exitCode, clock.Elapsed, summary, log);
    }

    private async Task<ItemDto?> Finish(ItemDto result, WeItemType status, int? exitCode, TimeSpan elapsed,
        TrxSummary? summary, StringBuilder log) {
      // Status last: a reader that sees a final status can trust the rest is written.
      await _mediator.SetProperty(result, Cx.ItExitCode, exitCode?.ToString() ?? "");
      await _mediator.SetProperty(result, Cx.ItDuration, $"{elapsed.TotalSeconds:0.0}s");
      await _mediator.SetProperty(result, Cx.ItPassedCount, (summary?.Passed ?? 0).ToString());
      await _mediator.SetProperty(result, Cx.ItFailedCount, (summary?.Failed ?? 0).ToString());
      await _mediator.SetProperty(result, Cx.ItSkippedCount, (summary?.Skipped ?? 0).ToString());

      // Failures first, so a reviewer paging with getContentLines reaches them before the build noise.
      var content = new StringBuilder();
      content.AppendLine($"Status: {status}");
      if (summary != null && summary.Failures.Count > 0) {
        content.AppendLine();
        content.AppendLine("## Failed tests");
        foreach (var failure in summary.Failures) content.AppendLine(failure);
      }
      content.AppendLine();
      content.AppendLine("## Output");
      lock (log) content.Append(log);

      result.Description = content.ToString();
      await _mediator.UpdateItem(result, CancellationToken.None);

      await _mediator.SetProperty(result, Cx.ItStatus, status.AsIntString());
      return await _context.GetItemDtoById(result.Id, CancellationToken.None);
    }

    /// <summary>Runs dotnet with output captured line by line, so a run killed for timing out still leaves its output.</summary>
    private static async Task<int> RunDotnet(string workingFolder, StringBuilder log, CancellationToken token, params string[] args) {
      var psi = new ProcessStartInfo {
        FileName = "dotnet",
        WorkingDirectory = workingFolder,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        CreateNoWindow = true,
      };
      foreach (var arg in args) psi.ArgumentList.Add(arg);
      psi.ArgumentList.Add("--disable-build-servers");
      // Reused MSBuild nodes outlive dotnet and hold the output pipes open, which would stall the wait below.
      psi.Environment["MSBUILDNODEREUSE"] = "0";
      psi.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";

      AppendLine(log, $"> dotnet {string.Join(' ', psi.ArgumentList)}");

      using var process = new Process { StartInfo = psi };
      process.OutputDataReceived += (_, e) => { if (e.Data != null) AppendLine(log, e.Data); };
      process.ErrorDataReceived += (_, e) => { if (e.Data != null) AppendLine(log, e.Data); };

      process.Start();
      process.BeginOutputReadLine();
      process.BeginErrorReadLine();
      try {
        await process.WaitForExitAsync(token);
      } catch (OperationCanceledException) {
        KillTree(process);
        throw;
      }
      return process.ExitCode;
    }

    private static void AppendLine(StringBuilder log, string line) {
      lock (log) log.AppendLine(line);
    }

    private static void KillTree(Process process) {
      try { if (!process.HasExited) process.Kill(entireProcessTree: true); } catch { /* already gone */ }
    }

    /// <summary>The HEAD commit, marked -dirty when tracked files have uncommitted changes, since then the sha does not describe what was tested.</summary>
    private string TryGetCommit(string folder) {
      try {
        var gitRoot = Repository.Discover(folder);
        if (gitRoot == null) return "";
        using var repo = new Repository(gitRoot);
        var sha = repo.Head.Tip?.Sha ?? "";
        var dirty = repo.RetrieveStatus(new StatusOptions { IncludeUntracked = false }).IsDirty;
        return dirty && sha.Length > 0 ? sha + "-dirty" : sha;
      } catch (Exception ex) {
        _logger.LogWarning(ex, "Could not read the git commit for {Folder}", folder);
        return "";
      }
    }

    private sealed record TrxSummary(int Passed, int Failed, int Skipped, List<string> Failures);

    /// <summary>Counts and failure messages from the VSTest trx logger. Null when there is no readable file.</summary>
    private static TrxSummary? ReadTrx(string path) {
      if (!File.Exists(path)) return null;
      try {
        var doc = XDocument.Load(path);
        var counters = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "Counters");
        int Count(string name) => int.TryParse(counters?.Attribute(name)?.Value, out var n) ? n : 0;

        var failures = doc.Descendants()
          .Where(e => e.Name.LocalName == "UnitTestResult" && (string?)e.Attribute("outcome") == "Failed")
          .Select(e => {
            var message = e.Descendants().FirstOrDefault(d => d.Name.LocalName == "Message")?.Value.Trim() ?? "";
            return $"- {(string?)e.Attribute("testName")}: {message}";
          })
          .ToList();

        return new TrxSummary(
          Passed: Count("passed"),
          Failed: Count("failed") + Count("error") + Count("timeout") + Count("aborted"),
          Skipped: Count("notExecuted"),
          Failures: failures);
      } catch {
        return null;
      }
    }
  }
}
