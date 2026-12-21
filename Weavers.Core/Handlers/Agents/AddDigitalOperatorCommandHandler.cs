using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Agents {
  public record AddDigitalOperatorCommand(int parentItemId, string operatorName) : IMcpRequest, IRequest<ItemDto?>;
  public class AddDigitalOperatorCommandHandler {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _dbContext;
    public AddDigitalOperatorCommandHandler(IMediator mediator, FabricDbContext dbContext) {
      _mediator = mediator;
      _dbContext = dbContext;
    }

    public async Task<ItemDto?> Handle(AddDigitalOperatorCommand request, CancellationToken cancellationToken) {
      var parentItem = await _dbContext.GetItemDtoById(request.parentItemId);
      if (parentItem == null) throw new InvalidOperationException($"Parent item with ID {request.parentItemId} not found.");
      if (parentItem.ItemTypeId != (int)WeItemType.DigitalOperatorPoolModel) throw new InvalidOperationException($"Parent item with ID {request.parentItemId} is not a valid folder parent.");

      var newItem = await _mediator.Send(
        new CreateRelatedItemCommand(parentItem.Id, (int)WeRelationTypes.Contains, (int)WeItemType.DigitalOperatorModel, request.operatorName, "", "{}"));
      if (newItem == null) throw new InvalidOperationException("Failed to create new digital operator item.");

      var itsFilePathProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
      if (itsFilePathProp != null && string.IsNullOrEmpty(itsFilePathProp.Value)) {
        string parentFolderPath = parentItem.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var fullPath = Path.Combine(parentFolderPath, newItem.Name.UrlSafe() + ".json");
        itsFilePathProp.Value = fullPath;
        await itsFilePathProp.SaveProp(newItem, _mediator);
      }

      return newItem;
    }




  }
}
