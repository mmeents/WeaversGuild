using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Weavers.Core.Constants;
using Weavers.Core.Entities;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;
using Weavers.Core.Service;

namespace Weavers.Core.Handlers.AssetArchive {

  public record BuildPlanOffloadCommand(int OffloadPolicyId) : IMcpRequest, IRequest<BuildPlanResult>; 

  public class BuildPlanOffloadCommandHandler : IRequestHandler<BuildPlanOffloadCommand, BuildPlanResult> {
    private readonly FabricDbContext _context;
    private readonly IMediator _mediator;
    private const int InsertChunk = 5000;
    private const int SampleLines = 10;

    public BuildPlanOffloadCommandHandler(FabricDbContext context, IMediator mediator) {
      _context = context;
      _mediator = mediator;
    }

    public async Task<BuildPlanResult> Handle(BuildPlanOffloadCommand request, CancellationToken cancellationToken) {

      // ── 1. Policy ────────────────────────────────────────────────────────────
      var offloadPolicyItem = await _context.GetItemDtoById(request.OffloadPolicyId);
      if (offloadPolicyItem == null) {
        return request.FailsWith($"Offload policy item with ID {request.OffloadPolicyId} not found.");
      }
      if (offloadPolicyItem.ItemTypeId != (int)WeItemType.OffloadPolicyModel) {
        return request.FailsWith($"Item with ID {request.OffloadPolicyId} is not of type OffloadPolicyModel.");
      }

      var offloadArchiveIdP = offloadPolicyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItTargetArchive)?.Value.AsInt32();
      if (offloadArchiveIdP is null or 0) {
        return request.FailsWith($"Offload archive ID not set on offload policy {request.OffloadPolicyId}.");
      }
      int targetArchiveId = offloadArchiveIdP.Value;
      int minAgeDays = offloadPolicyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItMinAgeDays)?.Value.AsInt32() ?? 0;
      var budgetBytes = offloadPolicyItem.Properties.FirstOrDefault(p => p.Name == Cx.ItBitBudget)?.Value.ParseFileSize();
      var cutoffLocal = DateTime.Now.AddDays(-minAgeDays);

      int sourceArchiveId;
      try {
        sourceArchiveId = offloadPolicyItem.GetParentId();
      } catch (Exception ex) {
        return request.FailsWith($"Error resolving the parent archive of policy {request.OffloadPolicyId}: {ex.Message}");
      }
      if (sourceArchiveId == targetArchiveId) {
        return request.FailsWith("Offload archive must be different from the policy's parent archive.");
      }

      // ── 2. Both archives ────────────────────────────────────────────────────
      var archiveItems = await _mediator.Send(new GetItemsByIdsQuery(new List<int> { targetArchiveId, sourceArchiveId }), cancellationToken);
      var sourceArchiveItem = archiveItems.FirstOrDefault(i => i.Id == sourceArchiveId);
      var targetArchiveItem = archiveItems.FirstOrDefault(i => i.Id == targetArchiveId);
      if (sourceArchiveItem == null) {
        return request.FailsWith($"Source archive item with ID {sourceArchiveId} not found.");
      }
      if (targetArchiveItem == null) {
        return request.FailsWith($"Offload archive item with ID {targetArchiveId} not found.");
      }
      if (sourceArchiveItem.ItemTypeId != (int)WeItemType.AssetArchiveModel || targetArchiveItem.ItemTypeId != (int)WeItemType.AssetArchiveModel) {
        return request.FailsWith("Both ends of an offload policy must be AssetArchiveModel items.");
      }

      var sourceHarnessId = sourceArchiveItem.Properties.FirstOrDefault(p => p.Name == Cx.ItServiceHost)?.Value.AsInt32();
      var targetHarnessId = targetArchiveItem.Properties.FirstOrDefault(p => p.Name == Cx.ItServiceHost)?.Value.AsInt32();
      var targetRootFolder = targetArchiveItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRootFolder)?.Value;
      var targetArchiveKind = targetArchiveItem.Properties.FirstOrDefault(p => p.Name == Cx.ItArchiveKind)?.Value.AsInt32();
      var targetArchivePlan = targetArchiveItem.Properties.FirstOrDefault(p => p.Name == Cx.ItArchivePlan)?.Value.AsInt32()
                              ?? (int)WeItemType.AsmMirror;

      // ArchiveKinds 330: AkICloudSync = 331, AkArchive = 332, AkReplica = 333, AkRemovable = 334
      // ArchiveStorageModels 340: AsmMirror = 341, AsmByDate = 342
      if (sourceHarnessId is null or 0) return request.FailsWith($"Source archive {sourceArchiveId} has no ServiceHost.");
      if (targetHarnessId is null or 0) return request.FailsWith($"Offload archive {targetArchiveId} has no ServiceHost.");
      if (string.IsNullOrWhiteSpace(targetRootFolder)) return request.FailsWith($"Offload archive {targetArchiveId} has no RootFolder.");
      if (targetArchiveKind == (int)WeItemType.AkICloudSync) {
        // Writing into an iCloud sync folder uploads to the account we're trying to drain.
        return request.FailsWith("An iCloud sync archive can't be an offload target.");
      }
      if (targetArchivePlan != (int)WeItemType.AsmMirror && targetArchivePlan != (int)WeItemType.AsmByDate) {
        return request.FailsWith($"Offload archive {targetArchiveId} has an unknown ArchivePlan ({targetArchivePlan}).");
      }

      // ── 3. One open plan per policy ─────────────────────────────────────────
      var openPlans = await _context.AssetPlans
        .Where(p => p.PolicyItemId == request.OffloadPolicyId
                 && (p.Status == (byte)AssetPlanStatus.Draft
                  || p.Status == (byte)AssetPlanStatus.Approved
                  || p.Status == (byte)AssetPlanStatus.Running
                  || p.Status == (byte)AssetPlanStatus.Paused))
        .Select(p => new { p.Id, p.Status })
        .ToListAsync(cancellationToken);
      if (openPlans.Any(p => p.Status != (byte)AssetPlanStatus.Draft)) {
        return request.FailsWith($"Policy {request.OffloadPolicyId} already has an approved or running plan ({openPlans.First(p => p.Status != (byte)AssetPlanStatus.Draft).Id}). Finish or cancel it first.");
      }

      // ── 4. Catalog freshness (both sides must have been scanned) ───────────
      const byte present = (byte)ArchiveAssetStatus.Present;
      var sourceLastSeen = await _context.ArchiveAssets.Where(a => a.ArchiveId == sourceArchiveId)
        .MaxAsync(a => (DateTime?)a.LastSeenUtc, cancellationToken);
      if (sourceLastSeen == null) {
        return request.FailsWith($"Source archive {sourceArchiveId} has never been synced. Sync it first.");
      }
      var targetLastSeen = await _context.ArchiveAssets.Where(a => a.ArchiveId == targetArchiveId)
        .MaxAsync(a => (DateTime?)a.LastSeenUtc, cancellationToken);

      // ── 5. Set difference: source content not present in target ───────────
      var targetMediaIds = _context.ArchiveAssets
        .Where(t => t.ArchiveId == targetArchiveId && t.Status == present)
        .Select(t => t.MediaAssetId);

      var rows = await _context.ArchiveAssets.AsNoTracking()
        .Where(s => s.ArchiveId == sourceArchiveId && s.Status == present && !targetMediaIds.Contains(s.MediaAssetId))
        .Select(s => new CandidateAsset {
          ArchiveAssetId = s.Id,
          MediaAssetId = s.MediaAssetId,
          RelPath = s.RelPath,
          FileSize = s.Asset.FileSize,
          CapturedLocal = s.Asset.CapturedLocal,
          FileHash = s.Asset.FileHash,
        })
        .ToListAsync(cancellationToken);

      // Dups inside the source collapse to one copy (lowest ArchiveAssetId = stable choice).
      var candidates = rows
        .GroupBy(r => r.MediaAssetId)
        .Select(g => g.OrderBy(r => r.ArchiveAssetId).First())
        .OrderBy(c => c.ArchiveAssetId)
        .ToList();
      int sourceDupsCollapsed = rows.Count - candidates.Count;

      // ── 5b. Trim: oldest verified-elsewhere files until under budget ─────────      
      var currentBytes = await _context.ArchiveAssets
        .Where(a => a.ArchiveId == sourceArchiveId && a.Status == present)
        .SumAsync(a => (long?)a.Asset.FileSize, cancellationToken) ?? 0;
      var excess = currentBytes - budgetBytes;

      var deletes = new List<DeleteCandidate>();
      long freeing = 0;
      if (budgetBytes > 0 && excess > 0) {
        // verified copy in the target: pick one target row per content (the one we'll re-hash before deleting)
        var verifiedInTarget = _context.ArchiveAssets
          .Where(t => t.ArchiveId == targetArchiveId && t.Status == present && t.LastVerifiedUtc != null);

        var pool = await (
          from s in _context.ArchiveAssets.AsNoTracking()
          where s.ArchiveId == sourceArchiveId && s.Status == present
             && s.Asset.CapturedLocal != null && s.Asset.CapturedLocal < cutoffLocal
             && s.Asset.CapturedSource != (byte)CapturedSource.FileMtime      // don't trust download-date ages
          let t = verifiedInTarget.Where(t => t.MediaAssetId == s.MediaAssetId).OrderBy(t => t.Id).FirstOrDefault()
          where t != null
          orderby s.Asset.CapturedLocal, s.Id
          select new DeleteCandidate {
            SourceArchiveAssetId = s.Id,
            MediaAssetId = s.MediaAssetId,
            RelPath = s.RelPath,
            FileSize = s.Asset.FileSize,
            CapturedLocal = s.Asset.CapturedLocal,
            TargetArchiveAssetId = t.Id,
          }).ToListAsync(cancellationToken);

        foreach (var d in pool) {
          if (freeing >= excess) break;
          deletes.Add(d);
          freeing += d.FileSize;
        }
      }

      // ── 6. Target paths + collision resolution ─────────────────────────────
      foreach (var c in candidates) {
        c.TargetRelPath = targetArchivePlan == (int)WeItemType.AsmByDate
          ? c.RelPath.ByDatePath(c.CapturedLocal)
          : c.RelPath;
      }

      // Paths already used in the target (by content that is NOT being copied, by definition).
      var takenInTarget = new HashSet<string>(
        await _context.ArchiveAssets.AsNoTracking()
          .Where(t => t.ArchiveId == targetArchiveId && t.Status == present)
          .Select(t => t.RelPath)
          .ToListAsync(cancellationToken),
        StringComparer.OrdinalIgnoreCase);

      // First claimant of a path keeps the plain name; later ones (and anything hitting an
      // existing target file) get a short-hash suffix: IMG_0001~3fa9c2d1.JPG
      var claimed = new HashSet<string>(takenInTarget, StringComparer.OrdinalIgnoreCase);
      int renamed = 0;
      foreach (var c in candidates) {
        if (claimed.Add(c.TargetRelPath)) continue;
        var suffixed = c.TargetRelPath.WithHashSuffix(c.FileHash, 8);
        if (!claimed.Add(suffixed)) {
          suffixed = c.TargetRelPath.WithHashSuffix(c.FileHash, 16);
          claimed.Add(suffixed);
        }
        c.TargetRelPath = suffixed;
        renamed++;
      }

      long totalBytes = candidates.Sum(c => c.FileSize);

      // ── 7. Write plan + commands in one transaction ────────────────────────
      _context.ChangeTracker.AutoDetectChangesEnabled = false;
      int planId;
      try {
        await using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);

        // Rebuilding replaces any previous Draft for this policy (commands cascade).
        foreach (var draft in openPlans) {
          await _context.AssetPlans.Where(p => p.Id == draft.Id).ExecuteDeleteAsync(cancellationToken);
        }

        var plan = new AssetPlan {
          PolicyItemId = request.OffloadPolicyId,
          Kind = (byte)AssetCommandKind.Offload,
          Status = (byte)AssetPlanStatus.Draft,
          CommandCount = candidates.Count,
          Bytes = totalBytes,
          CreatedUtc = DateTime.UtcNow,
        };
        _context.AssetPlans.Add(plan);
        await _context.SaveChangesAsync(cancellationToken);
        planId = plan.Id;
        _context.ChangeTracker.Clear();

        var now = DateTime.UtcNow;
        for (int i = 0; i < candidates.Count; i += InsertChunk) {
          foreach (var c in candidates.Skip(i).Take(InsertChunk)) {
            _context.AssetCommands.Add(new AssetCommand {
              AssetPlanId = planId,
              Kind = (byte)AssetCommandKind.Replicate,
              Status = (byte)AssetCommandStatus.Pending,
              Step = (byte)AssetCommandStep.None,
              MediaAssetId = c.MediaAssetId,
              Bytes = c.FileSize,
              SourceHarnessId = sourceHarnessId.Value,
              SourceArchiveId = sourceArchiveId,
              SourceArchiveAssetId = c.ArchiveAssetId,
              TargetHarnessId = targetHarnessId.Value,
              TargetArchiveId = targetArchiveId,
              TargetRelPath = c.TargetRelPath,
              CreatedUtc = now,
            });
          }
          await _context.SaveChangesAsync(cancellationToken);
          _context.ChangeTracker.Clear();
        }

        foreach (var d in deletes) {
          _context.AssetCommands.Add(new AssetCommand {
            AssetPlanId = planId,
            Kind = (byte)AssetCommandKind.Delete,
            Status = (byte)AssetCommandStatus.Pending,
            MediaAssetId = d.MediaAssetId,
            Bytes = d.FileSize,
            SourceHarnessId = sourceHarnessId.Value,
            SourceArchiveId = sourceArchiveId,
            SourceArchiveAssetId = d.SourceArchiveAssetId,
            TargetHarnessId = targetHarnessId.Value,
            TargetArchiveId = targetArchiveId,
            TargetRelPath = "",                              // not used by deletes
            TargetArchiveAssetId = d.TargetArchiveAssetId,   // the exact copy to re-verify
            CreatedUtc = now,
          });
        }

        await tx.CommitAsync(cancellationToken);
      } finally {
        _context.ChangeTracker.AutoDetectChangesEnabled = true;
        _context.ChangeTracker.Clear();
      }

      // ── 8. Summary for review / approval ───────────────────────────────────
      var commandCount = candidates.Count + deletes.Count;      
      var summary = new List<string> {
        $"Plan {planId} (Draft): {sourceArchiveItem.Name} -> {targetArchiveItem.Name}, layout {(targetArchivePlan == (int)WeItemType.AsmByDate ? "ByDate" : "Mirror")}",
        $"{candidates.Count:N0} files, {totalBytes.FormatBytes()} to copy",
        $"{budgetBytes!.Value.FormatBytes()} budgeted bytes",
        $"{deletes.Count:N0} files, {freeing.FormatBytes()} bytes to delete",
        $"{sourceDupsCollapsed:N0} duplicate copies inside the source collapsed",
        $"{renamed:N0} target names suffixed to avoid collisions",
        $"Source last synced {sourceLastSeen:yyyy-MM-dd HH:mm} UTC; target " +
          (targetLastSeen is null ? "never synced (treated as empty)" : $"last synced {targetLastSeen:yyyy-MM-dd HH:mm} UTC"),
      };
      if (sourceHarnessId != targetHarnessId) {
        summary.Add($"Cross-machine plan: executed by harness {targetHarnessId} pulling from harness {sourceHarnessId}.");
      }
      summary.AddRange(candidates.Take(SampleLines).Select(c => $"  {c.RelPath}  ->  {c.TargetRelPath}"));
      if (candidates.Count > SampleLines) summary.Add($"  ... and {candidates.Count - SampleLines:N0} more");

      return new BuildPlanResult {
        Success = true,
        NewAssetPlanId = planId,
        PlanSummary = summary,
        Message = commandCount == 0
          ? $"Plan {planId} created with nothing to copy: {targetArchiveItem.Name} already holds everything in {sourceArchiveItem.Name}."
          : $"Plan {planId} created as Draft: {commandCount:N0} commands(copy, delete), {totalBytes.FormatBytes()}. Review and approve to run.",
      };

    }
  }
}
