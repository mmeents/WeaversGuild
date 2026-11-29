using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weavers.Core.Models {
  public sealed class CandidateAsset {
    public int ArchiveAssetId;
    public int MediaAssetId;
    public string RelPath = "";
    public long FileSize;
    public DateTime? CapturedLocal;
    public byte[] FileHash = Array.Empty<byte>();
    public string TargetRelPath = "";
  }

  public sealed class DeleteCandidate {
    public int SourceArchiveAssetId;
    public int MediaAssetId;
    public string RelPath = "";
    public long FileSize;
    public DateTime? CapturedLocal;
    public int TargetArchiveAssetId;
  }

}
