using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Weavers.Core;
using Weavers.Core.Constants;
using Weavers.Core.Entities;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Sessions;
using Weavers.Core.Models;
using Weavers.Core.Service;

// The tests share one database and one fake gateway, so they run one at a time.
[assembly: DoNotParallelize]

namespace WeaversGuild.Tests.Support {

  /// <summary>
  /// Builds the real Weavers.Core container against a throwaway SQL Server database, once per run.
  /// The database is dropped and rebuilt at the START of a run, so after a failure it is still there to inspect.
  /// </summary>
  [TestClass]
  public sealed class TestHost {
    private const string RequiredDbPrefix = "WGTest";

    private static ServiceProvider? _services;

    public static ServiceProvider Services =>
      _services ?? throw new InvalidOperationException("TestHost has not started.");

    public static FakeGateway Gateway { get; } = new();

    public static IAppSessionService Session => Services.GetRequiredService<IAppSessionService>();

    /// <summary>Item types under the org, indented by depth, as the first session left them and before any test ran.</summary>
    public static IReadOnlyList<string> FreshInstallTree { get; private set; } = [];

    public static int FreshInstallItemCount { get; private set; }

    [AssemblyInitialize]
    public static async Task Start(TestContext context) {
      var configuration = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false)
        .Build();

      // Must stay ahead of anything that touches the database: EnsureDeleted drops whatever this points at.
      RequireTestDatabase(configuration.GetConnectionString("DefaultConnection"));

      var services = new ServiceCollection();
      services.AddLogging();
      services.AddWeaversCore<FabricDbContext>(configuration);

      // Last registration wins, so no test can reach a real model.
      services.AddSingleton<ILmStudioService>(Gateway);
      services.AddSingleton<IClaudeCodeService>(Gateway);
      services.AddSingleton<IXAiGrokService>(Gateway);

      _services = services.BuildServiceProvider();

      using (var scope = Services.CreateScope()) {
        var db = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();   // also seeds the lookup tables (HasData)

        // Keep the org's folder paths away from the real repo.
        var root = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "WGTests")).FullName;
        var settings = scope.ServiceProvider.GetRequiredService<IAppSettingService>();
        settings[Cx.ApsDefaultFolder] = new AppSetting { Key = Cx.ApsDefaultFolder, Value = root };
      }

      // First session on an empty database creates the org, harness, gateways folder, operator pool, roles...
      await Send(new GetAppSessionCommand("Test"));
      await RecordFreshInstall();
    }

    [AssemblyCleanup]
    public static void Stop() => _services?.Dispose();

    /// <summary>Sends in its own scope, the same way the MCP tool handlers do.</summary>
    public static async Task<T> Send<T>(IRequest<T> request) {
      using var scope = Services.CreateScope();
      return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(request);
    }

    /// <summary>Reads an item fresh from the database, bypassing the session cache.</summary>
    public static async Task<ItemDto> Load(int itemId) {
      using var scope = Services.CreateScope();
      var db = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
      return await db.GetItemDtoById(itemId)
        ?? throw new InvalidOperationException($"Item {itemId} not found.");
    }

    private static async Task RecordFreshInstall() {
      var tree = new List<string>();
      await Walk(Session.OrganizationId, 0);
      FreshInstallTree = tree;

      using var scope = Services.CreateScope();
      FreshInstallItemCount = await scope.ServiceProvider.GetRequiredService<FabricDbContext>().Items.CountAsync();

      async Task Walk(int itemId, int depth) {
        var item = await Load(itemId);
        tree.Add(new string(' ', depth * 2) + (WeItemType)item.ItemTypeId);
        foreach (var childId in item.RelIds()) await Walk(childId, depth + 1);
      }
    }

    private static void RequireTestDatabase(string? connectionString) {
      var name = new SqlConnectionStringBuilder(connectionString ?? "").InitialCatalog;
      if (!name.StartsWith(RequiredDbPrefix, StringComparison.OrdinalIgnoreCase)) {
        throw new InvalidOperationException(
          $"Refusing to run: the tests drop their database and '{name}' does not start with '{RequiredDbPrefix}'.");
      }
    }
  }
}
