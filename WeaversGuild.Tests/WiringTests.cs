using System.Reflection;
using Weavers.Core.Entities;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Tools;
using WeaversGuild.Tests.Support;

namespace WeaversGuild.Tests {

  /// <summary>
  /// Adding a command or an item type means touching several files, and forgetting one compiles fine.
  /// Each test here loops over the whole enum, so a new entry is covered the moment it is added.
  /// </summary>
  [TestClass]
  public sealed class WiringTests {

    // Types that fall through ParentType()'s default arm and so get seeded as their own parent.
    // Fixing one changes the seed data, so it needs a migration. Remove it from this list when you do.
    private static readonly WeItemType[] KnownWithoutParent = [
    ];

    /// <summary>Desk roles are built from commands. One without a tool tells an agent to call something that is not there.</summary>
    [TestMethod]
    public void EveryCommand_HasAnMcpTool() {
      var tools = McpToolNames();
      var missing = Enum.GetValues<WeCmdType>().Where(c => !tools.Contains(c.McpCode())).ToList();
      Assert.AreEqual(0, missing.Count, "Commands with no [McpTool]: " + string.Join(", ", missing));
    }

    /// <summary>A tool without a command can never be granted to a desk role.</summary>
    [TestMethod]
    public void EveryMcpTool_HasACommand() {
      var commands = Enum.GetValues<WeCmdType>().Select(c => c.McpCode()).ToHashSet();
      var missing = McpToolNames().Where(t => !commands.Contains(t)).ToList();
      Assert.AreEqual(0, missing.Count, "Tools with no WeCmdType: " + string.Join(", ", missing));
    }

    [TestMethod]
    public void EveryItemType_HasAParentType() {
      var orphans = Enum.GetValues<WeItemType>().Where(t => t.ParentType() == t).ToList();

      var added = orphans.Except(KnownWithoutParent).ToList();
      Assert.AreEqual(0, added.Count, "Add these to ParentType(): " + string.Join(", ", added));

      var done = KnownWithoutParent.Except(orphans).ToList();
      Assert.AreEqual(0, done.Count, "Now fixed, remove from KnownWithoutParent: " + string.Join(", ", done));
    }

    /// <summary>Creates one item of every type that has default properties and checks they all arrive with their values.</summary>
    [TestMethod]
    public async Task EveryItemType_IsCreatedWithItsDefaultProperties() {
      var problems = new List<string>();
      var bench = await TestHost.Send(new CreateRelatedItemCommand(TestHost.Session.OrganizationId,
        (int)WeRelationTypes.Contains, (int)WeItemType.OrgFolderModel, "Type Bench", "", "{}"));
      Assert.IsNotNull(bench);

      foreach (var (type, defaults) in ItemPropertyDefaultsExt.DefaultProps) {
        // There is one organization per database, and a new session takes the first it finds.
        if (type == WeItemType.OrganizationModel) continue;

        var created = await TestHost.Send(new CreateRelatedItemCommand(bench.Id,
          (int)WeRelationTypes.Contains, (int)type, $"{type}", "", "{}"));
        if (created == null) {
          problems.Add($"{type}: not created");
          continue;
        }

        var item = await TestHost.Load(created.Id);
        foreach (var expected in defaults) {
          var actual = item.Properties.FirstOrDefault(p => p.Name == expected.Key);
          if (actual == null) {
            problems.Add($"{type}.{expected.Key}: missing");
          } else if ((actual.Value ?? "") != expected.DefaultValue) {
            problems.Add($"{type}.{expected.Key}: expected '{expected.DefaultValue}', got '{actual.Value}'");
          }
        }
      }

      Assert.AreEqual(0, problems.Count, string.Join(Environment.NewLine, problems));
    }

    private static HashSet<string> McpToolNames() =>
      typeof(TodoTools).Assembly.GetTypes()
        .Where(t => t != typeof(BaseTools))   // never registered with the MCP server
        .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
        .SelectMany(m => m.GetCustomAttributesData())
        .Where(a => a.AttributeType.Name == "McpToolAttribute")
        .Select(a => (string)a.ConstructorArguments[0].Value!)
        .ToHashSet();
  }
}
