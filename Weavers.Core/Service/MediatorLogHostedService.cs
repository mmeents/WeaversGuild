using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weavers.Core.Service {
  public sealed class MediatorLogHostedService(MediatorLogWriter writer, ILogger<MediatorLogHostedService> logger) : IHostedService {
    private Task? _run;
    public Task StartAsync(CancellationToken ct) { 
      _run = writer.RunAsync(); 
      return Task.CompletedTask; 
    }  // no token: ends only by Complete()
    public async Task StopAsync(CancellationToken ct) {
      writer.Complete();
      if (_run == null) return;
      try { 
        await _run.WaitAsync(TimeSpan.FromSeconds(3), ct); 
      } catch (Exception ex) { 
        logger.LogWarning(ex, "Mediator log drain incomplete"); 
      }
    }
  }

}
