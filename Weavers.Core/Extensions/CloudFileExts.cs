using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weavers.Core.Extensions {

  public enum CloudFileState { NotFound, Local, LocalPinned, Placeholder, PlaceholderPinned }

  public static class CloudFileExts {
    public const FileAttributes Pinned = (FileAttributes)0x00080000;
    public const FileAttributes Unpinned = (FileAttributes)0x00100000;
    public const FileAttributes RecallOnOpen = (FileAttributes)0x00040000;
    public const FileAttributes RecallOnDataAccess = (FileAttributes)0x00400000;
    private const FileAttributes NotLocalMask = RecallOnDataAccess | RecallOnOpen | FileAttributes.Offline;

    public static CloudFileState GetState(string path) {
      if (!File.Exists(path)) return CloudFileState.NotFound;
      var a = File.GetAttributes(path);
      var local = (a & NotLocalMask) == 0;
      var pinned = (a & Pinned) != 0;
      return (local, pinned) switch {
        (true, false) => CloudFileState.Local,
        (true, true) => CloudFileState.LocalPinned,
        (false, false) => CloudFileState.Placeholder,
        (false, true) => CloudFileState.PlaceholderPinned,   // download requested, not arrived yet
      };
    }

    public static bool IsLocal(string path) => GetState(path) is CloudFileState.Local or CloudFileState.LocalPinned;

    /// <summary>"Always keep on this device". Returns immediately; the provider downloads in the background.</summary>
    public static void Pin(string path) {
      var a = File.GetAttributes(path);
      File.SetAttributes(path, (a | Pinned) & ~Unpinned);
    }

    /// <summary>Back to normal cloud behaviour (neither pinned nor freed). Use after copying so a
    /// 34k-file folder doesn't stay pinned to the local disk forever.</summary>
    public static void ClearPin(string path) {
      var a = File.GetAttributes(path);
      File.SetAttributes(path, a & ~(Pinned | Unpinned));
    }

    /// <summary>Polls until the file is local, or the timeout passes. Returns the final state.</summary>
    public static async Task<CloudFileState> WaitForLocalAsync(string path, TimeSpan timeout, TimeSpan? poll = null,
                                                               CancellationToken ct = default) {
      var interval = poll ?? TimeSpan.FromSeconds(1);
      var sw = Stopwatch.StartNew();
      while (true) {
        var state = GetState(path);
        if (state is CloudFileState.Local or CloudFileState.LocalPinned or CloudFileState.NotFound) return state;
        if (sw.Elapsed >= timeout) return state;
        await Task.Delay(interval, ct);
      }
    }

    /// <summary>Forces hydration by reading the whole file. Blocks until the provider delivers it.</summary>
    public static async Task<long> HydrateByReadAsync(string path, CancellationToken ct = default) {
      await using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
                                          1 << 20, FileOptions.Asynchronous | FileOptions.SequentialScan);
      await fs.CopyToAsync(Stream.Null, ct);
      return fs.Length;
    }

    public static string Describe(string path) {
      if (!File.Exists(path)) return $"{path}: not found";
      var a = File.GetAttributes(path);
      return $"{Path.GetFileName(path)}: {GetState(path)}  (attrs 0x{(int)a:X8}, size {new FileInfo(path).Length:N0})";
    }
  }
}
