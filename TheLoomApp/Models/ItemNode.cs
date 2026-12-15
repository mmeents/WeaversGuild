using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Weavers.Core.Models;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;

namespace TheLoomApp.Models {
  public partial class ItemNode : TreeNode {
    public ItemNode() : base() { 
      this.Text = "Loading...";
      this.SelectedImageIndex = 0;
    }
    // grandchildren are delayed loading.
    public bool IsLoaded { get; set; } = false;
    public bool IsLoading { get; set; } = false;

    // relation is to parent.
    public RelationDto? Relation { get; set; } = null; 

    public ItemDto? Item { get; set; } = null;
    
  }


  public static class ItemNodeExt {

    // special case project.
    public static ItemNode ToItemNode(this ItemDto item) {
      var type = (WeItemType)item.ItemTypeId;
      var node = new ItemNode {
        Name = item.Id.ToString(),
        ImageIndex = type.ImageIndex(),
        SelectedImageIndex = type.ImageIndex(),
        Text = item.Id.ToString()+": "+item.Name,
        Item = item,
        IsLoaded = false
      };
      return node;
    }

    public static bool CanSwitchUp(this ItemNode node) {
      if (node.Parent == null) { return false; }
      var parentNode = node.Parent as ItemNode;
      if (parentNode == null) { return false; }
      var siblings = parentNode.Nodes.OfType<ItemNode>().ToList();
      var index = siblings.IndexOf(node);
      return index > 0;
    }

    // general case 
    public static ItemNode ToItemNode(this RelationDto relation, ItemDto item) {
      var type = (WeItemType)item.ItemTypeId;
      var node = new ItemNode {
        Name = item.Id.ToString(),
        ImageIndex = type.ImageIndex(),
        SelectedImageIndex = type.ImageIndex(),
        Text = item.Id.ToString()+": "+item.Name,
        Item = item,
        Relation = relation,
        IsLoaded = false,
      };
      return node;
    }

    public static ItemNode? FindAncestorOfType(this ItemNode node, WeItemType itemType) {
      var current = node.Parent as ItemNode;
      while (current != null) {
        if (current.Item?.ItemTypeId == (int)itemType)
          return current;
        current = current.Parent as ItemNode;
      }
      return null;
    }
  }

}
