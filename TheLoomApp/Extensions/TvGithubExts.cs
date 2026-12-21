using MediatR;
using TheLoomApp.Models;
using Weavers.Core.Enums;
using Weavers.Core.Handlers.Repos;

namespace TheLoomApp.Extensions {
  public static class TvGithubExts {

    public static async Task AddGithubToken(this TreeView _tv, IMediator mediator, string name) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || item.ItemTypeId != (int)WeItemType.CredentialStoreModel) {
        throw new InvalidOperationException("Invalid node selected for adding GitHub token.");
      }
      var newSubItem = await mediator.Send(new AddGithubTokenCommand(item.Id, name));
      if (newSubItem == null) {        
        throw new Exception("Failed to add new GitHub token.");        
      }
      await _tv.AddNewItem(newSubItem);
    }

    public static async Task AddGithubRepo(this TreeView _tv, IMediator mediator, string name, int? credItemId = null, string? remoteUrl = null) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null
        || (item.ItemTypeId != (int)WeItemType.ProjectFolderModel) && (item.ItemTypeId != (int)WeItemType.RelativeFolderModel)) {
        throw new InvalidOperationException("Invalid node selected for adding GitHub repository.");
      }
      var newSubItem = await mediator.Send(new AddGithubRepoCommand(item.Id, name, credItemId ?? 0, remoteUrl ?? ""));
      if (newSubItem == null) { 
        throw new Exception("Failed to add new GitHub repository.");
      }
      await _tv.AddNewItem(newSubItem);
    }

  }
}
