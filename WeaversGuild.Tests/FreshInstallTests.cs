using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Weavers.Core;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Sessions;
using Weavers.Core.Service;
using WeaversGuild.Tests.Support;

namespace WeaversGuild.Tests {

  /// <summary>What the first session builds on an empty database, and that later sessions do not build it again.</summary>
  [TestClass]
  public sealed class FreshInstallTests {

    // Types only: the names carry this machine's and user's names.
    private static readonly string[] ExpectedTree = [
      "OrganizationModel",
      "  HarnessAppModel",
      "    HarnessSessionsModel",
      "      HarnessAppSessionModel",
      "    HarnessGatewaysModel",
      "      PresenceTheLoomAppGatewayModel",
      "        PresModelHumanModel",
      "  CredentialStoreModel",
      "  DigitalOperatorPoolModel",
      "    DigitalOperatorModel",
      "  OrgDeskRolesModel",
      "  WorkGroupModel",
      "    DeskLogModel",
      "      TodoModel",
      "  OrgFolderModel",
    ];

    [TestMethod]
    public void FirstSession_BuildsTheOrgTree() {
      Assert.AreEqual(
        string.Join(Environment.NewLine, ExpectedTree),
        string.Join(Environment.NewLine, TestHost.FreshInstallTree));

      // The tree is walked from the org, so a higher count means something was created but never attached.
      Assert.AreEqual(ExpectedTree.Length, TestHost.FreshInstallItemCount, "Items exist outside the org tree.");
    }

    [TestMethod]
    public async Task FirstSession_WiresUpTheHumanOperator() {
      var presenceId = await SettingAsId(TestHost.Session.GetHumanHarnessKey());
      var operatorId = await SettingAsId(TestHost.Session.GetHumanOperatorKey());
      var todoId = await SettingAsId(TestHost.Session.GetHumanTodoKey());

      Assert.AreEqual((int)WeItemType.PresModelHumanModel, (await TestHost.Load(presenceId)).ItemTypeId);
      Assert.AreEqual((int)WeItemType.TodoModel, (await TestHost.Load(todoId)).ItemTypeId);

      var human = await TestHost.Load(operatorId);
      Assert.AreEqual((int)WeItemType.DigitalOperatorModel, human.ItemTypeId);
      Assert.AreEqual(presenceId, human.PropInt(Cx.ItPresence), "The operator should point at the human presence.");
    }

    [TestMethod]
    public async Task LaterSession_AddsOnlyItsOwnSessionItem() {
      var orgId = TestHost.Session.OrganizationId;
      var harnessId = TestHost.Session.HarnessId;
      var before = await CountItems();

      var session = await TestHost.Send(new GetAppSessionCommand("Test"));

      Assert.IsNotNull(session);
      Assert.AreEqual(orgId, session.OrganizationId);
      Assert.AreEqual(harnessId, session.HarnessId);
      Assert.AreEqual(before + 1, await CountItems());
    }

    private static async Task<int> SettingAsId(string key) {
      using var scope = TestHost.Services.CreateScope();
      var setting = await scope.ServiceProvider.GetRequiredService<IAppSettingService>().GetByKeyAsync(key);
      Assert.IsNotNull(setting, $"Setting '{key}' was not saved.");
      return setting.Value.AsInt();
    }

    private static async Task<int> CountItems() {
      using var scope = TestHost.Services.CreateScope();
      return await scope.ServiceProvider.GetRequiredService<FabricDbContext>().Items.CountAsync();
    }
  }
}
