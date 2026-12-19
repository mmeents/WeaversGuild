using Weavers.Core.Models;
using Weavers.Core.Service;

namespace WeaversGuild.Tests.Support {

  /// <summary>
  /// Stands in for LM Studio, Claude Code and Grok. A real operator closes its todo through MCP while the chat
  /// call is still running, so a test scripts that behaviour with <see cref="OnChat"/>.
  /// Left unscripted, the operator just talks and never closes the todo.
  /// </summary>
  public sealed class FakeGateway : ILmStudioService, IClaudeCodeService, IXAiGrokService {

    public int Calls { get; private set; }
    public ChatRequest? LastRequest { get; private set; }
    public Func<Task>? OnChat { get; set; }

    public void Reset() {
      Calls = 0;
      LastRequest = null;
      OnChat = null;
    }

    private async Task<ChatResponse> Chat(ChatRequest request) {
      Calls++;
      LastRequest = request;
      if (OnChat != null) await OnChat();
      return new ChatResponse { Output = [new MessageOutputItem { Content = "fake response" }] };
    }

    // LM Studio
    public Task<ChatResponse> ChatAsync(int GatewayPresenceId, ChatRequest request, CancellationToken ct = default)
      => Chat(request);

    // Claude Code
    public Task<ChatResponse> ChatAsync(int GatewayPresenceId, ChatRequest request, bool skipPermissions, CancellationToken ct = default)
      => Chat(request);

    // Grok
    public Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken ct = default)
      => Chat(request);

    public Task<List<LmModel>> GetLlmModelsAsync(int GatewayPresenceId, CancellationToken ct = default)
      => Task.FromResult(new List<LmModel>());

    public Task<List<LmModel>> GetLlmModelsAsync(CancellationToken ct = default)
      => Task.FromResult(new List<LmModel>());
  }
}
