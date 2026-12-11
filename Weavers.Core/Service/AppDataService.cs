using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Models;
using Weavers.Core.Enums;
using Weavers.Core.Handlers.Comfy;
using Weavers.Core.Handlers.RelationTypes;
using Weavers.Core.Handlers.ItemTypes;
using Weavers.Core.Handlers.DepItems;
using Weavers.Core.Handlers.Builds;
using Weavers.Core.Handlers.Sessions;
using Weavers.Core.Handlers.Presence;
using Weavers.Core.Handlers.Import;
using Weavers.Core.Handlers.Todo;
using Weavers.Core.Handlers.Repos;
using Weavers.Core.Handlers.AssetArchive;
using Weavers.Core.Handlers.Survey;

namespace Weavers.Core.Service {

  public interface IAppDataService {
    Task<AppSessionResponse?> GetAppSession();
    Task<bool> EnforceDataRetentionOrgPolicy();
    Task <List<ItemDto>> GetRootProjectsAsync();
    Task<ItemDto?> GetItemById(int itemId, bool? skipCache = false);
    Task<List<ItemDto>> GetItemsByIds(List<int> itemIds);
    Task<ItemDto?> CreateItemAsync(ItemDto itemDto);
    Task<ItemDto?> CreateRelatedItemAsync(int parentItemId, int relationTypeId, int ItemTypeId, string itemName, string itemDescription, string itemData);
    Task<bool> DeleteItemAsync(int itemId);
    Task<bool> ArchiveItemAsync(int itemId, bool isArchive);
    Task<ItemDto?> UpdateItemAsync(ItemDto request);
    Task<RelationDto?> UpdateRelationAsync(RelationDto relation);
    Task<List<RelationTypeDto>> GetRelationTypesAsync();
    Task<List<ItemTypeDto>> GetAllItemTypesAsync();
    Task<ItemPropertyDto?> AddUpdateItemPropertyAsync(ItemPropertyDto? itemProperty);
    Task<List<ItemLookup>> GetItemsByItemType(int itemTypeId);
    Task<int> GetNextItemRank(int? itemId = null);
    Task UpdateItemPropertyPathRecursive(int itemId, string oldPath, string newPath);
    Task UpdateItemPropertyNamespaceRecursive(int itemId, string oldNamespace, string newNamespace);
    Task AddRemoveClassToLibDi(int ClassItemId, bool add, bool GenerateInterface);
    Task AddRemoveDbContextToLibDi(int DiItemId, bool add);
    //Task AddRemoveEntityToDbContext(int entityItemId, bool add);
    Task ProcessPropertyUpdate(ItemDto entityItem, ItemDto propertyItem);

    Task<bool> MoveItemTo(int itemId, int newParentItemId);
    Task<BuildContext> WriteLibrary(int libraryItemId, bool forceWrite);
    Task<BuildContext> WriteSolution(int solutionItemId, bool forceWrite);
    Task<BuildContext> WriteOrganization(int organizationItemId, bool forceWrite);
    Task<WriteDocumentCmdResult> WriteDocument(int itemId);

    Task<bool> SyncHarnessPresence(int harnessAppId, bool? hasLmStudio, bool? hasClaude, bool? hasComfy, bool? hasGrok);

    Task<ItemDto?> SyncLmStudioModels(int gatewayModelId);
    Task<ItemDto?> SyncGrokModels(int gatewayModelId);
    Task<ImportOrgResponse> ImportOrgDoc(string OrgDocFullPath, string OrgDocRelPath, bool OverwriteExisting);

    bool ClearCache();
    bool RemoveCacheItem(int itemId);

    Task<RunTodoAttemptResult> RunTodoItem(int todoItemId, bool isPreview);
    Task<RunComfyTodoAttemptResult> RunComfyTodoItem(int todoItemId, bool isPreview);

    Task<IReadOnlyList<ReadyTodoRow>> GetTodoByStatusReady(int harnessId, WeItemType todoStatusFilter, bool readyFilter);
    Task<IReadOnlyList<ReadyTodoRow>> GetComfyTodoByStatusReady(int harnessId, WeItemType todoStatusFilter, bool readyFilter);


    Task<bool> CheckHasRepoInHeirarcy(int repoId);

    Task<ArchiveReport> GetArchiveReport(int archiveId, ArchiveReportOrderBy orderBy, int pageNo, int pageSize);
    Task<BuildPlanResult> BuildPlanReplica(int PolicyItemId);

    Task<PlanBoard> GetPlanBoard(byte[] statusFilter, int pageSize);
    Task<PlanActionResult> ChangePlanStatus(int planId, PlanAction action, bool force);

    Task<SurveyResultStats> GetSurveyResultStats(int surveyItemId);
  }


  public class AppDataService(IServiceScopeFactory scopeFactory, ISessionItemCacheService sessionCache) : IAppDataService {
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;    
    private readonly ISessionItemCacheService _sessionCache = sessionCache;

    public async Task<AppSessionResponse?> GetAppSession() {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new GetAppSessionCommand("TheLoomAppUI");
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<bool> EnforceDataRetentionOrgPolicy() {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new EnforceDataRetentionOrgPolicyCommand();
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<List<ItemDto>> GetRootProjectsAsync() {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var query = new GetRootProjectsQuery();
      var result = await mediator.Send(query);
      return result;
    }

    public async Task<ItemDto?> GetItemById(int itemId, bool? skipCache = false) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var query = new GetItemByIdQuery(itemId, skipCache);
      var result = await mediator.Send(query);
      return result;
    }

    public async Task<List<ItemDto>> GetItemsByIds(List<int> itemIds) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var query = new GetItemsByIdsQuery(itemIds);
      var result = await mediator.Send(query);
      return result;
    }

    public async Task<ItemDto?> CreateItemAsync(ItemDto itemDto) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new CreateItemCommand(itemDto.Name, itemDto.ItemTypeId, itemDto.Description, itemDto.Data);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<ItemDto?> CreateRelatedItemAsync(int parentItemId, int relationTypeId, int ItemTypeId, string itemName, string itemDescription, string itemData) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new CreateRelatedItemCommand(parentItemId, relationTypeId, ItemTypeId, itemName, itemDescription, itemData);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<bool> DeleteItemAsync(int itemId) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new DeleteItemCommand(itemId);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<bool> ArchiveItemAsync(int itemId, bool isArchive) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new ArchiveItemCommand(itemId, isArchive);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<ItemDto?> UpdateItemAsync(ItemDto request) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new UpdateItemCommand(request.Id, request.ItemTypeId, request.Name, request.Description, request.Data, request.IsActive, request.WrittenAt);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<RelationDto?> UpdateRelationAsync(RelationDto relation) {
      ArgumentNullException.ThrowIfNull(relation);
      if (relation.RelatedItemId == null) {
        throw new ArgumentException("RelatedItemId cannot be null for updating a relation.");
      }

      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new UpdateRelationCommand(relation.Id, relation.ItemId, relation.RelationTypeId, relation.RelatedItemId ?? 0, relation.Rank);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<List<RelationTypeDto>> GetRelationTypesAsync() {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var query = new GetAllRelationTypesQuery();
      var result = await mediator.Send(query);
      return result;
    }

    public async Task<List<ItemTypeDto>> GetAllItemTypesAsync() {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var query = new GetAllItemTypesQuery();
      var result = await mediator.Send(query);
      return result;
    }

    public async Task<ItemPropertyDto?> AddUpdateItemPropertyAsync(ItemPropertyDto? itemProperty) {
      ArgumentNullException.ThrowIfNull(itemProperty);
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new AddUpdateItemPropertyCommand(
        itemProperty.Id,
        itemProperty.ItemId,
        itemProperty.Name,
        itemProperty.Value,
        itemProperty.ValueDataTypeId,
        itemProperty.EditorTypeId,
        itemProperty.ReferenceItemTypeId
      );
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<List<ItemLookup>> GetItemsByItemType(int itemTypeId) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var query = new GetItemsByItemTypeQuery(itemTypeId);
      var result = await mediator.Send(query);
      return result;
    }

    public async Task<int> GetNextItemRank(int? itemId = null) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var query = new GetNextItemRankQuery(itemId);
      var result = await mediator.Send(query);
      return result;
    }

    public async Task UpdateItemPropertyPathRecursive(int itemId, string oldPath, string newPath) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new UpdateItemPropertyPathRecursiveCommand(itemId, newPath);
      await mediator.Send(command);
    }

    public async Task UpdateItemPropertyNamespaceRecursive(int itemId, string oldNamespace, string newNamespace) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new UpdateItemPropertyNamespaceRecursiveCommand(itemId, oldNamespace, newNamespace);
      await mediator.Send(command);
    }

    public async Task AddRemoveClassToLibDi(int ClassItemId, bool add, bool generateInterface) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new AddRemoveClassToLibDiCommand(ClassItemId, add, generateInterface);
      await mediator.Send(command);
    }

    public async Task AddRemoveDbContextToLibDi(int DiItemId, bool add) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new AddRemoveDbContextToLibDiCommand(DiItemId, add);
      await mediator.Send(command);
    }

    //public async Task AddRemoveEntityToDbContext(int entityItemId, bool add) {
    //  var mediator = GetMediator();
    //  var command = new AddRemoveEntityToDbContextCommand(entityItemId, add);
    //  await mediator.Send(command);
    //}

    public async Task ProcessPropertyUpdate(ItemDto entityItem, ItemDto propertyItem) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new ProcessPropertyUpdateCommand(entityItem, propertyItem);
      await mediator.Send(command);
    }

    public async Task<bool> MoveItemTo(int itemId, int newParentItemId) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new MoveItemToCommand(itemId, newParentItemId);
      var result = await mediator.Send(command);
      return true;
    }

    public async Task<BuildContext> WriteLibrary(int libraryItemId, bool forceWrite) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new WriteLibraryCommand(libraryItemId, forceWrite);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<BuildContext> WriteSolution(int solutionItemId, bool forceWrite) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new WriteSolutionCommand(solutionItemId, forceWrite);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<BuildContext> WriteOrganization(int organizationItemId, bool forceWrite) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new WriteOrganizationCommand();
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<WriteDocumentCmdResult> WriteDocument(int itemId) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new WriteDocumentCommand(itemId);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<bool> SyncHarnessPresence(int harnessAppId, bool? hasLmStudio, bool? hasClaude, bool? hasComfy, bool? hasGrok) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new SyncHarnessPresenceCommand(harnessAppId, hasLmStudio, hasClaude, hasComfy, hasGrok);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<ItemDto?> SyncLmStudioModels(int gatewayModelId) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new SyncLmStudioModelsCommand(gatewayModelId);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<ItemDto?> SyncGrokModels(int gatewayModelId) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new SyncGrokModelsCommand(gatewayModelId);
      var result = await mediator.Send(command);
      return result;

    }

    public async Task<ImportOrgResponse> ImportOrgDoc(string OrgDocFullPath, string OrgDocRelPath, bool OverwriteExisting) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new ImportOrgDocCommand(OrgDocFullPath, OrgDocRelPath, OverwriteExisting);
      var result = await mediator.Send(command);
      return result;
    }

    public bool ClearCache() {
      return _sessionCache.ClearCache();
    }

    public bool RemoveCacheItem(int itemId) {
      return _sessionCache.RemoveCacheItem(itemId);
    }

    public async Task<RunTodoAttemptResult> RunTodoItem(int todoItemId, bool isPreview) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new RunTodoAttemptCommand(todoItemId, isPreview);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<IReadOnlyList<ReadyTodoRow>> GetTodoByStatusReady(int harnessId, WeItemType todoStatusFilter, bool readyFilter) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new GetTodoByStatusReadyCommand(harnessId, todoStatusFilter, readyFilter);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<IReadOnlyList<ReadyTodoRow>> GetComfyTodoByStatusReady(int harnessId, WeItemType todoStatusFilter, bool readyFilter) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new GetComfyTodoByStatusCommand(harnessId, todoStatusFilter, readyFilter);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<bool> CheckHasRepoInHeirarcy(int repoId) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new HierarchyContainsRepoQuery(repoId);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<RunComfyTodoAttemptResult> RunComfyTodoItem(int todoItemId, bool isPreview) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new RunComfyTodoAttemptCommand(todoItemId, isPreview);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<ArchiveReport> GetArchiveReport(int archiveId, ArchiveReportOrderBy orderBy, int pageNo, int pageSize) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var query = new GetReportQuery(archiveId, orderBy, pageNo, pageSize);
      var result = await mediator.Send(query);
      return result;
    }

    public async Task<BuildPlanResult> BuildPlanReplica(int PolicyItemId) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var result = await mediator.Send(new BuildPlanReplicaCommand(PolicyItemId));
      return result;
    }

    public async Task<PlanBoard> GetPlanBoard(byte[] statusFilter, int pageSize) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var query = new GetPlanBoardQuery(statusFilter, pageSize);
      var result = await mediator.Send(query);
      return result;
    }

    public async Task<PlanActionResult> ChangePlanStatus(int planId, PlanAction action, bool force) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var command = new ChangePlanStatusCommand(planId, action, force);
      var result = await mediator.Send(command);
      return result;
    }

    public async Task<SurveyResultStats> GetSurveyResultStats(int surveyItemId) {
      using var scope = _scopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var query = new GetSurveyResultsCommand(surveyItemId);
      var result = await mediator.Send(query);
      return result;
    }

  }
}
