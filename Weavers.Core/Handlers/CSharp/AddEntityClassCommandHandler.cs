using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.DepItems;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.CSharp {
  public record AddEntityClassCommand(int parentItemId, string? className, string? dbTableName) : IMcpRequest, IRequest<ItemDto?>;
  public class AddEntityClassCommandHandler : IRequestHandler<AddEntityClassCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    public AddEntityClassCommandHandler(IMediator mediator, FabricDbContext context) {
      _mediator = mediator;
      _context = context;
    }

    public async Task<ItemDto?> Handle(AddEntityClassCommand request, CancellationToken cancellationToken) {

      var parentItem = await _context.GetItemDtoById(request.parentItemId);
      if (parentItem == null || !parentItem.IsValidNamespaceParent()) {
        throw new InvalidOperationException($"Parent item with ID {request.parentItemId} is not a valid namespace or library model.");
      }

      if (parentItem.ItemTypeId != (int)WeItemType.LibraryModel && parentItem.ItemTypeId != (int)WeItemType.NamespaceModel) { 
        throw new InvalidOperationException($"Parent item with ID {request.parentItemId} is not a valid namespace or library model.");
      }

      var name = request.className;
      var nextRank = 1;
      if (string.IsNullOrEmpty(name)) {
        nextRank = await _mediator.Send(new GetNextItemRankQuery(parentItem.Id)) + 1;
        name = $"Entity{nextRank}";
      }

      var newEntityItem = await _mediator.Send(new CreateRelatedItemCommand(parentItem.Id,
          (int)WeRelationTypes.Contains, (int)WeItemType.EntityClassModel, name, "", "{}"));

      if (newEntityItem == null) { 
        throw new InvalidOperationException("Failed to create new entity item.");
      }

      await _mediator.Send(new AddRemoveEntityToDbContextCommand(newEntityItem.Id, true));

      var classFilePathProperty = newEntityItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      string parentFolderPath = parentItem.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
      var fileExtProperty = newEntityItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFileExt);
      if (classFilePathProperty != null && fileExtProperty != null) {
        var newFileExt = fileExtProperty.Value ?? ".cs";
        var newFolderName = newEntityItem.Name.UrlSafe();
        var fullPath = Path.Combine(parentFolderPath, newFolderName + newFileExt);
        if (classFilePathProperty.Value != fullPath) {
          classFilePathProperty.Value = fullPath;
          await classFilePathProperty.SaveProp(newEntityItem, _mediator);
        }
      }

      string newNamespace = parentItem.ResolveItemsNamespace("NoParentNamespace");
      var rootNamespaceProperty = newEntityItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNamespace || p.Name == Cx.ItNamespaceRoot);
      if (rootNamespaceProperty != null) {
        rootNamespaceProperty.Value = newNamespace;  // classes sit in parents namespace.
        await rootNamespaceProperty.SaveProp(newEntityItem, _mediator);
      }

      var newPkProperty = await _mediator.Send(
        new CreateRelatedItemCommand(newEntityItem.Id, (int)WeRelationTypes.Contains, (int)WeItemType.EntityPropertyModel, "Id", "", "{\"IsKey\":true}"));
      if (newPkProperty != null) {
        var isPrimaryKeyProp = newPkProperty.Properties.FirstOrDefault(p => p.Name == Cx.ItIsPrimaryKey);
        if (isPrimaryKeyProp != null) {
          isPrimaryKeyProp.Value = "true";
          await isPrimaryKeyProp.SaveProp(newPkProperty, _mediator);
        }
      }

      var newDbTableProp = newEntityItem.Properties.FirstOrDefault(p => p.Name == Cx.ItDbTableName);
      if (newDbTableProp != null) {
        string newDbTablename = "";
        if (!string.IsNullOrEmpty(request.dbTableName)) {
          newDbTablename = request.dbTableName;
        } else {
          newDbTablename = newEntityItem.Name.UrlSafe() + "s";
        }
        if (newDbTableProp.Value != newDbTablename) {
          newDbTableProp.Value = newDbTablename;
          await newDbTableProp.SaveProp(newEntityItem, _mediator);
        }
      }

      var newEntityConfigItem = await _mediator.Send(new CreateRelatedItemCommand(newEntityItem.Id,
        (int)WeRelationTypes.Contains, (int)WeItemType.EntityConfigurationModel, $"{name}Config", "", "{}"));

      if (newEntityConfigItem != null) {
        var configFilePathProperty = newEntityConfigItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
        var configExtProperty = newEntityConfigItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFileExt);
        if (configFilePathProperty != null && configExtProperty != null) {
          var newFileExt = configExtProperty.Value ?? ".cs";
          var newConfigName = newEntityConfigItem.Name.UrlSafe();
          var fullPath = Path.Combine(parentFolderPath, newConfigName + newFileExt);
          if (configFilePathProperty.Value != fullPath) {
            configFilePathProperty.Value = fullPath;
            await configFilePathProperty.SaveProp(newEntityConfigItem, _mediator);
          }
        }

        var configNamespaceProperty = newEntityConfigItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNamespace || p.Name == Cx.ItNamespaceRoot);
        if (configNamespaceProperty != null) {
          configNamespaceProperty.Value = newNamespace; // config sit in same namespace as entity.
          await configNamespaceProperty.SaveProp(newEntityConfigItem, _mediator);
        }
      }

      return await _context.GetItemDtoById(newEntityItem.Id);

    }
  }
}
