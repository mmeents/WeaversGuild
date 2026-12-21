using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheLoomApp.Models;
using Weavers.Core.Enums;
using Weavers.Core.Service;
using Weavers.Core.Handlers.Agents;

namespace TheLoomApp.Extensions {
  public static class TvWorkgroupExts {
    public static async Task AddOrgWorkGroup(this TreeView _tv, IMediator mediator, string name) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null ||
        (item.ItemTypeId != (int)WeItemType.OrganizationModel) 
        && (item.ItemTypeId != (int)WeItemType.ProjectFolderModel)
        && (item.ItemTypeId != (int)WeItemType.RelativeFolderModel)
        && (item.ItemTypeId != (int)WeItemType.WorkGroupModel)) {        
        throw new InvalidOperationException("Invalid item type for adding an organization workgroup.");
      }
      var newSubItem = await mediator.Send(new AddWorkGroupCommand(item.Id, name));
      if (newSubItem == null) { 
        throw new Exception("Failed to add new organization workgroup.");
      }
      await _tv.AddNewItem(newSubItem);
    }

    public static async Task AddOrgDeskRole(this TreeView _tv, IMediator mediator, string name) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || item.ItemTypeId != (int)WeItemType.OrgDeskRolesModel) { return; }
      var newSubItem = await mediator.Send(new AddOrgDeskRoleCommand(item.Id, name));
      if (newSubItem == null) { return; }
      await _tv.AddNewItem(newSubItem);
    }

    public static async Task AddDesk(this TreeView _tv, IMediator mediator, string name) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || item.ItemTypeId != (int)WeItemType.WorkGroupModel) { return; }
      var newSubItem = await mediator.Send(new AddOrgDeskRoleCommand(item.Id, name));
      if (newSubItem == null) { return; }
      await _tv.AddNewItem(newSubItem);
    }
    public static async Task AddDeskTodo(this TreeView _tv, IMediator mediator, string? name, int? refId = null, string? promptTemplate = null) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || item.ItemTypeId != (int)WeItemType.DeskModel) { return; }
      var newSubItem = await mediator.Send(new AddDeskTodoCommand(item.Id, name ?? "", refId ?? 0, promptTemplate ?? ""));
      if (newSubItem == null) { return; }
      await _tv.AddNewItem(newSubItem);
    }

    public static async Task AddDigitalOperator(this TreeView _tv, IMediator mediator, string name) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null || item.ItemTypeId != (int)WeItemType.DigitalOperatorPoolModel) { return; }
      var newSubItem = await mediator.Send(new AddDigitalOperatorCommand(item.Id, name));
      if (newSubItem == null) { return; }
      await _tv.AddNewItem(newSubItem);
    }
  }
}
