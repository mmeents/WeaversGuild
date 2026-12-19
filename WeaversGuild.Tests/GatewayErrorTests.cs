using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Presence;
using WeaversGuild.Tests.Support;

namespace WeaversGuild.Tests {

  [TestClass]
  public sealed class GatewayErrorTests {

    [TestInitialize]
    public void Setup() => TestHost.Gateway.Reset();

    // EXPECTED TO FAIL until the catch block in RunTodoAttemptCommandHandler compares with >= instead of >.
    // As it stands the last attempt does not give up; the next pass does, and the gateway's error is lost.
    [TestMethod]
    public async Task ErrorOnTheLastAttempt_FailsForwardWithTheError() {
      var guild = await GuildBuilder.Create();
      var fails = await guild.AddDesk("Fails");
      var work = await guild.AddDesk("Work", onFail: fails, maxAttempts: 3);
      var todoId = await guild.AddTodo(work);

      TestHost.Gateway.OnChat = () => throw new InvalidOperationException("the model fell over");

      for (var attempt = 1; attempt <= 3; attempt++) {
        var run = await guild.Run(todoId);
        Assert.AreEqual(RunTodoAttemptOutcome.InvocationFailed, run.Status, run.ErrorMessage);
      }

      var todo = await TestHost.Load(todoId);
      Assert.AreEqual(WeItemType.TodoFailedForward, (WeItemType)todo.PropInt(Cx.ItStatus));
      StringAssert.Contains(todo.Prop(Cx.ItCloseReason), "the model fell over");
      Assert.AreEqual(1, (await guild.TodosOn(fails)).Count);
    }
  }
}
