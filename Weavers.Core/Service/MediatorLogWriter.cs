using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Threading.Channels;
using Weavers.Core.Entities;

namespace Weavers.Core.Service {
  public interface IMediatorLogQueue {
    void Enqueue(MediatorLog entry);
  }

  /// <summary>
  /// Single background writer. Handlers enqueue and return immediately; rows are written in
  /// batches through their own DbContext, never the handler's.
  /// Register as a singleton and start RunAsync once per process (see the registration note at the bottom).
  /// </summary>
  public sealed class MediatorLogWriter : IMediatorLogQueue {
    private readonly IDbContextFactory<FabricDbContext> _dbFactory;
    private readonly Channel<MediatorLog> _channel = Channel.CreateBounded<MediatorLog>(
      new BoundedChannelOptions(10_000) {
        FullMode = BoundedChannelFullMode.DropOldest,   // a flood loses log rows, never stalls a handler
        SingleReader = true
      });

    public MediatorLogWriter(IDbContextFactory<FabricDbContext> dbFactory) {
      _dbFactory = dbFactory;
    }

    public void Enqueue(MediatorLog entry) => _channel.Writer.TryWrite(entry);

    /// <summary>Signal shutdown; RunAsync drains what's queued, then returns.</summary>
    public void Complete() => _channel.Writer.TryComplete();

    public async Task RunAsync(CancellationToken ct = default) {
      var batch = new List<MediatorLog>(200);
      try {
        while (await _channel.Reader.WaitToReadAsync(ct)) {
          while (batch.Count < 200 && _channel.Reader.TryRead(out var e)) batch.Add(e);
          try {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            db.McpLogEntries.AddRange(batch);
            await db.SaveChangesAsync(ct);
          } catch (Exception ex) when (ex is not OperationCanceledException) {
            Debug.WriteLine($"MediatorLogWriter: dropped {batch.Count} rows: {ex.Message}");
          }
          batch.Clear();
        }
      } catch (OperationCanceledException) {
        // hard stop; anything still queued is lost. Prefer Complete() for a clean drain.
      }
    }
  }
}