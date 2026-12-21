using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Entities;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.ItemTypes;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Repos {

  public record AddGithubRepoCommand(int parentId, string name, int credItemId, string repoUrl) : IMcpRequest, IRequest<ItemDto>;

  public class AddGithubRepoCommandHandler : IRequestHandler<AddGithubRepoCommand, ItemDto> {
    private IMediator _mediator;
    public AddGithubRepoCommandHandler(IMediator mediator) {
      _mediator = mediator;
    }

    int verifiedCredId = 0;
    public async Task<ItemDto> Handle(AddGithubRepoCommand request, CancellationToken cancellationToken) {

      var item = await _mediator.Send(new GetItemByIdQuery(request.parentId));
      if (item == null) throw new InvalidOperationException($"Item with ID {request.parentId} not found.");
      if (!item.ItemTypeId.IsFolderType()) throw new InvalidOperationException($"Item with ID {request.parentId} is not a folder type.");

      if (request.credItemId != 0) {
        var creds = await _mediator.Send(new GetItemByIdQuery(request.credItemId));
        if (creds == null) {
          throw new InvalidOperationException($"Credential item with ID {request.credItemId} not found.");
        }
        if (creds.ItemTypeId != (int)WeItemType.GitHubCredentialModel) {
          throw new InvalidOperationException($"Item with ID {request.credItemId} is not a GitHub credential item.");
        }
        verifiedCredId = request.credItemId;
      }

      var newItem = await _mediator.Send(
        new CreateRelatedItemCommand(request.parentId, (int)WeRelationTypes.Contains,
          (int)WeItemType.GithubRepoModel, request.name ?? ".git", "", "{}"));

      if (newItem == null) {
        throw new InvalidOperationException("Failed to create new GitHub repository item.");
      }

      var itsFilePathProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRelativeFolder);
      if (itsFilePathProp != null && string.IsNullOrEmpty(itsFilePathProp.Value)) {
        string parentFolderPath = newItem.ResolveParentFolderPath(WeaverExt.AppProjectsPath);
        var fullPath = Path.Combine(parentFolderPath, ".git" + Path.DirectorySeparatorChar);
        itsFilePathProp.Value = fullPath;
        await itsFilePathProp.SaveProp(newItem, _mediator);
      }

      if (verifiedCredId != 0) {
        var credIdProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItGithubCreds);
        if (credIdProp != null) {
          credIdProp.Value = verifiedCredId.ToString();
          await credIdProp.SaveProp(newItem, _mediator);
        }
      }

      if (!string.IsNullOrEmpty(request.repoUrl)) {
        var repoUrlProp = newItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRepoUrl);
        if (repoUrlProp != null) {
          repoUrlProp.Value = request.repoUrl;
          await repoUrlProp.SaveProp(newItem, _mediator);
        }
      }
      
      return newItem;

    }
  }
}
