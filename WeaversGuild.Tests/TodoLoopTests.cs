using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Presence;
using Weavers.Core.Handlers.Todo;
using Weavers.Core.Models;
using WeaversGuild.Tests.Support;

namespace WeaversGuild.Tests {

  [TestClass]
  public sealed class TodoLoopTests {

    [TestInitialize]
    public void Setup() => TestHost.Gateway.Reset();

    [TestMethod]
    public void FirstSession_OnEmptyDatabase_CreatesTheOrg() {
      Assert.IsTrue(TestHost.Session.OrganizationId > 0, "No organization.");
      Assert.IsTrue(TestHost.Session.HarnessId > 0, "No harness.");
      Assert.IsTrue(TestHost.Session.SessionId > 0, "No session.");
    }

    [TestMethod]
    public async Task Complete_ForwardsToTheSuccessDesk() {
      var guild = await GuildBuilder.Create();
      var next = await guild.AddDesk("Next");
      var work = await guild.AddDesk("Work", onSuccess: next);
      var todoId = await guild.AddTodo(work);

      TestHost.Gateway.OnChat = async () => {
        var close = await TestHost.Send(new CompleteTodoCommand(todoId, "All done.", null));
        Assert.IsTrue(close?.Success == true, close?.Message);
      };

      var run = await guild.Run(todoId);
      Assert.AreEqual(RunTodoAttemptOutcome.SuccessWithResponse, run.Status, run.ErrorMessage);

      AssertStatus(WeItemType.TodoCompleteForward, await TestHost.Load(todoId));
      await AssertDeskReleased(work);

      var forwarded = Single(await guild.TodosOn(next));
      AssertStatus(WeItemType.TodoNotStarted, forwarded);
      Assert.AreEqual(todoId, forwarded.PropInt(Cx.ItFromTodo), "FromTodo should point at the closed todo.");
      Assert.AreEqual(2, forwarded.PropInt(Cx.ItTodoDepth));
      Assert.IsTrue(forwarded.Prop(Cx.ItConfirmedReady).AsBoolean(), "The next desk is enabled, so its todo should be ready.");
      StringAssert.Contains(forwarded.Prop(Cx.ItUserPromptTemplate), "All done.");

      var attempt = Single(await guild.AttemptsOn(todoId));
      AssertStatus(WeItemType.RunCompleted, attempt);
      Assert.AreEqual(forwarded.Id, attempt.PropInt(Cx.ItContinueTodo));
    }

    [TestMethod]
    public async Task ReviewFail_PushesBackWithTheChangeRequest() {
      var guild = await GuildBuilder.Create();
      var writer = await guild.AddDesk("Writer");
      var publish = await guild.AddDesk("Publish");
      var review = await guild.AddDesk("Review", onSuccess: publish, onPushback: writer);
      var todoId = await guild.AddTodo(review);

      TestHost.Gateway.OnChat = async () => {
        var close = await TestHost.Send(new ReviewFailCommand(todoId, "Too long.", "Cut the second half."));
        Assert.IsTrue(close.Success, close.Message);
      };

      var run = await guild.Run(todoId);
      Assert.AreEqual(RunTodoAttemptOutcome.SuccessWithResponse, run.Status, run.ErrorMessage);

      AssertStatus(WeItemType.TodoAbortedPushBack, await TestHost.Load(todoId));
      await AssertDeskReleased(review);

      var pushedBack = Single(await guild.TodosOn(writer));
      Assert.AreEqual(todoId, pushedBack.PropInt(Cx.ItFromTodo));
      StringAssert.Contains(pushedBack.Prop(Cx.ItUserPromptTemplate), "Too long.");
      StringAssert.Contains(pushedBack.Prop(Cx.ItUserPromptTemplate), "Cut the second half.");

      Assert.AreEqual(0, (await guild.TodosOn(publish)).Count, "A failed review must not reach the success desk.");
    }

    [TestMethod]
    public async Task NeverClosed_EventuallyFailsForward() {
      var guild = await GuildBuilder.Create();
      var fails = await guild.AddDesk("Fails");
      var work = await guild.AddDesk("Work", onFail: fails);
      var todoId = await guild.AddTodo(work);

      await RunUntilGivenUp(guild, todoId);

      AssertStatus(WeItemType.TodoFailedForward, await TestHost.Load(todoId));
      await AssertDeskReleased(work);
      Assert.AreEqual(todoId, Single(await guild.TodosOn(fails)).PropInt(Cx.ItFromTodo));
    }

    [TestMethod]
    public async Task NeverClosed_OperatorGetsEveryConfiguredAttempt() {
      var guild = await GuildBuilder.Create();
      var fails = await guild.AddDesk("Fails");
      var work = await guild.AddDesk("Work", onFail: fails, maxAttempts: 3);
      var todoId = await guild.AddTodo(work);

      await RunUntilGivenUp(guild, todoId);

      Assert.AreEqual(3, TestHost.Gateway.Calls);
    }

    /// <summary>Keeps passing the todo to the operator, as the schedule would, until infra gives up on it.</summary>
    private static async Task RunUntilGivenUp(GuildBuilder guild, int todoId) {
      for (var pass = 1; pass <= 10; pass++) {
        var run = await guild.Run(todoId);
        if (run.Status == RunTodoAttemptOutcome.MaxAttemptsReached) return;
        Assert.AreEqual(RunTodoAttemptOutcome.RanWithoutClose, run.Status, run.ErrorMessage);
      }
      Assert.Fail("Still being retried after 10 passes.");
    }

    private static void AssertStatus(WeItemType expected, ItemDto item) =>
      Assert.AreEqual(expected, (WeItemType)item.PropInt(Cx.ItStatus), $"Status of '{item.Name}'.");

    private static async Task AssertDeskReleased(int deskId) =>
      Assert.AreEqual("", (await TestHost.Load(deskId)).Prop(Cx.ItCurrentTodo), "Desk is still holding a todo.");

    private static ItemDto Single(List<ItemDto> items) {
      Assert.AreEqual(1, items.Count, "Expected exactly one item.");
      return items[0];
    }
  }
}
