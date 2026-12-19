using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Presence;
using Weavers.Core.Models;

namespace WeaversGuild.Tests.Support {

  /// <summary>
  /// Builds a small private corner of the guild for one test: its own work group, desk role and operator.
  /// Everything goes through the real commands, so property defaults are always the current ones.
  /// </summary>
  public sealed class GuildBuilder {
    private readonly int _workGroupId;
    private readonly int _roleId;
    private readonly int _operatorId;

    private GuildBuilder(int workGroupId, int roleId, int operatorId) {
      _workGroupId = workGroupId;
      _roleId = roleId;
      _operatorId = operatorId;
    }

    public static async Task<GuildBuilder> Create() {
      var org = await TestHost.Load(TestHost.Session.OrganizationId);
      var harness = await TestHost.Load(TestHost.Session.HarnessId);

      // Nested, not directly under the org: a new session looks there for the one WorkGroups folder.
      var workGroup = await AddChild(ChildId(org, WeItemType.WorkGroupModel), WeItemType.WorkGroupModel, "Test Group");
      var role = await AddChild(ChildId(org, WeItemType.OrgDeskRolesModel), WeItemType.DeskRoleModel, "Test Role");

      // operator -> model -> gateway -> gateways folder -> harness is the chain RunTodoAttempt resolves.
      var gateway = await AddChild(ChildId(harness, WeItemType.HarnessGatewaysModel),
        WeItemType.PresenceLmStudioGatewayModel, "Fake Gateway");
      var model = await AddChild(gateway.Id, WeItemType.PresModelLmStudioModel, "Fake Model",
        (Cx.ItModelKey, "fake/model"));
      var worker = await AddChild(ChildId(org, WeItemType.DigitalOperatorPoolModel),
        WeItemType.DigitalOperatorModel, "Test Operator",
        (Cx.ItPresence, model.Id.ToString()));

      return new GuildBuilder(workGroup.Id, role.Id, worker.Id);
    }

    public async Task<int> AddDesk(string name, int? onSuccess = null, int? onFail = null, int? onPushback = null,
        int maxAttempts = 3, bool enabled = true) {
      var desk = await AddChild(_workGroupId, WeItemType.DeskModel, name,
        (Cx.ItDeskRole, _roleId.ToString()),
        (Cx.ItOperator, _operatorId.ToString()),
        (Cx.ItSystemPromptTemplate, "This is the {{model.desk}} desk."),
        (Cx.ItEnabled, enabled ? "1" : "0"),
        (Cx.ItMaxAttempts, maxAttempts.ToString()),
        (Cx.ItOnSuccessSendTo, onSuccess?.ToString() ?? ""),
        (Cx.ItOnFailSendTo, onFail?.ToString() ?? ""),
        (Cx.ItOnPushbackSendTo, onPushback?.ToString() ?? ""));
      return desk.Id;
    }

    public async Task<int> AddTodo(int deskId, string prompt = "Do the work.") {
      var todo = await AddChild(deskId, WeItemType.TodoModel, "Test Todo", (Cx.ItUserPromptTemplate, prompt));
      return todo.Id;
    }

    public Task<RunTodoAttemptResult> Run(int todoId) =>
      TestHost.Send(new RunTodoAttemptCommand(todoId, IsPreview: false));

    public Task<List<ItemDto>> TodosOn(int deskId) => Children(deskId, WeItemType.TodoModel);

    public Task<List<ItemDto>> AttemptsOn(int todoId) => Children(todoId, WeItemType.TodoAttemptModel);

    private static async Task<List<ItemDto>> Children(int parentId, WeItemType type) {
      var parent = await TestHost.Load(parentId);
      var result = new List<ItemDto>();
      foreach (var id in parent.RelIds(type)) result.Add(await TestHost.Load(id));
      return result;
    }

    private static int ChildId(ItemDto parent, WeItemType type) {
      var ids = parent.RelIds(type);
      return ids.Count > 0 ? ids[0] : throw new InvalidOperationException($"{parent.Name} has no {type} child.");
    }

    private static async Task<ItemDto> AddChild(int parentId, WeItemType type, string name,
        params (string Name, string Value)[] properties) {
      using var scope = TestHost.Services.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

      var item = await mediator.Send(new CreateRelatedItemCommand(
          parentId, (int)WeRelationTypes.Contains, (int)type, name, "", "{}"))
        ?? throw new InvalidOperationException($"Could not create {type} '{name}'.");

      foreach (var (propName, value) in properties) {
        // SetProperty silently skips a property the type does not have; a test should hear about it.
        if (!item.Properties.Any(p => p.Name == propName)) {
          throw new InvalidOperationException($"{type} has no '{propName}' property.");
        }
        await mediator.SetProperty(item, propName, value);
      }
      return item;
    }
  }
}
