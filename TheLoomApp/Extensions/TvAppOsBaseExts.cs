using MediatR;
using System.Xml.Linq;
using TheLoomApp.Models;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Chess;
using Weavers.Core.Handlers.Cache;
using Weavers.Core.Handlers.Testing;
using Weavers.Core.Handlers.FileSystem;
using Weavers.Core.Models;
using Weavers.Core.Service;
using Weavers.Core.Handlers.Pattern;

namespace TheLoomApp.Extensions {
  public static class TvAppOsBaseExts {

    public static async Task DuplicateItem(this TreeView _tv, IMediator _mediator) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null) { 
        throw new InvalidOperationException("Invalid item type for duplicating an item.");
      }
      var newSubItem = await _mediator.Send(new DuplicateItemCommand(item.Id));
      if (newSubItem == null) { 
        throw new Exception("Failed to duplicate item.");
      }
      _tv.SelectedNode = _selectedNode.Parent;
      _selectedNode = _selectedNode.Parent as ItemNode;
      await _tv.AddNewItem(newSubItem);
    }
      

    public static async Task AddOrgFolder(this TreeView _tv, IMediator _mediator, string name) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || !item.IsValidFolderParent()) { 
        throw new InvalidOperationException("Invalid item type for adding an organization folder.");
      }
      var newSubItem = await _mediator.Send(new AddOrgFolderCommand(item.Id, name));
      if (newSubItem == null) { 
        throw new Exception("Failed to add new organization folder.");
      }
      await _tv.AddNewItem(newSubItem);
    }

    public static async Task AddOrgFile(this TreeView _tv, IMediator _mediator, string name, string content = null) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || !item.IsValidFolderParent()) { 
        throw new InvalidOperationException("Invalid item type for adding an organization file.");
      }
      var newSubItem = await _mediator.Send(new AddOrgFileCommand(item.Id, name, content));
      if (newSubItem == null) { 
        throw new Exception("Failed to add new organization file.");
      }
      await _tv.AddNewItem(newSubItem);
    }    

    public static async Task AddProjectRoot(this TreeView _tv, IMediator mediator, string name, string defaultFolder) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (item == null || item.ItemTypeId != (int)WeItemType.OrganizationModel) { 
        throw new InvalidOperationException("Invalid item type for adding a project root.");
      }
      var newItem = await mediator.Send(new AddProjectRootCommand(name, defaultFolder));
      if (newItem == null) { 
        throw new Exception("Failed to add new project root.");
      }
      await _tv.AddNewItem(newItem);
    }

    public static async Task AddSubFolder(this TreeView _tv, IMediator mediator, string name) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || !item.IsValidFolderParent()) { 
        throw new InvalidOperationException("Invalid item type for adding a sub folder.");
      }
      var newSubItem = await mediator.Send(new AddSubFolderCommand(item.Id, name));
      if (newSubItem == null) { 
        throw new Exception("Failed to add new sub folder.");
      }
      await _tv.AddNewItem(newSubItem);      
    }

    public static async Task AddSolution(this TreeView _tv, IMediator mediator, string name) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || !item.IsValidFolderParent()) { 
        throw new InvalidOperationException("Invalid item type for adding a solution.");
      }
      var newSubItem = await mediator.Send(new AddSolutionCommand(item.Id, name));

      if (newSubItem == null) { 
        throw new Exception("Failed to add new solution.");
      }
      await _tv.AddNewItem(newSubItem);
      
    }

    public static async Task AddSolutionImport(this TreeView _tv, IMediator mediator) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || item.ItemTypeId != (int)WeItemType.SolutionModel) { 
        throw new InvalidOperationException("Invalid item type for adding a solution import.");
      }
      var newSubItem = await mediator.Send(new AddSolutionCommand(item.Id, (string?)null));
      if (newSubItem == null) { 
        throw new Exception("Failed to add new solution import.");
      }
      await _tv.AddNewItem(newSubItem);      
    }

    public static async Task AddTestSuite(this TreeView _tv, IMediator mediator, string name, string filePath) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || !item.IsValidFolderParent()) {
        throw new InvalidOperationException("Invalid item type for adding a test suite.");
      }
      var newSubItem = await mediator.Send(new AddTestSuiteCommand(item.Id, name, filePath, "", 30));
      if (newSubItem == null) {
        throw new Exception("Failed to add new test suite.");
      }
      await _tv.AddNewItem(newSubItem);
    }

    public static async Task RunTestSuite(this TreeView _tv, IMediator mediator) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || item.ItemTypeId != (int)WeItemType.TestSuiteModel) {
        throw new InvalidOperationException("Invalid item type for running a test suite.");
      }
      var newSubItem = await mediator.Send(new RunTestSuiteCommand(item.Id));
      if (newSubItem == null) {
        throw new Exception("Failed to run test suite.");
      }
      await _tv.AddNewItem(newSubItem);
    }


    public static async Task AddMdFile(this TreeView _tv, IMediator mediator, string name, string content ) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || !item.IsValidFolderParent()) { 
        throw new InvalidOperationException("Invalid item type for adding a markdown file.");
      }
      var newSubItem = await mediator.Send(new AddMdFileCommand(item.Id, name, content));
      if (newSubItem == null) { 
        throw new Exception("Failed to add new markdown file.");
      }
      await _tv.AddNewItem(newSubItem);      
    }

    public static async Task AddHtmlFile(this TreeView _tv, IMediator mediator, string name, string content) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || !item.IsValidFolderParent()) { 
        throw new InvalidOperationException("Invalid item type for adding an HTML file.");
      }
      var newSubItem = await mediator.Send(new AddHtmlFileCommand(item.Id, name, content));
      if (newSubItem == null) { 
        throw new Exception("Failed to add new HTML file.");
      }
      await _tv.AddNewItem(newSubItem);
    }
    public static async Task AddConfigFile(this TreeView _tv, IMediator mediator, string name, string content ) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || !item.IsValidFolderParent()) { 
        throw new InvalidOperationException("Invalid item type for adding a config file.");
      }
      var newSubItem = await mediator.Send(new AddConfigFileCommand(item.Id, name, content));
      if (newSubItem == null) { 
        throw new Exception("Failed to add new config file.");
      }
      await _tv.AddNewItem(newSubItem);
    }
    
    public static void ReExpandSelectNode(this TreeView _tv, int itemId) {
      if (_tv.SelectedNode == null) { 
        throw new InvalidOperationException("No node is currently selected in the TreeView.");
      }      
      ItemNode? selectedNode = _tv.SelectedNode as ItemNode;
      if (selectedNode == null) { 
        throw new InvalidOperationException("Selected node is not of type ItemNode.");
      }
      if (selectedNode.IsExpanded) {
        selectedNode.Collapse();
      }
      selectedNode?.Expand();
      if (selectedNode != null) {
        foreach (ItemNode child in selectedNode.Nodes) {
          if (child.Item != null && child.Item.Id == itemId) {
            _tv.SelectedNode = child;
            break;
          }
        }
      }
    }


    public static async Task AddNewItem(this TreeView _tv, ItemDto item) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      if (item == null || _selectedNode == null) { 
        throw new ArgumentNullException("Item or selected node is null.");
      }
      var selectedNodeId = _selectedNode.Item?.Id ?? 0;
      var newParentRelation = item.IncomingRelations.FirstOrDefault(r => r.RelatedItemId == item.Id);
      if (newParentRelation == null) { 
        throw new Exception("Failed to find parent relation for the new item.");
      }
      var newNode = newParentRelation.ToItemNode(item);
      if (item.Relations.Count > 0) {
        newNode.Nodes.Add(new ItemNode());
      }
      var idx = _selectedNode.Nodes.Add(newNode);
      if (_selectedNode.Nodes.Count > 0 && idx >= 0 && idx < _selectedNode.Nodes.Count) {
        _tv.SelectedNode = _selectedNode.Nodes[idx];        
      }
      
      int[] itemIds = new int[] { item.Id, selectedNodeId };
      await RemoveTool.RemoveItemsFromCache(itemIds);
    }


// below is end of namespace and end of class leave it.
  }
}
