using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheLoomApp.Models;
using Weavers.Core.Models;

namespace TheLoomApp.Components {

  /// <summary>
  /// One child in a tree level: the edge from its parent (null at the root), the item,
  /// and whether it has any children that pass the current filters.
  /// </summary>
  public sealed record ChildRow(RelationDto? Relation, ItemDto Item, bool HasChildren);

  /// <summary>
  /// Keeps a TreeView of ItemNodes in step with the data without ever clearing it.
  ///
  /// Each level is reconciled by key: stale nodes are dropped first, survivors are updated in place
  /// (and moved only if their position changed), new ones are inserted. Because surviving nodes are
  /// never destroyed, expansion, selection and scroll position carry through a refresh.
  ///
  /// Node keys are paths of item ids ("r12/40/77"), so the same item reached through two parents
  /// gets two distinct nodes. Only levels that have been loaded (expanded at least once) are
  /// refreshed; the rest keep their "Loading..." placeholder until first expanded.
  /// </summary>
  public sealed class ItemTreeSync {
    private readonly TreeView _tv;
    private readonly Func<bool, Task<ChildRow?>> _loadRoot;
    private readonly Func<int, bool, Task<IReadOnlyList<ChildRow>>> _loadChildren;
    private readonly Dictionary<int, List<ItemNode>> _byItem = new();
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly List<(ItemNode Node, ChildRow Row)> _selectedRefreshes = new();
    private ItemNode? _applySelected;
    private int _reconcileDepth;

    /// <param name="loadRoot">(fresh) → the root row. fresh = bypass the session cache.</param>
    /// <param name="loadChildren">(parentItemId, fresh) → that parent's visible children, in display order.</param>
    public ItemTreeSync(TreeView tv,
                        Func<bool, Task<ChildRow?>> loadRoot,
                        Func<int, bool, Task<IReadOnlyList<ChildRow>>> loadChildren) {
      _tv = tv;
      _loadRoot = loadRoot;
      _loadChildren = loadChildren;
    }

    /// <summary>True while this class is changing the tree. Selection handlers should ignore events then.</summary>
    public bool IsReconciling => _reconcileDepth > 0;

    /// <summary>
    /// The selected node's item came back as a different instance. The form decides:
    /// take it (AcceptFresh, then rebind) or hold it because of unsaved edits.
    /// The node's text, image and relation are already updated; node.Item is not.
    /// </summary>
    public event Action<ItemNode, ChildRow>? SelectedItemRefreshed;

    /// <summary>The selected node was removed. Argument: the nearest surviving ancestor, now selected (or null).</summary>
    public event Action<ItemNode?>? SelectedNodeReplaced;

    public event Action<Exception>? Error;

    #region Public operations

    /// <summary>First load: root row, then expand the root.</summary>
    public async Task InitializeAsync() {
      await RefreshAsync(fresh: false);
      if (_tv.Nodes.Count > 0 && _tv.Nodes[0] is ItemNode root) await ExpandAsync(root);
    }

    /// <summary>Full refresh: re-fetch every loaded level, then reconcile them all in one update block.</summary>
    public async Task RefreshAsync(bool fresh = true) {
      await _gate.WaitAsync();
      try {
        var loaded = new List<ItemNode>();
        CollectLoaded(_tv.Nodes, loaded);

        // Data phase: all awaits happen here, before the tree is touched.
        var rootRow = await _loadRoot(fresh);
        var levels = new Dictionary<string, IReadOnlyList<ChildRow>>();
        foreach (var node in loaded) levels[node.Name] = await _loadChildren(node.Item!.Id, fresh);

        // Apply phase: synchronous, inside BeginUpdate.
        Apply(() => {
          Reconcile(_tv.Nodes, null, rootRow == null ? Array.Empty<ChildRow>() : new[] { rootRow });
          ApplyLevels(_tv.Nodes, levels);
        });
      } catch (Exception ex) {
        Error?.Invoke(ex);
      } finally {
        _gate.Release();
      }
    }

    /// <summary>
    /// Targeted refresh for one item: reloads the level each of its occurrences sits in
    /// (fresh row, text, relation) plus its own children where already loaded.
    /// </summary>
    public async Task RefreshItemAsync(int itemId) {
      var occurrences = NodesForItem(itemId);
      if (occurrences.Count == 0) return;
      var owners = new List<ItemNode?>();
      foreach (var n in occurrences) {
        var parent = n.Parent as ItemNode;
        if (!owners.Contains(parent)) owners.Add(parent);
        if (n.IsLoaded && !owners.Contains(n)) owners.Add(n);
      }
      // Parents before children, so a removed child's own level is skipped rather than applied to a detached node.
      await RefreshLevelsAsync(owners.OrderBy(o => o?.Level ?? -1).ToList());
    }

    /// <summary>Refresh the node's item and its children from the database, then make sure it is expanded.</summary>
    public async Task ReloadAsync(ItemNode? node) {
      if (node?.Item == null) return;
      await RefreshItemAsync(node.Item.Id);
      if (node.TreeView == null) return;
      if (node.IsLoaded) node.Expand();
      else await ExpandAsync(node, fresh: true);
    }

    /// <summary>Load children if needed, then expand. Safe to call repeatedly; one load per node at a time.</summary>
    public async Task ExpandAsync(ItemNode node, bool fresh = false) {
      if (node.Item == null || node.TreeView == null) return;
      if (node.IsLoaded && !fresh) { node.Expand(); return; }
      if (node.IsLoading) return;
      node.IsLoading = true;
      try {
        var rows = await _loadChildren(node.Item.Id, fresh);
        if (node.TreeView == null) return;   // removed while we were loading
        Apply(() => {
          Reconcile(node.Nodes, node, rows);
          node.IsLoaded = true;
        });
        node.Expand();                        // BeforeExpand sees IsLoaded and lets it through
      } catch (Exception ex) {
        Error?.Invoke(ex);
      } finally {
        node.IsLoading = false;
      }
    }

    /// <summary>Wire to TreeView.BeforeExpand. Loaded nodes expand normally; unloaded ones load first.</summary>
    public void OnBeforeExpand(TreeViewCancelEventArgs e) {
      if (IsReconciling) return;
      if (e.Node is not ItemNode node || node.Item == null || node.IsLoaded) return;
      e.Cancel = true;
      _ = ExpandAsync(node);                  // ExpandAsync catches its own exceptions
    }

    /// <summary>Remove every occurrence of an item (archive/delete). Selection falls back to the nearest surviving parent.</summary>
    public void RemoveItem(int itemId) {
      var nodes = NodesForItem(itemId);
      if (nodes.Count == 0) return;
      Apply(() => {
        foreach (var n in nodes) {
          if (n.TreeView == null) continue;
          UnindexTree(n);
          n.Remove();
        }
      });
    }

    /// <summary>Take a refreshed row for a node: relation, visuals and the item instance.</summary>
    public void AcceptFresh(ItemNode node, ChildRow row) {
      node.Relation = row.Relation;
      ApplyVisual(node, row);
      node.Item = row.Item;
    }

    public IReadOnlyList<ItemNode> NodesForItem(int itemId) {
      if (!_byItem.TryGetValue(itemId, out var list)) return Array.Empty<ItemNode>();
      return list.Where(n => n.TreeView != null).ToList();
    }

    public ItemNode? FindChild(ItemNode parent, int childItemId) =>
      parent.Nodes.OfType<ItemNode>().FirstOrDefault(n => n.Item?.Id == childItemId);

    #endregion

    #region Reconcile

    private async Task RefreshLevelsAsync(IReadOnlyList<ItemNode?> owners) {
      await _gate.WaitAsync();
      try {
        var batch = new List<(ItemNode? Owner, IReadOnlyList<ChildRow> Rows)>();
        foreach (var owner in owners) {
          if (owner == null) {
            var root = await _loadRoot(true);
            batch.Add((null, root == null ? Array.Empty<ChildRow>() : new[] { root }));
          } else if (owner.Item != null && owner.TreeView != null) {
            batch.Add((owner, await _loadChildren(owner.Item.Id, true)));
          }
        }
        Apply(() => {
          foreach (var (owner, rows) in batch) {
            if (owner == null) {
              Reconcile(_tv.Nodes, null, rows);
            } else if (owner.TreeView != null) {
              Reconcile(owner.Nodes, owner, rows);
              owner.IsLoaded = true;
            }
          }
        });
      } catch (Exception ex) {
        Error?.Invoke(ex);
      } finally {
        _gate.Release();
      }
    }

    /// <summary>
    /// Wraps a batch of tree changes: BeginUpdate/EndUpdate, events suppressed, then selection
    /// and scroll position repaired, then the selection events raised once, outside the batch.
    /// </summary>
    private void Apply(Action change) {
      var selected = _tv.SelectedNode as ItemNode;
      var ancestors = new List<ItemNode>();
      for (var p = selected?.Parent as ItemNode; p != null; p = p.Parent as ItemNode) ancestors.Add(p);
      var top = _tv.TopNode;

      _applySelected = selected;
      _selectedRefreshes.Clear();
      _reconcileDepth++;
      var lost = false;
      ItemNode? replacement = null;
      try {
        _tv.BeginUpdate();
        try {
          change();
        } finally {
          _tv.EndUpdate();
        }

        if (selected != null) {
          if (selected.TreeView == null) {
            lost = true;
            replacement = ancestors.FirstOrDefault(a => a.TreeView != null);
            _tv.SelectedNode = replacement;
          } else if (!ReferenceEquals(_tv.SelectedNode, selected)) {
            _tv.SelectedNode = selected;       // a move can knock the selection off
          }
        }
        if (top != null && top.TreeView != null) _tv.TopNode = top;
      } finally {
        _reconcileDepth--;
        _applySelected = null;
      }

      if (lost) {
        SelectedNodeReplaced?.Invoke(replacement);
      } else {
        foreach (var (node, row) in _selectedRefreshes.ToList()) SelectedItemRefreshed?.Invoke(node, row);
      }
      _selectedRefreshes.Clear();
    }

    private void ApplyLevels(TreeNodeCollection nodes, Dictionary<string, IReadOnlyList<ChildRow>> levels) {
      foreach (TreeNode tn in nodes) {
        if (tn is not ItemNode n || !n.IsLoaded) continue;
        if (levels.TryGetValue(n.Name, out var rows)) Reconcile(n.Nodes, n, rows);
        ApplyLevels(n.Nodes, levels);
      }
    }

    /// <summary>One level: drop pass, then add/update/move pass in display order.</summary>
    private void Reconcile(TreeNodeCollection nodes, ItemNode? owner, IReadOnlyList<ChildRow> rows) {
      // Desired keys in order; first occurrence wins if the same child is related twice.
      var desired = new List<(string Key, ChildRow Row)>(rows.Count);
      var want = new HashSet<string>();
      foreach (var row in rows) {
        var key = KeyFor(owner, row.Item.Id);
        if (want.Add(key)) desired.Add((key, row));
      }

      // Drop pass: placeholders, stale nodes, duplicates. Going backwards keeps indexes valid.
      var existing = new Dictionary<string, ItemNode>();
      for (int i = nodes.Count - 1; i >= 0; i--) {
        var n = nodes[i] as ItemNode;
        if (n == null || n.Item == null || !want.Contains(n.Name) || existing.ContainsKey(n.Name)) {
          if (n != null) UnindexTree(n);
          nodes.RemoveAt(i);
        } else {
          existing[n.Name] = n;
        }
      }

      // Add/update pass. With stale nodes gone, survivors are almost always already at index i.
      for (int i = 0; i < desired.Count; i++) {
        var (key, row) = desired[i];
        if (existing.TryGetValue(key, out var node)) {
          if (node.Index != i) {
            nodes.Remove(node);
            nodes.Insert(i, node);
          }
          Update(node, row);
        } else {
          node = Create(key, row);
          nodes.Insert(i, node);
          Index(node);
        }
        if (!node.IsLoaded) SetPlaceholder(node, row.HasChildren);
      }
    }

    private void Update(ItemNode node, ChildRow row) {
      node.Relation = row.Relation;
      ApplyVisual(node, row);
      if (ReferenceEquals(node.Item, row.Item)) return;
      if (ReferenceEquals(node, _applySelected)) {
        _selectedRefreshes.Add((node, row));  // the form owns what the selected node is bound to
        return;
      }
      node.Item = row.Item;
    }

    private static ItemNode Create(string key, ChildRow row) {
      var node = Proto(row);
      node.Name = key;
      node.IsLoaded = false;
      return node;
    }

    private static void ApplyVisual(ItemNode node, ChildRow row) {
      var proto = Proto(row);
      if (node.Text != proto.Text) node.Text = proto.Text;
      if (node.ImageIndex != proto.ImageIndex) {
        node.ImageIndex = proto.ImageIndex;
        node.SelectedImageIndex = proto.SelectedImageIndex;
      }
    }

    // Reuse the existing ToItemNode extensions so text and image rules stay in one place.
    private static ItemNode Proto(ChildRow row) =>
      row.Relation != null ? row.Relation.ToItemNode(row.Item) : row.Item.ToItemNode();

    private void SetPlaceholder(ItemNode node, bool hasChildren) {
      if (hasChildren) {
        if (node.Nodes.Count == 0) node.Nodes.Add(new ItemNode());
      } else if (node.Nodes.Count > 0) {
        foreach (TreeNode c in node.Nodes) if (c is ItemNode cn) UnindexTree(cn);
        node.Nodes.Clear();
      }
    }

    private static string KeyFor(ItemNode? owner, int itemId) =>
      owner == null ? $"r{itemId}" : $"{owner.Name}/{itemId}";

    private static void CollectLoaded(TreeNodeCollection nodes, List<ItemNode> into) {
      foreach (TreeNode tn in nodes) {
        if (tn is not ItemNode n || n.Item == null || !n.IsLoaded) continue;
        into.Add(n);
        CollectLoaded(n.Nodes, into);
      }
    }

    #endregion

    #region Item index

    private void Index(ItemNode node) {
      if (node.Item == null) return;
      if (!_byItem.TryGetValue(node.Item.Id, out var list)) _byItem[node.Item.Id] = list = new List<ItemNode>();
      if (!list.Contains(node)) list.Add(node);
    }

    private void UnindexTree(ItemNode node) {
      if (node.Item != null && _byItem.TryGetValue(node.Item.Id, out var list)) {
        list.Remove(node);
        if (list.Count == 0) _byItem.Remove(node.Item.Id);
      }
      foreach (TreeNode c in node.Nodes) if (c is ItemNode cn) UnindexTree(cn);
    }

    #endregion
  }
}
