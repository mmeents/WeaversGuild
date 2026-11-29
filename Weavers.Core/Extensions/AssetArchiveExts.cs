using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Weavers.Core.Models;
using Weavers.Core.Handlers.AssetArchive;

namespace Weavers.Core.Extensions {
  public static class AssetArchiveExts {

    public static async Task<IEnumerable<ArchiveAssetDto>?> GetArchiveAssets(this FabricDbContext context, int archiveId, 
      int PageNo, int PageSize, CancellationToken cancellationToken) 
    {
      int apn = PageNo < 1 ? 1 : PageNo;
      var result = await context.ArchiveAssets
        .AsNoTracking()
        .Where(a => a.ArchiveId == archiveId)
        .Select(ItemProjections.ToArchiveAssetDto)
        .AsSplitQuery()       
        .OrderBy(a => a.FileMtimeUtc)
        .Skip((apn-1) * PageSize)
        .Take(PageSize)
        .ToListAsync(cancellationToken);
      return result;
    }



  }

public static class BuildPlanResultExts {
    public static BuildPlanResult FailsWith(this BuildPlanReplicaCommand request, string message) {
      return new BuildPlanResult {
        Success = false,
        NewAssetPlanId = null,
        PlanSummary = new List<string>(),
        Message = message
      };
    }

    public static BuildPlanResult FailsWith(this BuildPlanOffloadCommand request, string message) {
      return new BuildPlanResult {
        Success = false,
        NewAssetPlanId = null,
        PlanSummary = new List<string>(),
        Message = message
      };
    }
  }

}
