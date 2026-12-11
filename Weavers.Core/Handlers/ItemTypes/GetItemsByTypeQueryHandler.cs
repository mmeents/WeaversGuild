using System;
using MediatR;
using Weavers.Core.Models;
using Weavers.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Weavers.Core.Extensions;
using System.Security.Permissions;
using Weavers.Core.Handlers.Pipeline;


namespace Weavers.Core.Handlers.ItemTypes {


  public record GetItemsByItemTypeQuery(
    int ItemTypeId, 
    int? propertyItemId = null
  ) : IMcpRequest, IRequest<List<ItemLookup>>;  

  public class GetItemsByTypeQueryHandler : IRequestHandler<GetItemsByItemTypeQuery, List<ItemLookup>> {
    private readonly FabricDbContext _context;
    public GetItemsByTypeQueryHandler(FabricDbContext context) {
      _context = context;
    }

    public async Task<List<ItemLookup>> Handle(GetItemsByItemTypeQuery request, CancellationToken cancellationToken) {
      var rt = (WeItemType)request.ItemTypeId;
      var lookuptypes = WeItemTypeExtensions.GetLookupTypes();
      if (rt == WeItemType.ActiveItemTypes) {
        var activeTypes = await _context.Items
       .Join(_context.ItemTypes, i => i.ItemTypeId, it => it.Id,
         (i, it) => new ItemLookup(i.ItemTypeId, it.Name, it.Name))
       .Distinct()
       .ToListAsync(cancellationToken);
        return activeTypes;
      } else if (rt == WeItemType.LoomMcpCommands){ 
        var items = await _context.CommandDefs
          .OrderBy(c => c.Group).ThenBy(c => c.Code)
          .Select(c => new ItemLookup(c.Id, c.Code, c.Description))
          .ToListAsync(cancellationToken);
        return items;
      } else if (lookuptypes.Contains(rt)) {  // regular lookup types are those that have child item types, so we return the child items as lookups
        var items = await _context.ItemTypes
          .Where(i => i.ParentTypeId == request.ItemTypeId).OrderBy(i => i.Name)
          .Select(i => new ItemLookup(i.Id, i.Description, i.Description))
          .ToListAsync(cancellationToken);
        return items;
      } else if (request.ItemTypeId.IsCSharpLookupType()) {
        switch (rt) {
          case WeItemType.CSharpClassType:  // for class lookups, we want to return both class and entity class models
            var items = await _context.Items
              .Where(i => i.ItemTypeId == (int)WeItemType.ClassModel || i.ItemTypeId == (int)WeItemType.EntityClassModel)
              .Select(i => new ItemLookup(i.Id, i.Name, i.Name))
              .ToListAsync(cancellationToken);
            return items;            
          case WeItemType.CSharpRecordType:
            var items2 = await _context.Items
              .Where(i => i.ItemTypeId == (int)WeItemType.RecordModel)
              .Select(i => new ItemLookup(i.Id, i.Name, i.Name))
              .ToListAsync(cancellationToken);
            return items2;            
          case WeItemType.CSharpStructType:
            var items3 = await _context.Items
              .Where(i => i.ItemTypeId == (int)WeItemType.StructModel)
              .Select(i => new ItemLookup(i.Id, i.Name, i.Name))
              .ToListAsync(cancellationToken);
            return items3;            
        }
        return new List<ItemLookup>();
      } else { 
        if (rt >= WeItemType.OrganizationModel) {

          if (rt == WeItemType.GithubRepoBranchModel) {
            if (request.propertyItemId.HasValue) {
              var items = await _context.Relations
                .Where(r => r.ItemId == request.propertyItemId.Value && r.RelatedItem != null && r.RelatedItemId.HasValue
                  && r.RelatedItem.ItemTypeId == (int)WeItemType.GithubRepoBranchModel)
                .Select(i => new ItemLookup(i.RelatedItemId!.Value, i.RelatedItem!.Name, i.RelatedItem.Name))
                .ToListAsync(cancellationToken);
              return items;
            } else {
              var items = await _context.Items
                .Where(i => i.ItemTypeId == (int)WeItemType.GithubRepoBranchModel)
                .Select(i => new ItemLookup(i.Id, i.Name, i.Name))
                .ToListAsync(cancellationToken);
              return items;
            }

          } else if (rt == WeItemType.ClassModel) {
            var items = await _context.Items
              .Where(i => i.ItemTypeId == (int)WeItemType.ClassModel || i.ItemTypeId == (int)WeItemType.EntityClassModel)
              .Select(i => new ItemLookup(i.Id, i.Name, i.Description))
              .ToListAsync(cancellationToken);
            return items;
          } else if (rt == WeItemType.DeskModel) {
            var items = await _context.Items
              .Where(i => i.ItemTypeId == (int)WeItemType.DeskModel || i.ItemTypeId == (int)WeItemType.DeskLogModel)
              .OrderBy(i => i.Name)
              .Select(i => new ItemLookup(i.Id, i.Name, i.Description))
              .ToListAsync(cancellationToken);
            return items;
          } else if (rt == WeItemType.PresenceLmStudioGatewayModel || rt == WeItemType.PresenceClaudeGatewayModel || rt == WeItemType.PresenceTheLoomAppGatewayModel || rt == WeItemType.PresenceGrokGatewayModel) {
            var items = await _context.Items
              .Where(i => i.ItemTypeId == (int)WeItemType.PresenceLmStudioGatewayModel 
                || i.ItemTypeId == (int)WeItemType.PresenceClaudeGatewayModel
                || i.ItemTypeId == (int)WeItemType.PresenceGrokGatewayModel
                || i.ItemTypeId == (int)WeItemType.PresenceTheLoomAppGatewayModel)
              .OrderBy(i => i.Name)
              .Select(i => new ItemLookup(i.Id, i.Name, i.Description))
              .ToListAsync(cancellationToken);
            return items;

          } else if (rt == WeItemType.PresModelLmStudioModel || rt == WeItemType.PresModelClaudeModel || rt == WeItemType.PresModelGrokModel) {

            var items = await _context.Items
              .Where(i => i.ItemTypeId == (int)WeItemType.PresModelLmStudioModel 
                || i.ItemTypeId == (int)WeItemType.PresModelClaudeModel
                || i.ItemTypeId == (int)WeItemType.PresModelGrokModel
                || i.ItemTypeId == (int)WeItemType.PresModelHumanModel)
              .OrderBy(i => i.Name)
              .Select(i => new ItemLookup(i.Id, i.Name, i.Description))
              .ToListAsync(cancellationToken);
            return items;

          } else {
            var items = await _context.Items
              .Where(i => i.ItemTypeId == request.ItemTypeId)
              .OrderBy(i => i.Name)
              .Select(i => new ItemLookup(i.Id, i.Name, i.Description))
              .ToListAsync(cancellationToken);
            return items;
          }
        }  
        
        else return new List<ItemLookup>();
      }
    }
  }
}
