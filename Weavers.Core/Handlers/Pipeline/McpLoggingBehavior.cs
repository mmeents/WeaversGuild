using MediatR;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Weavers.Core.Entities;
using Weavers.Core.Extensions;
using Weavers.Core.Service;

namespace Weavers.Core.Handlers.Pipeline {

  public interface IMcpRequest { }

  public class McpLoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull {
    private static readonly JsonSerializerOptions _json = new() {
      ReferenceHandler = ReferenceHandler.IgnoreCycles,   // DTOs with back-references (Property.Item) won't throw
      MaxDepth = 64
    };

    private readonly IMediatorLogQueue _log;
    private readonly IAppSessionService _session;

    public McpLoggingBehavior(IMediatorLogQueue log, IAppSessionService session) {
      _log = log;
      _session = session;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct) {
      if (request is not IMcpRequest) return await next();

      var calledAt = DateTime.UtcNow;                // start time, not end time
      var inputJson = SafeJson(request);
      var sw = Stopwatch.StartNew();
      TResponse response;
      try {
        response = await next();
      } catch (Exception ex) {
        sw.Stop();
        _log.Enqueue(new MediatorLog {
          CalledAt = calledAt,
          OpName = typeof(TRequest).Name,
          InputJson = inputJson,
          OutputJson = null,
          DurationMs = (int)sw.ElapsedMilliseconds,
          SessionId = _session.SessionId,
          Success = false,
          ErrorMsg = ex.ToString()                     // full stack; the grid shows the first 300 chars
        });
        throw;
      }
      sw.Stop();

      // Outside the try: a response that won't serialize can no longer turn a success into an exception.
      _log.Enqueue(new MediatorLog {
        CalledAt = calledAt,
        OpName = typeof(TRequest).Name,
        InputJson = inputJson,
        OutputJson = SafeJson(response),
        DurationMs = (int)sw.ElapsedMilliseconds,
        SessionId = _session.SessionId,
        Success = true
      });
      return response;
    }

    private static string SafeJson(object? value) {
      try {
        return JsonSerializer.Serialize(value, _json);
      } catch (Exception ex) {
        return JsonSerializer.Serialize(new { _serializeError = ex.Message, type = value?.GetType().FullName });
      }
    }
  }



}
