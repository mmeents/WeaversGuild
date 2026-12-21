using MediatR;
using Microsoft.EntityFrameworkCore;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.DepItems;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Service;

namespace Weavers.Core.Handlers.Items {
  public record DeleteItemCommand(int Id) : IMcpRequest, IRequest<bool>;

  public class DeleteItemCommandHandler : IRequestHandler<DeleteItemCommand, bool> {
    private readonly FabricDbContext _context;
    private readonly IMediator _mediator;
    private readonly ISessionItemCacheService _sessionCache;
    public DeleteItemCommandHandler(FabricDbContext context, IMediator mediator, ISessionItemCacheService sessionCache) {
      _context = context;
      _mediator = mediator;
      _sessionCache = sessionCache;
    }

    public async Task<bool> Handle(DeleteItemCommand request, CancellationToken cancellationToken) {

      _sessionCache.RemoveCacheItem(request.Id);
      var item = await _context.Items
        .Include(i => i.Relations)
        .Include(i => i.IncomingRelations)
        .Include(i => i.Properties)
        .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken)
        ?? throw new KeyNotFoundException("Item not found");

      var propItemDto = await _context.GetItemDtoById(request.Id, cancellationToken);
      if (propItemDto == null) return false;

      if (propItemDto.ItemTypeId == (int)WeItemType.EntityClassModel) {
        var libraryItem = await _mediator.Send(new GetLibraryRelativeCommand(item.Id), cancellationToken);
        if (libraryItem != null) {
          await _mediator.Send(new AddRemoveEntityToDbContextCommand(item.Id, false), cancellationToken);
        }
      } else if (propItemDto.ItemTypeId == (int)WeItemType.EntityPropertyModel) {
        var propParentClassId = propItemDto.IncomingRelations.FirstOrDefault(r => r.ItemId != propItemDto.Id)?.ItemId;
        if (propParentClassId != null) {
          var entityItem = await _context.GetItemDtoById(propParentClassId.Value, cancellationToken);

          if (entityItem != null) {
            var entityConfigRelation = entityItem.Relations.Where(r => r.RelatedItemTypeId == (int)WeItemType.EntityConfigurationModel).FirstOrDefault();
            if (entityConfigRelation == null) { return false; }
            var entityConfigRelationId = entityConfigRelation.RelatedItemId;
            if (entityConfigRelationId == null) { return false; }
            var entityConfigItem = await _context.GetItemDtoById(entityConfigRelationId.Value, cancellationToken);
            if (entityConfigItem == null) { return false; }

            var navItem = propItemDto.Relations.Where(r => r.RelatedItemTypeId == (int)WeItemType.EntityNavigationModel).FirstOrDefault();
            if (navItem != null && navItem.RelatedItemId.HasValue) {
              await _mediator.Send(new DeleteItemCommand(navItem.RelatedItemId.Value), cancellationToken);
            }
          }
        }

      } else if (propItemDto.ItemTypeId == (int)WeItemType.EntityNavigationModel) {

        var entityPropParentId = propItemDto.IncomingRelations.FirstOrDefault(r => r.ItemId != propItemDto.Id)?.ItemId;
        if (entityPropParentId == null) { return false; }
        var entityClass = await _context.GetItemDtoById(entityPropParentId.Value, cancellationToken);
        var remoteEntityPropId = propItemDto.Properties.FirstOrDefault(p => p.Name == Cx.ItPropertyClassType)?.Value.AsInt32();
        if (remoteEntityPropId.HasValue && remoteEntityPropId.Value > 0 && entityClass != null) {
          var remoteEntityPropItem = await _context.GetItemDtoById(remoteEntityPropId.Value, cancellationToken);
          if (remoteEntityPropItem != null) {
            var remoteClassId = remoteEntityPropItem.IncomingRelations.FirstOrDefault(r => r.ItemId != remoteEntityPropId.Value)?.ItemId;
            if (remoteClassId != null && remoteClassId.Value > 0) {
              var cmd3 = new AddRemoveEntityInboundNavCommand(remoteClassId.Value, propItemDto.Id, entityClass.Id, false);
              await _mediator.Send(cmd3, cancellationToken);
            }

          }
        }

      } else if (propItemDto.ItemTypeId == (int)WeItemType.AssetArchiveModel) {
        // drop from archiveAsset
        _context.ArchiveAssets.RemoveRange(_context.ArchiveAssets.Where(a => a.ArchiveId == request.Id));

      } else if (propItemDto.ItemTypeId == (int)WeItemType.ReplicaPolicyModel 
        || propItemDto.ItemTypeId == (int)WeItemType.OffloadPolicyModel) {
        // drop plans and commands for this policy
        var planIds = await _context.AssetPlans
          .Where(p => p.PolicyItemId == propItemDto.Id)
          .Select(p => p.Id)
          .ToListAsync(cancellationToken);
        _context.AssetCommands.RemoveRange(_context.AssetCommands.Where(c => planIds.Contains(c.AssetPlanId)));
        _context.AssetPlans.RemoveRange(_context.AssetPlans.Where(p => planIds.Contains(p.Id)));
      }

      // Remove inbound relations (link to parent)
      _context.Relations.RemoveRange(item.IncomingRelations);

      // Walk outbound relations, cascade delete orphaned targets
      foreach (var relation in item.Relations.ToList()) {
        _context.Relations.Remove(relation);
        if (relation.RelatedItemId.HasValue)
          await CascadeIfOrphan(relation.RelatedItemId.Value, cancellationToken);
      }

      // Export snapshots: both FKs to Items are Restrict, so clear them before the item goes.
      _context.BuildFiles.RemoveRange(_context.BuildFiles.Where(bf => bf.ItemId == item.Id));

      // Libraries and the organization also own Builds; their BuildFiles cascade from Build.
      _context.Builds.RemoveRange(_context.Builds.Where(b => b.LibraryItemId == item.Id));

      _context.ItemProperties.RemoveRange(item.Properties);
      _context.Items.Remove(item);
      await _context.SaveChangesAsync(cancellationToken);
      return true;
    }

    private async Task CascadeIfOrphan(int itemId, CancellationToken ct) {
      _sessionCache.RemoveCacheItem(itemId);
      var related = await _context.Items
          .Include(i => i.Relations)
          .Include(i => i.IncomingRelations)
          .FirstOrDefaultAsync(i => i.Id == itemId, ct);
      if (related == null) return;

      var remainingIncoming = related.IncomingRelations
        .Count(r => _context.Entry(r).State != EntityState.Deleted && r.ItemId != itemId);

      if (remainingIncoming == 0) {
        await _mediator.Send(new DeleteItemCommand(related.Id), ct);
      }
    }


  }

}
