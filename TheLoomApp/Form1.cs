// In May of 2026, WeaversGuild formed, and the Loom App became the following:
using AngleSharp.Css.Dom;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rudzoft.ChessLib.Types;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Text;
using TheLoomApp.Components;
using TheLoomApp.Extensions;
using TheLoomApp.Models;
using TheLoomApp.Services;
using Weavers.Core;
using Weavers.Core.Constants;
using Weavers.Core.Entities;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.AssetArchive;
using Weavers.Core.Handlers.Comfy;
using Weavers.Core.Handlers.Presence;
using Weavers.Core.Handlers.Sessions;
using Weavers.Core.Handlers.Todo;
using Weavers.Core.Handlers.Repos;
using Weavers.Core.Handlers.Rss;
using Weavers.Core.Models;
using Weavers.Core.Service;
using Weavers.Core.Tools;

namespace TheLoomApp {
  public partial class Form1 : Form {
    #region Initialization and Site Setup
    delegate void LogMessageDelegate(string message);
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly IDbContextFactory<FabricDbContext> _dbFactory;
    private readonly IAppDataService _appDataService;
    private readonly IAppItemTemplateService _itemTemplateService;
    private readonly IGraphItemUpdateService _graphItemUpdateService;
    private readonly ISummaryToolsHandler _summaryToolsHandler;
    private readonly ISwarmRegistry _registry;
    private readonly TimelineHost _timelineHost;

    private ItemTreeSync _tree = null!;
    private ChildRow? _pendingFresh;

    private ItemNode? _selectedNode = null;
    private ItemDto? _CurrentItemBackup = null;
    private readonly Dictionary<int, ItemNode> _itemCache = new Dictionary<int, ItemNode>();
    private readonly Dictionary<int, ItemTypeDto> _itemTypeCache = new Dictionary<int, ItemTypeDto>();
    private readonly HashSet<WeItemType> _generatableTypes = WeItemTypeExtensions.GetGenerativeTypes();
    private readonly PropertiesTab _itemPropertiesTab;
    private readonly ChessGameTab _chessBoardTab;
    private readonly IAppSettingService _settings;
    private AppSessionResponse? _sessionDetails = null;
    private bool _inResize = false;
    private bool _ItemTabDirty = false;
    private bool _inSetupTpItems = false;
    private int _defaultAppTodoId = 0;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ItemTabDirty {
      get { return _ItemTabDirty; }
      set {
        _ItemTabDirty = value;
        if (!_inSetupTpItems) {
          btnAbortItem.Visible = value;
          btnUpdateItem.Visible = value;
        }
      }
    }

    private readonly MediatorLogWriter _logWriter;
    private readonly Task _logTask;

    public Form1(IServiceScopeFactory serviceScopeFactory) {
      InitializeComponent();
      this.Text = Cx.AppName + " - v" + Cx.AppVersion + $" on {Environment.MachineName} PId: {Environment.ProcessId}";
      _serviceScopeFactory = serviceScopeFactory;
      using var scope = _serviceScopeFactory.CreateScope();
      _appDataService = scope.ServiceProvider.GetRequiredService<IAppDataService>();
      _itemTemplateService = scope.ServiceProvider.GetRequiredService<IAppItemTemplateService>();
      _graphItemUpdateService = scope.ServiceProvider.GetRequiredService<IGraphItemUpdateService>();
      _summaryToolsHandler = scope.ServiceProvider.GetRequiredService<ISummaryToolsHandler>();
      _registry = scope.ServiceProvider.GetRequiredService<ISwarmRegistry>();
      _dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<FabricDbContext>>();
      _timelineHost = new TimelineHost(wvDescription, _dbFactory);
      DiBridgeService2.Initialize(scope.ServiceProvider);

      _logWriter = scope.ServiceProvider.GetRequiredService<MediatorLogWriter>();
      _logTask = Task.Run(() => _logWriter.RunAsync());

      _graphItemUpdateService.OnItemAdded += itemId => {
        this.Invoke(async () => await _tree.RefreshItemAsync(itemId));
      };

      _itemPropertiesTab = new PropertiesTab(_serviceScopeFactory);
      _chessBoardTab = new ChessGameTab(_serviceScopeFactory);
      _chessBoardTab.MoveCompleted += async (move) => {
        if (_selectedNode != null && _selectedNode.Item != null) {
          var itemId = _selectedNode.Item.Id;
          _appDataService.ClearCache();
          await _tree.ReloadAsync(_selectedNode);
        }
      };
      _settings = scope.ServiceProvider.GetRequiredService<IAppSettingService>();
      SetupForStartup();
      InitTreeSync();
    }

    private void InitTreeSync() {
      _tree = new ItemTreeSync(tvKb, LoadRootRowAsync, LoadChildRowsAsync);
      _tree.SelectedItemRefreshed += Tree_SelectedItemRefreshed;
      _tree.SelectedNodeReplaced += Tree_SelectedNodeReplaced;
      _tree.Error += ex => DoLogMessage("Tree: " + ex.Message);
    }

    public void SetupForStartup() {
      lbClaudeLaunch.Text = WeaverExt.ClaudeExecutablePath;
      lbGrokLaunch.Text = WeaverExt.GrokWorkingPath;
      tabControl2.TabPages.Add(_itemPropertiesTab);
      _itemPropertiesTab.SetLabelRight(76);
      _itemPropertiesTab.OnPostEvent += ProjectTab_OnPostEvent;
      splitContainer3.Panel2Collapsed = true;
      btnAbortItem.Visible = false;
      btnUpdateItem.Visible = false;
      btnGenerateDesc.Visible = false;
      btnAttemptTodo.Visible = false;
      var aDefaultFolder = _settings[Cx.ApsDefaultFolder];
      if (aDefaultFolder != null && !string.IsNullOrEmpty(aDefaultFolder.Value)) {
        edAppDefaultFolder.Text = aDefaultFolder.Value;
      } else {
        _settings[Cx.ApsDefaultFolder] = new AppSetting { Key = Cx.ApsDefaultFolder, Value = WeaverExt.AppProjectsPath };
        edAppDefaultFolder.Text = WeaverExt.AppProjectsPath;
      }
      SettingDefaultFolderDirty = false;
      btnTestLine.Enabled = false;
      btnCancelArcReview.Visible = false;
      btnUpdateArcReview.Visible = false;
      lbArcReviewMain.Text = "";
      cbArcOpsCancelPlan.Checked = false;
      if (btnUpdateArcOps.Visible) {
        btnUpdateArcOps.Visible = false;
        btnAbortArcOps.Visible = false;
      }
      cbArcResultRestore.Checked = false;
      cbArcResultDeletePlan.Checked = false;
      if (btnUpdateArcResult.Visible) {
        btnUpdateArcResult.Visible = false;
        btnAbortArcResult.Visible = false;
      }
    }

    private void Form1_Resize(object sender, EventArgs e) {
      if (_inResize) return;
      _inResize = true;
      var horizonalSpace = splitContainer1.Panel2.Width - splitContainer1.SplitterWidth;
      var verticalSpace = splitContainer1.Panel2.Height - (splitContainer3.Panel2Collapsed ? 0 : splitContainer3.Panel2.Height + 4);
      var rightEdge = horizonalSpace - btnArchive.Width - 10;
      btnArchive.Left = rightEdge;

      rightEdge = btnArchive.Left - btnGenerateDesc.Width - 4;
      btnGenerateDesc.Left = rightEdge;

      rightEdge = btnGenerateDesc.Left - btnWriteFile.Width - 4;
      btnWriteFile.Left = rightEdge;

      rightEdge = btnWriteFile.Left - btnAttemptTodo.Width - 4;
      btnAttemptTodo.Left = rightEdge;

      lbRelationId.SetBounds(0, 0, horizonalSpace, lbRelationId.Height);

      btnChangeDetected.Top = 10;
      btnChangeDetected.Left = 10;
      btnChangeDetected.Height = splitContainer2.Panel1.ClientSize.Height - 20;
      btnChangeDetected.Width = splitContainer2.Panel1.ClientSize.Width - 20;

      btnAbortItem.Left = horizonalSpace - btnAbortItem.Width - 10;
      btnUpdateItem.Left = btnAbortItem.Left - btnUpdateItem.Width - 4;
      edItemName.Width = horizonalSpace - edItemName.Left - 10;
      edItemType.Width = horizonalSpace - edItemType.Left - 14 - (btnUpdateItem.Width * 2);

      tabControl2.Height = verticalSpace - (edItemType.Top + (edItemType.Height * 4));
      _inResize = false;
    }

    private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e) {
      Form1_Resize(sender, e);
    }

    private void splitContainer3_SplitterMoved(object sender, SplitterEventArgs e) {
      Form1_Resize(sender, e);
    }
    private bool _logDrained;
    private async void Form1_FormClosing(object sender, FormClosingEventArgs e) {
      if (_logDrained || _logTask == null) return;
      if (_engineRunning || _comfyEngineRunning) {
        e.Cancel = true;
        MessageBox.Show("Please stop the engine before closing the application.", "Engine Running", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }
      if (_closeReady || _swarmNode is null) return;
      e.Cancel = true;
      await LeaveSwarmAsync();
      _logWriter.Complete();
      try { await _logTask.WaitAsync(TimeSpan.FromSeconds(3)); } catch { /* best effort */ }
      _logDrained = true;
      _closeReady = true;
      Close();
    }

    #endregion

    #region Error Display
    private readonly ConcurrentQueue<string> _logQueue = new();

    private void tsBtnDismiss_Click(object sender, EventArgs e) {
      splitContainer3.Panel2Collapsed = true;
      btnShowErrors.Visible = true;
      Form1_Resize(sender, e);
    }

    private void btnShowErrors_Click(object sender, EventArgs e) {
      splitContainer3.Panel2Collapsed = false;
      btnShowErrors.Visible = false;
      Form1_Resize(sender, e);
    }
    private void DoLogMessage(string message) {
      _logQueue.Enqueue($"[{DateTime.Now:HH:mm:ss}] {message}");
    }

    private void tLog_Tick(object sender, EventArgs e) {
      if (_logQueue.IsEmpty) return;

      var batch = new List<string>();
      while (_logQueue.TryDequeue(out var l)) batch.Add(l);

      if (splitContainer3.Panel2Collapsed) {
        splitContainer3.Panel2Collapsed = false;
        Form1_Resize(this, EventArgs.Empty);
      }

      var sb = new StringBuilder(Cx.MaxLogChars + 256);
      for (int i = batch.Count - 1; i >= 0; i--) sb.AppendLine(batch[i]);  // newest first
      sb.Append(tbErrorOut.Text);
      if (sb.Length > Cx.MaxLogChars) sb.Length = Cx.MaxLogChars;
      tbErrorOut.Text = sb.ToString();
    }

    #endregion
    #region Tree data (still one GetItemById per child; step 2 swaps this for one children query)

    private bool IsVisibleType(int? itemTypeId) {
      if (!_showPkgInLib && itemTypeId == (int)WeItemType.LibPackageRefModel) return false;
      if (!_showSessions && itemTypeId == (int)WeItemType.HarnessAppSessionModel) return false;
      return true;
    }

    private bool HasVisibleChildren(ItemDto item) =>
      item.Relations.Any(r => r.RelatedItemId.HasValue && IsVisibleType(r.RelatedItemTypeId));

    private async Task<ChildRow?> LoadRootRowAsync(bool fresh) {
      var root = await _appDataService.GetItemById(_sessionDetails!.OrganizationId, fresh);
      return root == null ? null : new ChildRow(null, root, HasVisibleChildren(root));
    }

    private async Task<IReadOnlyList<ChildRow>> LoadChildRowsAsync(int parentItemId, bool fresh) {
      var parent = await _appDataService.GetItemById(parentItemId, fresh);
      if (parent == null) return Array.Empty<ChildRow>();

      var rels = parent.Relations
        .Where(r => r.RelatedItemId.HasValue && IsVisibleType(r.RelatedItemTypeId))
        .OrderBy(r => r.RelatedItemTypeId).ThenBy(r => r.Rank)
        .ToList();
      if (rels.Count == 0) return Array.Empty<ChildRow>();

      var ids = rels.Select(r => r.RelatedItemId!.Value).Distinct().ToList();
      var byId = (await _appDataService.GetItemsByIds(ids)).ToDictionary(i => i.Id);

      var rows = new List<ChildRow>(rels.Count);
      foreach (var rel in rels) {
        if (!byId.TryGetValue(rel.RelatedItemId!.Value, out var item)) continue;
        if (item.IsActive == false || !IsVisibleType(item.ItemTypeId)) continue;
        rows.Add(new ChildRow(rel, item, HasVisibleChildren(item)));
      }
      return rows;
    }

    #endregion
    #region Tree View Loading and Events
    private int _harnessId => _sessionDetails?.HarnessId ?? 0;
    private int _instanceId => _sessionDetails?.SessionId ?? 0;
    private async void Form1_Shown(object sender, EventArgs e) {
      tLog.Enabled = true;
      btnChangeDetected.Visible = false;
      _sessionDetails = await _appDataService.GetAppSession(); // create session.
      this.Text = Cx.AppName + " - v" + Cx.AppVersion + $" on {Environment.MachineName} SId: {_sessionDetails?.SessionId ?? 0} PId: {Environment.ProcessId}";
      var key = $"{_sessionDetails!.HarnessId}-HumanUserTodo";
      var defTodoSetting = _settings[key];
      if (defTodoSetting != null) {
        _defaultAppTodoId = defTodoSetting.Value.AsInt();
      }

      key = $"{_sessionDetails!.HarnessId}-AutoJoinSwarm";
      var autoJoinSwarmSetting = _settings[key];
      if (autoJoinSwarmSetting != null) {
        cbSwarmOnStartup.Checked = autoJoinSwarmSetting.Value.AsBoolean();
        if (cbSwarmOnStartup.Checked) {
          cbJoinSwarm.Checked = true;
          cbJoinSwarm.Enabled = false;
        }
      }

      await wvDescription.EnsureCoreWebView2Async();
      wvDescription.CoreWebView2.NavigationStarting += (s, ev) => {
        var uri = new Uri(ev.Uri);
        if (uri.Scheme is "http" or "https") {
          ev.Cancel = true;
          Process.Start(new ProcessStartInfo(ev.Uri) { UseShellExecute = true });
        }
      };
      wvDescription.CoreWebView2.NewWindowRequested += (s, ev) => {
        ev.Handled = true;
        Process.Start(new ProcessStartInfo(ev.Uri) { UseShellExecute = true });
      };
      await _timelineHost.InitAsync();
      //wvDescription.CoreWebView2.Settings.IsScriptEnabled = false;

      //lvArchiveReview.SetupPlanListView();
      //lvArchiveReview.SelectedIndexChanged += (_, _) => tbReviewSummary.Text = lvArchiveReview.DescribeSelection();
      lvArchiveCommands.SetupPlanListView();
      lvArchiveCommands.SelectedIndexChanged += (_, _) => tbArchiveOpSummary.Text = lvArchiveCommands.DescribeSelection();
      lvArchiveResults.SetupPlanListView();
      lvArchiveResults.SelectedIndexChanged += (_, _) => tbArchiveResultsSummary.Text = lvArchiveResults.DescribeSelection();

      await _appDataService.EnforceDataRetentionOrgPolicy();
      await _tree.InitializeAsync();
      await LoadItemTypesCache();
      SetupLogListView();
      Form1_Resize(sender, e);
    }

    private async Task LoadItemTypesCache() {
      try {
        _inSetupTpItems = true;
        var itemTypes = await _appDataService.GetAllItemTypesAsync();
        _itemTypeCache.Clear();
        foreach (var itemType in itemTypes) {
          _itemTypeCache[itemType.Id] = itemType;
        }

        edItemType.DataSource = _itemTypeCache.Values.ToList();
        edItemType.DisplayMember = "Name";
        edItemType.ValueMember = "Id";

      } catch (Exception ex) {
        MessageBox.Show($"An error occurred while loading project types: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
      _inSetupTpItems = false;

    }

    private void TvKb_BeforeExpand(object sender, TreeViewCancelEventArgs e) => _tree.OnBeforeExpand(e);

    // Guard against losing edits by clicking away.
    private void tvKb_BeforeSelect(object? sender, TreeViewCancelEventArgs e) {
      if (_tree.IsReconciling || !ItemTabDirty || e.Node == null || ReferenceEquals(e.Node, _selectedNode)) return;
      var name = _selectedNode?.Item?.Name ?? "the current item";
      var answer = MessageBox.Show($"Save changes to '{name}' before moving on?", "Unsaved changes",
        MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
      if (answer == DialogResult.Cancel) { e.Cancel = true; return; }
      if (answer == DialogResult.No) { btnAbortItem_Click(this, EventArgs.Empty); return; }
      e.Cancel = true;                          // save is async; select the target once it's done
      _ = SaveThenSelectAsync(e.Node);
    }

    private async Task SaveThenSelectAsync(TreeNode target) {
      try {
        await UpdateItemAsync();
        if (target.TreeView != null) tvKb.SelectedNode = target;
      } catch (Exception ex) {
        DoLogMessage("Failed to update item - error:" + ex.Message);
        MessageBox.Show($"Error updating item: {ex.Message}", "Update Failed");
      }
    }

    private void Tree_SelectedItemRefreshed(ItemNode node, ChildRow fresh) {
      // Same content: keep the instance the detail pane is bound to. Swapping it would orphan the bindings.
      if (node.Item != null && SameContent(node.Item, fresh.Item)) return;
      if (ItemTabDirty) {
        _pendingFresh = fresh;
        DoLogMessage($"Item {fresh.Item.Id} changed elsewhere while you were editing. Update overwrites it; Abort takes the new version.");
        return;
      }
      _tree.AcceptFresh(node, fresh);
      RebindSelected();
    }

    private void Tree_SelectedNodeReplaced(ItemNode? replacement) {
      if (ItemTabDirty) DoLogMessage("The item being edited was removed from the tree; unsaved edits were dropped.");
      _pendingFresh = null;
      ItemTabDirty = false;
      tvKb_AfterSelect(this, new TreeViewEventArgs(replacement));
    }

    private void RebindSelected() => tvKb_AfterSelect(this, new TreeViewEventArgs(_selectedNode));

    private static bool SameContent(ItemDto a, ItemDto b) {
      if (a.Name != b.Name || a.Description != b.Description || a.Data != b.Data || a.ItemTypeId != b.ItemTypeId) return false;
      var pa = a.Properties?.Select(p => (p.Name, p.Value)).OrderBy(p => p.Name).ToList() ?? [];
      var pb = b.Properties?.Select(p => (p.Name, p.Value)).OrderBy(p => p.Name).ToList() ?? [];
      return pa.SequenceEqual(pb);
    }

    #endregion    

    #region Tree View Selection  
    private void tvKb_AfterSelect(object sender, TreeViewEventArgs e) {
      if (_tree.IsReconciling) return;
      if (!ReferenceEquals(e.Node, _selectedNode)) _pendingFresh = null;
      if (e.Node is not ItemNode) {
        _selectedNode = null;
        return;
      }
      _selectedNode = e.Node as ItemNode;
      var itemId = _selectedNode?.Item?.Id;
      var item = _selectedNode?.Item;
      if (itemId.HasValue && _selectedNode != null && item != null) {
        SetupTpRelations();
        SetupTpItems();
        SetupPropertiesTabForItem(item);
        SetupChessTab(item);
      }
    }

    private void SetupChessTab(ItemDto item) {
      if (item.ItemTypeId == (int)WeItemType.ChessGameModel) {
        if (!tabControl2.TabPages.Contains(_chessBoardTab)) {
          tabControl2.TabPages.Add(_chessBoardTab);
        }
        _chessBoardTab.SetupChessTabForItem(item);
      } else {
        if (tabControl2.TabPages.Contains(_chessBoardTab)) {
          tabControl2.TabPages.Remove(_chessBoardTab);
        }

      }
    }

    private void SetupPropertiesTabForItem(ItemDto item) {
      if (_selectedNode != null && _selectedNode.Item != null && _selectedNode.Item.Properties != null) {
        var propList = _selectedNode.Item.Properties.ToList();
        foreach (var prop in propList) {
          prop.Item = item;
        }
        _itemPropertiesTab.ItemProps = propList;
        _itemPropertiesTab.SetLabelRight(Cx.intPropertyLabelLeft);
        _itemPropertiesTab.SetEditingMode(false);
      }
    }

    private void SetupTpItems() {
      if (_selectedNode != null && _selectedNode.Item != null) {
        _inSetupTpItems = true;
        var item = _selectedNode.Item;
        btnWriteFile.Visible = item.ItemTypeId.IsWriteFileType();
        btnAttemptTodo.Visible = item.ItemTypeId == (int)WeItemType.TodoModel || item.ItemTypeId == (int)WeItemType.ComfyOpTodoModel;
        if (btnAttemptTodo.Visible) {
          bool isTodoStatusReady = ((item?.Properties?.FirstOrDefault(p => p.Name == Cx.ItStatus)?.Value.AsInt() ?? 0) == (int)WeItemType.TodoNotStarted);
          btnAttemptTodo.Enabled = isTodoStatusReady;
        }
        _CurrentItemBackup = _selectedNode.Item.Clone();

        wvDescription.SetupHtmlViewForItem(item!, _appDataService, _timelineHost);

        lbItemId.Text = "ItemId: " + _selectedNode.Item.Id.ToString();
        edItemType.DataBindings.Clear();
        edItemType.DataBindings.Add("SelectedValue", _selectedNode.Item, "ItemTypeId", true, DataSourceUpdateMode.OnPropertyChanged);
        edItemName.DataBindings.Clear();
        edItemName.DataBindings.Add("Text", _selectedNode.Item, "Name", true, DataSourceUpdateMode.OnPropertyChanged);
        if (item!.ItemTypeId.IsMethodCodeType()) {
          edItemDesc.DataBindings.Clear();
          edItemDesc.DataBindings.Add("Text", _selectedNode.Item, "", true, DataSourceUpdateMode.OnPropertyChanged);
        } else {
          edItemDesc.DataBindings.Clear();
          edItemDesc.DataBindings.Add("Text", _selectedNode.Item, "Description", true, DataSourceUpdateMode.OnPropertyChanged);
        }

        edItemData.DataBindings.Clear();
        edItemData.DataBindings.Add("Text", _selectedNode.Item, "Data", true, DataSourceUpdateMode.OnPropertyChanged);
        btnGenerateDesc.Visible = _generatableTypes.Contains((WeItemType)item.ItemTypeId);
        _inSetupTpItems = false;
        ItemTabDirty = false;
      }
    }

    private void SetupTpRelations() {
      if (_selectedNode != null && _selectedNode.Item != null && _selectedNode.Relation != null) {
        var rel = _selectedNode.Relation;

        var itemTypeStr = "";
        if (int.TryParse(rel.RelatedItemTypeId?.ToString() ?? "1", out var outvar)) {
          itemTypeStr = ((WeItemType)outvar).ToString().Replace("Model", "");
        }

        var parentTypeStr = "";
        if (int.TryParse(rel.ItemTypeId.ToString() ?? "1", out var outvar2)) {
          parentTypeStr = ((WeItemType)outvar2).ToString().Replace("Model", "");
        }

        lbRelationId.Text = "Parent " + parentTypeStr + "Id:" + rel.ItemId.ToString() + " " +
          itemTypeStr + "Id:" + _selectedNode.Item.Id.ToString() + " " + _selectedNode.Item.Name;
      } else {
        lbRelationId.Text = "Parent Id: N/A";
      }
    }

    private async void tabControl1_SelectedIndexChanged(object sender, EventArgs e) {
      if (tabControl1.SelectedTab == tpSearch) {
        splitContainer1.Panel1Collapsed = true;
        int selectedTypeId = edItemType.SelectedValue is int id ? id : 0;
        var items = await _appDataService.GetItemsByItemType((int)WeItemType.ActiveItemTypes);
        RunOnUi(() => FillCombo(cbSearchTypeFilter, items, selectedTypeId.ToString()));
      } else {
        splitContainer1.Panel1Collapsed = false;
      }

      if (tabControl1.SelectedTab == tpMain) {
        var selectedTab = tcMainSchedule.SelectedTab;
        await RelaodMainTabAsync(selectedTab);
      }

      if (tabControl1.SelectedTab == tpComfy) {
        var selectedTab = tcComfyScheduleSwitch.SelectedTab;
        await ReloadComfyTabAsync(selectedTab);
      }

      if (tabControl1.SelectedTab == tpArchiveOps) {
        var selectedTab = tcArchiveOps.SelectedTab;
        if (selectedTab != null) {
          await ReloadArchiveOpsTabAsync(selectedTab);
        }
      }

      if (tabControl1.SelectedTab == tpLogViewer) {
        await RenderLogAsync();
      }
    }

    private void FillCombo(ComboBox box, IEnumerable<ItemLookup> items, string? restoreId) {
      box.Items.Clear();
      box.Items.Add(new ItemLookup("", "(None)")); // index 0

      int restoreIndex = 0; // default to (None)
      foreach (var item in items) {
        int idx = box.Items.Add(item);
        if (!string.IsNullOrEmpty(restoreId) &&
            Equals(item.Value?.ToString(), restoreId)) {
          restoreIndex = idx;
        }
      }
      box.SelectedIndex = restoreIndex;
    }
    #endregion
    #region Tree View Drag Drop
    private void lbClaudeLaunch_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
      // Open the folder containing the Claude executable settings.  Claude should be configured in your path. 
      try {
        var claudePath = WeaverExt.ClaudeExecutablePath;

        if (claudePath != null) {
          Process.Start(new ProcessStartInfo() {
            FileName = claudePath,
            UseShellExecute = true,
            Verb = "open"
          });
        } else {
          MessageBox.Show("Could not determine the folder path for the Claude executable to start.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

      } catch (Exception ex) {
        DoLogMessage(ex.Message + " Error opening Claude executable folder.");
        MessageBox.Show("An error occurred while trying to open the Claude executable folder. Please check the logs for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    private void lbGrokLaunch_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
      // Open the folder containing the Grok executable settings.  Grok should be configured in your path. 
      try {
        var grokPath = WeaverExt.GrokWorkingPath;

        if (grokPath != null) {
          Process.Start(new ProcessStartInfo() {
            FileName = grokPath,
            UseShellExecute = true,
            Verb = "open"
          });
        } else {
          MessageBox.Show("Could not determine the folder path for the Grok executable to start.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

      } catch (Exception ex) {
        DoLogMessage(ex.Message + " Error opening Grok executable folder.");
        MessageBox.Show("An error occurred while trying to open the Grok executable folder. Please check the logs for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    private void tvKb_ItemDrag(object sender, ItemDragEventArgs e) {
      if (e.Button == MouseButtons.Left && e.Item != null) {
        var item = e.Item as ItemNode;
        var itemType = (WeItemType?)item?.Item?.ItemTypeId;
        if (itemType != null && itemType.Value.IsDragable()) {
          DoDragDrop(e.Item, DragDropEffects.Move);
        }
      }
    }

    private async void tvKb_DragDrop(object sender, DragEventArgs e) {
      try {
        var targetNode = tvKb.GetNodeAt(tvKb.PointToClient(new Point(e.X, e.Y))) as ItemNode;
        var dragNode = e.Data?.GetData(typeof(ItemNode)) as ItemNode;
        if (targetNode?.Item == null || dragNode?.Item == null || ReferenceEquals(targetNode, dragNode)) return;

        var dragItemId = dragNode.Item.Id;
        await _appDataService.MoveItemTo(dragItemId, targetNode.Item.Id);
        _appDataService.ClearCache();          // step 2: targeted invalidation of old and new parent
        await _tree.RefreshAsync();

        if (targetNode.TreeView == null) return;
        await _tree.ExpandAsync(targetNode);
        var moved = _tree.FindChild(targetNode, dragItemId);
        if (moved != null) tvKb.SelectedNode = moved;
      } catch (Exception ex) {
        DoLogMessage(ex.Message);
      }
    }

    private void tvKb_DragEnter(object sender, DragEventArgs e) {
      e.Effect = DragDropEffects.Move;
    }

    private void tvKb_DragOver(object sender, DragEventArgs e) {
      if (e.Data != null) {
        ItemNode? selectedItem = (ItemNode?)e.Data.GetData(typeof(ItemNode));
        if (selectedItem != null) {
          var selItemtype = (WeItemType?)selectedItem?.Item?.ItemTypeId;
          if (selItemtype == null || !selItemtype.Value.IsDragable()) {
            e.Effect = DragDropEffects.None;
            return;
          }
          var validTargetTypes = selItemtype.Value.GetValidParentTypesByItem();
          Point targetPt = tvKb.PointToClient(new Point(e.X, e.Y));
          ItemNode? targetNode = (ItemNode?)tvKb.GetNodeAt(targetPt);
          var targetItemType = (WeItemType?)targetNode?.Item?.ItemTypeId;
          if (targetItemType == null || !validTargetTypes.Contains(targetItemType.Value)) {
            e.Effect = DragDropEffects.None;
            return;
          }
          e.Effect = DragDropEffects.Move;

        }
      }
    }
    #endregion

    #region Editing Items and Relations

    private async void ProjectTab_OnPostEvent() {
      try {
        if (_selectedNode != null && _selectedNode.Item != null && _selectedNode.Item.Properties != null) {

          _itemPropertiesTab.ItemProps = _selectedNode.Item.Properties.ToList();
          _itemPropertiesTab.SetEditingMode(false);
          _itemPropertiesTab.SetLabelRight(Cx.intPropertyLabelLeft);
          var localItem = _selectedNode.Item;
          var selectedItemTypeId = _selectedNode.Item.ItemTypeId;

          btnAttemptTodo.Visible = selectedItemTypeId == (int)WeItemType.TodoModel || selectedItemTypeId == (int)WeItemType.ComfyOpTodoModel;
          if (btnAttemptTodo.Visible) {
            bool isTodoStatusReady = ((_selectedNode.Item?.Properties?.FirstOrDefault(p => p.Name == Cx.ItStatus)?.Value.AsInt() ?? 0) == (int)WeItemType.TodoNotStarted);
            btnAttemptTodo.Enabled = isTodoStatusReady;
          }

          if (selectedItemTypeId.IsOnPostPathUpdate()) {
            var folderProp = _selectedNode.Item?.Properties.FirstOrDefault(p => p.Name == Cx.ItRootFolder
              || p.Name == Cx.ItRelativeFolder || p.Name == Cx.ItFilePath);
            if (folderProp != null && _selectedNode.Item != null) {
              string basePath = folderProp.Value ?? "";
              await UpdateFolderPathIfNeededAsync(_selectedNode.Item, basePath);
            }
          } else if (selectedItemTypeId == (int)WeItemType.HarnessGatewaysModel) {
            var hasLmStudio = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItHasLmStudioPresence)?.Value.AsBoolean();
            var hasClaude = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItHasClaudePresence)?.Value.AsBoolean();
            var hasComfy = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItHasComfyPresence)?.Value.AsBoolean();
            var hasGrok = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItHasGrokPresence)?.Value.AsBoolean();
            await _appDataService.SyncHarnessPresence(localItem.Id, hasLmStudio, hasClaude, hasComfy, hasGrok);
            await _tree.ReloadAsync(_selectedNode);
          } else if (selectedItemTypeId == (int)WeItemType.PresenceLmStudioGatewayModel) {

            var resyncProp = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItReSync);
            if (resyncProp != null) {
              bool shouldResync = resyncProp.Value.AsBoolean();
              if (shouldResync) {
                var updatedGateway = await _appDataService.SyncLmStudioModels(localItem.Id);
                if (updatedGateway != null) {
                  _selectedNode.Item = updatedGateway;
                }
                await _tree.ReloadAsync(_selectedNode);
              }
            }
          } else if (selectedItemTypeId == (int)WeItemType.PresenceGrokGatewayModel) {

            var resyncProp = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItReSync);
            if (resyncProp != null) {
              bool shouldResync = resyncProp.Value.AsBoolean();
              if (shouldResync) {
                var updatedGateway = await _appDataService.SyncGrokModels(localItem.Id);
                if (updatedGateway != null) {
                  _selectedNode.Item = updatedGateway;
                }
                await _tree.ReloadAsync(_selectedNode);
              }
            }
          } else if (selectedItemTypeId == (int)WeItemType.RssChannelModel) {
            var resyncProp = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItResyncChannel);
            if (resyncProp != null) {
              bool shouldResync = resyncProp.Value.AsBoolean();
              if (shouldResync) {
                using var scope = _serviceScopeFactory.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var updatedChannel = await mediator.Send(new RssResyncChannelCommand(localItem.Id));
                if (updatedChannel != null) {
                  _selectedNode.Item = updatedChannel;
                }
                await _tree.ReloadAsync(_selectedNode);
                SetupPropertiesTabForItem(localItem);
              }
            }
          } else if (selectedItemTypeId == (int)WeItemType.RssItemModel
            || selectedItemTypeId == (int)WeItemType.RssLinkedHtmlModel) {
            var isCheckedResolveLink = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItResolveLink)?.Value.AsBoolean();
            var isCheckedExtractLinks = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItExtractLink)?.Value.AsBoolean();
            using var scope = _serviceScopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            if (isCheckedResolveLink == true) {
              var updatedItem = await mediator.Send(new ResolveLinkCommand(localItem.Id));
              if (updatedItem != null) {
                _selectedNode.Item = updatedItem;
              }
            }
            if (isCheckedExtractLinks == true) {
              var updatedItem = await mediator.Send(new RssExtractLinksCommand(localItem.Id));
              if (updatedItem != null) {
                _selectedNode.Item = updatedItem;
              }
            }
            await _tree.ReloadAsync(_selectedNode);
            SetupPropertiesTabForItem(localItem);
          } else if (selectedItemTypeId == (int)WeItemType.DependencyInjectionModel) {
            var hasDbContext = localItem.Properties.Any(p => p.Name == Cx.ItHasDbContext && p.Value.AsBoolean());
            await _appDataService.AddRemoveDbContextToLibDi(localItem.Id, hasDbContext);

            if (!hasDbContext && _selectedNode.Nodes.Count > 0) {
              foreach (ItemNode node in _selectedNode.Nodes) {
                if (node.Item != null && node.Item.ItemTypeId == (int)WeItemType.DbContextModel) {
                  node.Remove();
                }
              }
            } else if (hasDbContext && _selectedNode.Nodes.Count == 0) {
              await _tree.ReloadAsync(_selectedNode);
            }
            var hasMediatR = localItem.Properties.Any(p => p.Name == Cx.ItHasMediator && p.Value.AsBoolean());
            var itemId = localItem.Id;
            if (itemId != 0 && _itemTemplateService != null) {
              string? newDescription = await _itemTemplateService.GetDependencyInjectionTemplate(itemId);
              if (newDescription != null) {
                localItem.Description = newDescription;
                await _appDataService.UpdateItemAsync(localItem);
              }
            }
          } else if (selectedItemTypeId == (int)WeItemType.ClassModel) {
            var itemId = localItem.Id;
            var propGenerateInterface = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItGenerateInterface);
            bool generateInterface = false;
            if (propGenerateInterface != null) {
              generateInterface = propGenerateInterface.Value.AsBoolean();
            }

            var propRegisterDi = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItRegisterDi);
            if (propRegisterDi != null) {
              var registerDi = propRegisterDi.Value.AsBoolean();
              await _appDataService.AddRemoveClassToLibDi(localItem.Id, registerDi, generateInterface);
            }

            if (itemId != 0 && _itemTemplateService != null) {
              string? newDesc = await _itemTemplateService.GetClassTemplate(itemId);
              if (newDesc != null) {
                localItem.Description = newDesc;
                await _appDataService.UpdateItemAsync(localItem);
              }
            }

          } else if (selectedItemTypeId == (int)WeItemType.EntityPropertyModel
              || selectedItemTypeId == (int)WeItemType.EntityNavigationModel) {
            ItemNode? parent = _selectedNode.Parent as ItemNode;
            if (parent != null) {
              var prevParent = _selectedNode;
              while (parent != null && parent.Item != null && parent.Item.ItemTypeId != (int)WeItemType.EntityClassModel) {
                prevParent = parent;
                parent = parent.Parent as ItemNode;
              }
              if (parent != null && parent.Item != null) {
                await _appDataService.ProcessPropertyUpdate(parent.Item!, prevParent.Item!);
              }
            }
          } else if (selectedItemTypeId == (int)WeItemType.QuestionModel) {
            var numberPropValue = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItNumber)?.Value;
            var questionPropValue = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItQuestion)?.Value;
            if (!string.IsNullOrEmpty(numberPropValue) && !string.IsNullOrEmpty(questionPropValue)) {
              localItem.Name = ($"{numberPropValue}: {questionPropValue}").Clip(1000);
              await _appDataService.UpdateItemAsync(localItem);
            }
          } else if (selectedItemTypeId == (int)WeItemType.OptionModel) {
            var numberPropValue = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItCode)?.Value;
            var optionPropValue = localItem.Properties.FirstOrDefault(p => p.Name == Cx.ItOption)?.Value;
            if (!string.IsNullOrEmpty(numberPropValue) && !string.IsNullOrEmpty(optionPropValue)) {
              localItem.Name = ($"{numberPropValue}: {optionPropValue}").Clip(1000);
              await _appDataService.UpdateItemAsync(localItem);
            }
          }

        }
      } catch (Exception ex) {
        DoLogMessage("Failed to update item properties - error:" + ex.Message);
        MessageBox.Show($"Error updating item properties: {ex.Message}", "Update Failed");
      }
    }

    private async void btnUpdateItem_Click(object sender, EventArgs e) {
      try {
        await UpdateItemAsync();
      } catch (Exception ex) {
        DoLogMessage("Failed to update item - error:" + ex.Message);
        MessageBox.Show($"Error updating item: {ex.Message}", "Update Failed");
      }
    }

    private async Task UpdateItemAsync() {
      if (_selectedNode?.Item == null) return;
      var item = _selectedNode.Item;
      await _appDataService.UpdateItemAsync(item);
      _pendingFresh = null;
      _CurrentItemBackup = item.Clone();
      ItemTabDirty = false;
      await _tree.ReloadAsync(_selectedNode);   // fresh row everywhere the item appears, text included
    }

    private async Task UpdateFolderPathIfNeededAsync(ItemDto item, string basePath) {
      string propKey = item.ItemTypeId.GetFolderPropertyName();
      if (propKey == "") return;

      var folderProp = item.Properties.FirstOrDefault(p => p.Name == propKey);
      if (folderProp == null) return;

      bool isOrg = false;
      var fullPath = "";
      var fileName = "";  // namespaces are folders within a file and get add to the path the file is in.
      var fileBasePath = basePath;
      if (item.ItemTypeId.IsAParentFolder()) {
        fullPath = Path.Combine(basePath, item.Name.UrlSafe());
      } else if (propKey == Cx.ItFilePath) {
        if (item.ItemTypeId.IsFileNameType()) {
          fileBasePath = Path.GetDirectoryName(fileBasePath) ?? basePath;
        }
        fileName = item.GetFileName();
        fullPath = Path.Combine(fileBasePath, fileName);
      } else {
        isOrg = true;
        fullPath = basePath;
      }
      if (folderProp.Value != fullPath || isOrg) {
        folderProp.Value = fullPath;
        var updated = await _appDataService.AddUpdateItemPropertyAsync(folderProp);
        if (updated != null) item.AddOrUpdateProperty(updated);
        await _appDataService.UpdateItemPropertyPathRecursive(item.Id, basePath, fullPath);
      }

    }

    // abort a edit.
    private void btnAbortItem_Click(object sender, EventArgs e) {
      if (_selectedNode?.Item == null) return;
      if (_pendingFresh != null) {               // something newer arrived during the edit: take it
        _tree.AcceptFresh(_selectedNode, _pendingFresh);
        _pendingFresh = null;
        RebindSelected();
        return;
      }
      if (_CurrentItemBackup != null) {
        // Item is the session cache's own instance, so this also undoes the edit in the cache.
        _selectedNode.Item.Name = _CurrentItemBackup.Name;
        _selectedNode.Item.Description = _CurrentItemBackup.Description;
        _selectedNode.Item.Data = _CurrentItemBackup.Data;
        _selectedNode.Item.ItemTypeId = _CurrentItemBackup.ItemTypeId;
        SetupTpItems();
      }
    }

    private void edItemName_TextChanged(object sender, EventArgs e) {
      if (!_inSetupTpItems) {
        ItemTabDirty = true;
      }
    }

    private void edItemDesc2_TextChanged(object sender, FastColoredTextBoxNS.TextChangedEventArgs e) {
      if (!_inSetupTpItems) {
        ItemTabDirty = true;
      }
    }

    private async void btnArchive_Click(object sender, EventArgs e) {
      if (_selectedNode?.Item == null) return;
      var item = _selectedNode.Item;
      var confirmResult = MessageBox.Show($"Are you sure you want to archive '{item.Name}'? This will remove it from the tree but keep it in the database.",
        "Confirm Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
      if (confirmResult != DialogResult.Yes) return;
      try {
        item.IsActive = false;
        await _appDataService.UpdateItemAsync(item);
        ItemTabDirty = false;
        _tree.RemoveItem(item.Id);             // every occurrence; selection falls back to the nearest parent
      } catch (Exception ex) {
        DoLogMessage("Archive failed: " + ex.Message);
      }
    }

    #endregion

    #region Context Menu Event Handlers

    private void tvKb_MouseDown(object sender, MouseEventArgs e) {
      if (e.Button != MouseButtons.Right) return;
      var node = tvKb.GetNodeAt(e.Location);
      tvKb.SelectedNode = node;      // TreeView doesn't select on right-click by default
      _selectedNode = node as ItemNode;
      if (_selectedNode == null || _selectedNode.Item == null) {
        miSepRefreshBottom.Visible = false;
        miDuplicateItem.Visible = false;
        miAddGithubToken.Visible = false;
        miAddWorkGroup.Visible = false;
        miAddOrgRole.Visible = false;
        miAddOrgDesk.Visible = false;
        miAddDeskTodo.Visible = false;
        miAddForeachTodo.Visible = false;
        miAddDigitalOperator.Visible = false;
        miAddOrgFolder.Visible = false;
        miAddOrgFile.Visible = false;
        miAddOrgRssFolder.Visible = false;
        miAddRssChannel.Visible = false;
        miResyncChannel.Visible = false;
        miAddRssLinkedHtml.Visible = false;
        miResolveLink.Visible = false;
        miExtractLinks.Visible = false;
        miAddProjectRoot.Visible = true;
        miAddSubProject.Visible = false;
        miAddGitHubRepo.Visible = false;
        miDoGitClone.Visible = false;
        miDoGitRefStatus.Visible = false;
        miDoCheckout.Visible = false;

        miAddPattern.Visible = false;
        miAddPatDimension.Visible = false;
        miAddPatDimOption.Visible = false;
        miGetNextDraw.Visible = false;

        miAddComfyOpFolder.Visible = false;
        miAddComfyWorkflow.Visible = false;
        miAddComfyWfParam.Visible = false;
        miAddComfyTodo.Visible = false;
        miRelocateMedia.Visible = false;

        miAddRealm.Visible = false;
        miAddStory.Visible = false;
        miAddScene.Visible = false;
        miAddBeat.Visible = false;
        miAddCallSheet.Visible = false;
        miAddCharacter.Visible = false;
        miAddPerformance.Visible = false;
        miAddObserved.Visible = false;
        miAddMusicAlbum.Visible = false;
        miAddMusicTrack.Visible = false;
        miAddLinkedOn.Visible = false;

        miAddSolution.Visible = false;
        miAddSolutionImport.Visible = false;
        miAddFile.Visible = false;
        miAddLibrary.Visible = false;
        miAddTestSuite.Visible = false;
        miRunTestSuite.Visible = false;
        miAddDiModel.Visible = false;
        miAddNamespace.Visible = false;
        miAddClass.Visible = false;
        miAddClassImport.Visible = false;
        miAddClassProp.Visible = false;
        miAddClassMethod.Visible = false;
        miAddClassMethodParam.Visible = false;
        miAddEntity.Visible = false;
        miAddEntityProperty.Visible = false;
        miAddGameRoom.Visible = false;
        miAddChessGame.Visible = false;
        miAddArchive.Visible = false;
        miReSyncArchive.Visible = false;
        miAddReplicaPolicy.Visible = false;
        miAddOffloadPolicy.Visible = false;
        miBuildPlan.Visible = false;

        miAddSurvey.Visible = false;
        miAddQuestion.Visible = false;
        miAddOption.Visible = false;

        miSepAddBottom.Visible = false;

        miMoveItemUp.Visible = false;
        miGenerate.Visible = false;
        miSepGenBottom.Visible = false;
        miRemoveCompletedTodo.Visible = false;
        miEmptyDesk.Visible = false;
        miDeleteItem.Enabled = false;

      } else {
        var itemType = (WeItemType)_selectedNode.Item.ItemTypeId;
        var hasDiModel = false;
        var isGeneratable = _selectedNode.IsGenerateType();
        if (itemType == WeItemType.LibraryModel) {
          hasDiModel = _selectedNode.Item.Relations.Any(r => r.RelationTypeId == (int)WeRelationTypes.Contains
            && r.RelatedItemId != null && r.RelatedItemTypeId == (int)WeItemType.DependencyInjectionModel);
        }
        bool isRepoItem = itemType == WeItemType.GithubRepoModel;
        bool isRepoCloned = isRepoItem
          && _selectedNode.Item.Properties.Any(p => p.Name == Cx.ItLastCommitSha && !string.IsNullOrEmpty(p.Value))
          && (_selectedNode.Item.Properties.FirstOrDefault(p => p.Name == Cx.ItRelativeFolder)?.Value?.GitRepoFolderExists() ?? false) == true;
        bool isBranchItem = itemType == WeItemType.GithubRepoBranchModel;
        bool isBranchCurrentBranch = false;
        if (isBranchItem) {
          var parentNode = _selectedNode.Parent as ItemNode;
          if (parentNode != null && parentNode.Item != null && parentNode.Item.ItemTypeId == (int)WeItemType.GithubRepoModel) {
            var currentBranchId = parentNode.Item.GetRepoCurrentBranchId(parentNode.Item.Id);
            isBranchCurrentBranch = currentBranchId == _selectedNode.Item.Id;
          }
        }
        miSepRefreshBottom.Visible = true;

        miAddGithubToken.Visible = itemType == WeItemType.CredentialStoreModel;
        miDuplicateItem.Visible = ((int)itemType).CanDuplicate();

        miAddWorkGroup.Visible = itemType == WeItemType.OrganizationModel || itemType == WeItemType.OrgFolderModel || itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel || itemType == WeItemType.WorkGroupModel;
        miAddOrgRole.Visible = itemType == WeItemType.OrgDeskRolesModel;
        miAddOrgDesk.Visible = itemType == WeItemType.WorkGroupModel;
        miAddDeskTodo.Visible = itemType == WeItemType.DeskModel;
        miAddForeachTodo.Visible = itemType == WeItemType.DeskModel;
        miRemoveCompletedTodo.Visible = itemType == WeItemType.DeskModel;

        miAddDigitalOperator.Visible = itemType == WeItemType.DigitalOperatorPoolModel;

        miAddOrgFolder.Visible = itemType == WeItemType.OrganizationModel || itemType == WeItemType.OrgFolderModel;
        miAddOrgFile.Visible = itemType == WeItemType.OrgFolderModel || itemType == WeItemType.OrganizationModel;

        miAddOrgRssFolder.Visible = itemType == WeItemType.OrganizationModel || itemType == WeItemType.OrgFolderModel || itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel || itemType == WeItemType.RssFolderModel;
        miAddRssChannel.Visible = itemType == WeItemType.RssFolderModel;
        miResyncChannel.Visible = itemType == WeItemType.RssChannelModel;
        miAddRssLinkedHtml.Visible = itemType == WeItemType.RssFolderModel || itemType == WeItemType.RssItemModel || itemType == WeItemType.RssLinkedHtmlModel;
        miResolveLink.Visible = itemType == WeItemType.RssItemModel || itemType == WeItemType.RssLinkedHtmlModel;
        miExtractLinks.Visible = itemType == WeItemType.RssItemModel || itemType == WeItemType.RssLinkedHtmlModel;

        miAddPattern.Visible = itemType == WeItemType.OrganizationModel || itemType == WeItemType.OrgFolderModel || itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel;
        miAddPatDimension.Visible = itemType == WeItemType.PatternModel;
        miAddPatDimOption.Visible = itemType == WeItemType.PatternDimensionModel;
        miGetNextDraw.Visible = itemType == WeItemType.PatternModel;

        miAddComfyOpFolder.Visible = ((int)itemType).IsFolderType();
        miAddComfyWorkflow.Visible = itemType == WeItemType.ComfyWorkflowFolderModel;
        miAddComfyWfParam.Visible = itemType == WeItemType.ComfyWorkflowTemplate;
        miAddComfyTodo.Visible = itemType == WeItemType.ComfyOperationsModel;
        miRelocateMedia.Visible = itemType == WeItemType.ComfyMediaFileModel;

        miAddProjectRoot.Visible = itemType == WeItemType.OrganizationModel || itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel;
        miAddSubProject.Visible = itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel;
        miAddGitHubRepo.Visible = itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel;
        miDoGitClone.Visible = itemType == WeItemType.GithubRepoModel && !isRepoCloned;
        miDoGitRefStatus.Visible = itemType == WeItemType.GithubRepoModel && isRepoCloned;
        miDoCheckout.Visible = itemType == WeItemType.GithubRepoBranchModel && isRepoCloned && !isBranchCurrentBranch;

        miAddRealm.Visible = itemType == WeItemType.OrganizationModel || itemType == WeItemType.OrgFolderModel || itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel;
        miAddStory.Visible = itemType == WeItemType.RealmModel;
        miAddScene.Visible = itemType == WeItemType.StoryModel;
        miAddBeat.Visible = itemType == WeItemType.SceneModel;
        miAddCallSheet.Visible = itemType == WeItemType.BeatModel;
        miAddCharacter.Visible = itemType == WeItemType.SceneModel || itemType == WeItemType.CallSheetModel || itemType == WeItemType.PerformanceModel;
        miAddPerformance.Visible = itemType == WeItemType.SceneModel;
        miAddObserved.Visible = itemType == WeItemType.PerformanceModel;
        miAddMusicAlbum.Visible = itemType == WeItemType.RealmModel;
        miAddMusicTrack.Visible = itemType == WeItemType.MusicAlbumModel;
        miAddLinkedOn.Visible = ((int)itemType).IsLinkedOnParent();

        miAddSolution.Visible = itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel;
        miAddSolutionImport.Visible = itemType == WeItemType.SolutionModel;
        miAddFile.Visible = itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel;
        miAddTestSuite.Visible = itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel;
        miRunTestSuite.Visible = itemType == WeItemType.TestSuiteModel;
        miAddLibrary.Visible = itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel;
        miAddDiModel.Visible = itemType == WeItemType.LibraryModel && !hasDiModel;
        miAddNamespace.Visible = itemType == WeItemType.LibraryModel || itemType == WeItemType.NamespaceModel;
        miAddClass.Visible = itemType == WeItemType.LibraryModel || itemType == WeItemType.NamespaceModel;
        miAddClassImport.Visible = itemType == WeItemType.ClassModel;
        miAddClassProp.Visible = itemType == WeItemType.ClassModel;
        miAddClassMethod.Visible = itemType == WeItemType.ClassModel;
        miAddClassMethodParam.Visible = itemType == WeItemType.ClassMethodModel;
        miAddEntity.Visible = itemType == WeItemType.LibraryModel || itemType == WeItemType.NamespaceModel;
        miAddEntityProperty.Visible = itemType == WeItemType.EntityClassModel;

        miAddGameRoom.Visible = itemType == WeItemType.OrganizationModel || itemType == WeItemType.OrgFolderModel || itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel;
        miAddChessGame.Visible = itemType == WeItemType.GameRoomModel;
        miAddArchive.Visible = itemType == WeItemType.OrganizationModel || itemType == WeItemType.OrgFolderModel || itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel;
        miReSyncArchive.Visible = itemType == WeItemType.AssetArchiveModel;

        miAddReplicaPolicy.Visible = itemType == WeItemType.AssetArchiveModel;
        miAddOffloadPolicy.Visible = itemType == WeItemType.AssetArchiveModel;
        miBuildPlan.Visible = itemType == WeItemType.ReplicaPolicyModel || itemType == WeItemType.OffloadPolicyModel;

        miAddSurvey.Visible = itemType == WeItemType.OrganizationModel || itemType == WeItemType.OrgFolderModel || itemType == WeItemType.ProjectFolderModel || itemType == WeItemType.RelativeFolderModel;
        miAddQuestion.Visible = itemType == WeItemType.SurveyModel;
        miAddOption.Visible = itemType == WeItemType.QuestionModel;

        miSepAddBottom.Visible = true;

        miMoveItemUp.Visible = _selectedNode.CanSwitchUp();
        miGenerate.Visible = isGeneratable;
        miSepGenBottom.Visible = isGeneratable;
        miEmptyDesk.Visible = (itemType == WeItemType.DeskModel) || (itemType == WeItemType.DeskLogModel);
        miDeleteItem.Enabled = true;

      }
    }

    private async void btnChangeDetected_Click(object sender, EventArgs e) {
      btnChangeDetected.Visible = false;
      miReloadTree_Click(sender, e);
    }

    private async void miReloadTree_Click(object sender, EventArgs e) {
      _appDataService.ClearCache();
      await _tree.ReloadAsync(_selectedNode);
    }

    #region Github handlers 
    private async void miAddGithubToken_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.GitHubCredentialModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddGithubToken(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add github token - error:" + ex.Message);
        MessageBox.Show($"Error adding github token: {ex.Message}", "Add Github Token Failed");
      }
    }

    private async void miAddGitHubRepo_Click(object sender, EventArgs e) {
      var selectedNode = tvKb.SelectedNode as ItemNode;
      if (selectedNode != null && selectedNode.Item != null) {
        var result = await _appDataService.CheckHasRepoInHeirarcy(selectedNode.Item.Id);
        if (result) {
          MessageBox.Show("A GitHub repository already exists in the hierarchy. Cannot add another one.", "Add GitHub Repository", MessageBoxButtons.OK, MessageBoxIcon.Warning);
          return;
        }

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.GithubRepoModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var remoteUrl = dlg.DbTableName;
          var credentialId = dlg.LookupItemId;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddGithubRepo(mediator, ".git", credentialId, remoteUrl);
          await Task.Delay(100);
          _appDataService.ClearCache();
          await _tree.ReloadAsync(_selectedNode);
        }
      }
    }
    private async void miDoGitClone_Click(object sender, EventArgs e) {
      try {
        if (tvKb.SelectedNode != null && tvKb.SelectedNode is ItemNode selectedNode && selectedNode.Item != null) {
          _selectedNode = selectedNode;
        } else {
          MessageBox.Show("Please select a GitHub repository node to clone.", "Git Clone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
          return;
        }
        ItemDto repoItem = _selectedNode.Item;
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var updatedRepoItem = await mediator.Send(new CloneGithubRepoCommand(_selectedNode.Item.Id));
        await Task.Delay(100);
        _appDataService.ClearCache();
        await _tree.ReloadAsync(_selectedNode);
        DoLogMessage($"GitHub repository '{repoItem.Name}' cloned successfully.");
      } catch (Exception ex) {
        var errorMsg = ex.Message;
        MessageBox.Show($"Error cloning GitHub repository: {errorMsg}", "Git Clone Failed");
        DoLogMessage($"Error cloning GitHub repository: {errorMsg}");
      }
      return;
    }

    private async void miDoGitRefStatus_Click(object sender, EventArgs e) {
      try {
        if (tvKb.SelectedNode != null && tvKb.SelectedNode is ItemNode selectedNode && selectedNode.Item != null) {
          _selectedNode = selectedNode;
        } else {
          MessageBox.Show("Please select a GitHub repository node to clone.", "Git Clone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
          return;
        }
        ItemDto repoItem = _selectedNode.Item;
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var updatedRepoItem = await mediator.Send(new RefreshGitStatusCommand(_selectedNode.Item.Id));
        await Task.Delay(100);
        _appDataService.ClearCache();
        await _tree.ReloadAsync(_selectedNode);
        DoLogMessage($"GitHub repository '{repoItem.Name}' status refreshed successfully.");
      } catch (Exception ex) {
        var errorMsg = ex.Message;
        MessageBox.Show($"Error refreshing GitHub repository status: {errorMsg}", "Git Refresh Status Failed");
        DoLogMessage($"Error refreshing GitHub repository status: {errorMsg}");
      }
      return;
    }

    private async void miDoCheckout_Click(object sender, EventArgs e) {
      try {
        if (tvKb.SelectedNode != null && tvKb.SelectedNode is ItemNode selectedNode && selectedNode.Item != null) {
          _selectedNode = selectedNode;
        } else {
          MessageBox.Show("Please select a GitHub repository node to clone.", "Git Clone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
          return;
        }
        ItemDto branchItem = _selectedNode.Item;
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var updatedRepoItem = await mediator.Send(new CheckoutBranchCommand(branchItem.Id));
        tvKb.SelectedNode = _selectedNode.Parent; // reset selected to the parent repo node
        await Task.Delay(100);
        _appDataService.ClearCache();
        await _tree.ReloadAsync(_selectedNode);
        DoLogMessage($"Checkout branch '{branchItem.Name}' completed successfully.");
      } catch (Exception ex) {
        var errorMsg = ex.Message;
        MessageBox.Show($"Error checking out branch: {errorMsg}", "Git Checkout Failed");
        DoLogMessage($"Error checking out branch: {errorMsg}");
      }
      return;
    }


    #endregion
    #region Main to do line handlers
    private async void miAddWorkGroup_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.WorkGroupModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddOrgWorkGroup(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add work group - error:" + ex.Message);
        MessageBox.Show($"Error adding work group: {ex.Message}", "Add Work Group Failed");
      }
    }

    private async void miAddOrgRole_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.DeskRoleModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddOrgDeskRole(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add project root - error:" + ex.Message);
        MessageBox.Show($"Error adding project: {ex.Message}", "Add Project Failed");
      }
    }

    private async void miAddDigitalOperator_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.DigitalOperatorModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddDigitalOperator(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add project root - error:" + ex.Message);
        MessageBox.Show($"Error adding project: {ex.Message}", "Add Project Failed");
      }
    }

    private async void miAddOrgDesk_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.DeskModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddDesk(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add desk - error:" + ex.Message);
        MessageBox.Show($"Error adding desk: {ex.Message}", "Add Desk Failed");
      }
    }

    private async void miAddDeskTodo_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.TodoModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddDeskTodo(mediator, newItemName, null, null);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add desk todo - error:" + ex.Message);
        MessageBox.Show($"Error adding desk todo: {ex.Message}", "Add Desk Todo Failed");
      }
    }

    private async void miAddForeachTodo_Click(object sender, EventArgs e) {
      try {

        using var dlg = new AddTodoForeachDialog(_serviceScopeFactory);
        var selectedNode = tvKb.SelectedNode;
        var selectedItem = (selectedNode as ItemNode)?.Item;
        if (selectedItem == null || selectedItem.ItemTypeId != (int)WeItemType.DeskModel) {
          MessageBox.Show("Selected item must be a desk to add a foreach todo.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
          return;
        }
        dlg.DeskId = selectedItem.Id;
        dlg.DeskName = selectedItem.Name;
        if (dlg.ShowDialog() == DialogResult.OK) {
          var foreachList = dlg.ForeachList.Split(Environment.NewLine, options: StringSplitOptions.RemoveEmptyEntries);
          var refId = dlg.RefId;
          var promptTemplate = "";
          foreach (var foreachItem in foreachList) {
            promptTemplate = dlg.PromptTemplate + Environment.NewLine + foreachItem;
            using var scope = _serviceScopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            await tvKb.AddDeskTodo(mediator, null, refId, promptTemplate);
            // add desk sets selection to new todo.  we need to move selection back to desk.
            if (_selectedNode != null) {
              tvKb.SelectedNode = _selectedNode.Parent;
            }
          }
        }
        await _tree.ReloadAsync(_selectedNode);

      } catch (Exception ex) {
        DoLogMessage("Failed to add desk todo - error:" + ex.Message);
        MessageBox.Show($"Error adding desk todo: {ex.Message}", "Add Desk Todo Failed");
      }
    }

    private async void miAddOrgFolder_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.OrgFolderModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddOrgFolder(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add org folder - error:" + ex.Message);
        MessageBox.Show($"Error adding folder: {ex.Message}", "Add Folder Failed");
      }
    }

    private async void miAddOrgFile_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.OrgFileModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddOrgFile(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add file - error:" + ex.Message);
        MessageBox.Show($"Error adding file: {ex.Message}", "Add File Failed");
      }
    }
    #endregion
    #region RSS handlers
    private async void miAddOrgRssFolder_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.RssFolderModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddRssFolder(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add RSS folder - error:" + ex.Message);
        MessageBox.Show($"Error adding RSS folder: {ex.Message}", "Add RSS Folder Failed");
      }
    }
    private async void miAddRssChannel_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.RssChannelModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var rssUrl = dlg.RssUrl;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddRssChannel(mediator, newItemName, rssUrl ?? "");
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add RSS channel - error:" + ex.Message);
        MessageBox.Show($"Error adding RSS channel: {ex.Message}", "Add RSS Channel Failed");
      }
    }
    private async void miResyncChannel_Click(object sender, EventArgs e) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await tvKb.RssResyncChannel(mediator);
        var selected = tvKb.SelectedNode as ItemNode;
        _appDataService.ClearCache();
        await _tree.ReloadAsync(_selectedNode);
      } catch (Exception ex) {
        DoLogMessage("Failed to resync RSS channel - error:" + ex.Message);
        MessageBox.Show($"Error resyncing RSS channel: {ex.Message}", "Resync RSS Channel Failed");
      }
    }

    private async void miAddRssLinkedHtml_Click(object sender, EventArgs e) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await tvKb.AddLinkedHtml(mediator, "New Linked HTML");
        var selected = tvKb.SelectedNode as ItemNode;
        _appDataService.ClearCache();
        await _tree.ReloadAsync(selected);
      } catch (Exception ex) {
        DoLogMessage("Failed to add Linked HTML - error:" + ex.Message);
        MessageBox.Show($"Error adding Linked HTML: {ex.Message}", "Add Linked HTML Failed");
      }
    }


    private async void miResolveLink_Click(object sender, EventArgs e) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await tvKb.RssResolveLink(mediator);
        var selected = tvKb.SelectedNode as ItemNode;
        _appDataService.ClearCache();
        await _tree.ReloadAsync(selected);
      } catch (Exception ex) {
        DoLogMessage("Failed to resolve RSS link - error:" + ex.Message);
        MessageBox.Show($"Error resolving RSS link: {ex.Message}", "Resolve RSS Link Failed");
      }
    }

    private async void miExtractLinks_Click(object sender, EventArgs e) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await tvKb.RssExtractLinks(mediator);
        _appDataService.ClearCache();
        var selected = tvKb.SelectedNode as ItemNode;
        await _tree.ReloadAsync(selected);
      } catch (Exception ex) {
        DoLogMessage("Failed to extract RSS links - error:" + ex.Message);
        MessageBox.Show($"Error extracting RSS links: {ex.Message}", "Extract RSS Links Failed");
      }
    }
    #endregion
    #region Pattern handlers
    private async void miAddPattern_Click(object sender, EventArgs e) {
      try {
        if (_selectedNode == null || _selectedNode.Item == null) {
          MessageBox.Show("No selected node to add pattern to.", "Add Pattern Failed");
          return;
        }
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.PatternModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddPattern(mediator, newItemName);
          await Task.Delay(100);
          _appDataService.ClearCache();
          await _tree.ReloadAsync(_selectedNode);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add pattern - error:" + ex.Message);
        MessageBox.Show($"Error adding pattern: {ex.Message}", "Add Pattern Failed");
      }
    }

    private async void miAddPatDimension_Click(object sender, EventArgs e) {
      try {
        if (_selectedNode == null || _selectedNode.Item == null) {
          MessageBox.Show("No selected node to add dimension to.", "Add Pattern Dimension Failed");
          return;
        }
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.PatternDimensionModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var options = dlg.DbTableName;  // use DbTableName to pass options if needed
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddPatDimension(mediator, newItemName, options != null ? options : "");
          await Task.Delay(100);
          _appDataService.ClearCache();
          await _tree.ReloadAsync(_selectedNode);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add pattern dimension - error:" + ex.Message);
        MessageBox.Show($"Error adding pattern dimension: {ex.Message}", "Add Pattern Dimension Failed");
      }
    }

    private async void miAddPatDimOption_Click(object sender, EventArgs e) {
      try {
        if (_selectedNode == null || _selectedNode.Item == null) {
          MessageBox.Show("No selected node to add option to.", "Add Pattern Option Failed");
          return;
        }
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.PatternOptionModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddPatDimOption(mediator, newItemName);
          await Task.Delay(100);
          _appDataService.ClearCache();
          await _tree.ReloadAsync(_selectedNode);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add pattern option - error:" + ex.Message);
        MessageBox.Show($"Error adding pattern option: {ex.Message}", "Add Pattern Option Failed");
      }
    }

    private async void miGetNextDraw_Click(object sender, EventArgs e) {
      try {
        if (_selectedNode == null || _selectedNode.Item == null) {
          MessageBox.Show("No selected node to get next draw for.", "Get Next Draw Failed");
          return;
        }

        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await tvKb.GetNextDraw(mediator, _defaultAppTodoId);
        await Task.Delay(100);
        _appDataService.ClearCache();
        await _tree.ReloadAsync(_selectedNode);

      } catch (Exception ex) {
        DoLogMessage("Failed to get next draw - error:" + ex.Message);
        MessageBox.Show($"Error getting next draw: {ex.Message}", "Get Next Draw Failed");
      }
    }

    #endregion

    #region Comfy handlers
    private async void miAddComfyWorkflow_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.ComfyWorkflowTemplate);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var ComfyExportApiForWorkflowFilePath = dlg.RssUrl;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddComfyWorkflow(mediator, newItemName, ComfyExportApiForWorkflowFilePath);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add comfy workflow - error:" + ex.Message);
        MessageBox.Show($"Error adding comfy workflow: {ex.Message}", "Add Comfy Workflow Failed");
      }
    }

    private async void miAddComfyWfParam_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.ComfyWfParamModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddComfyWfParam(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add comfy workflow parameter - error:" + ex.Message);
        MessageBox.Show($"Error adding comfy workflow parameter: {ex.Message}", "Add Comfy Workflow Parameter Failed");
      }
    }

    private async void miAddComfyOpFolder_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.ComfyOperationsModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddComfyOpFolder(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add comfy operations folder - error:" + ex.Message);
        MessageBox.Show($"Error adding comfy operations folder: {ex.Message}", "Add Comfy Operations Folder Failed");
      }
    }

    private async void miAddComfyTodo_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.ComfyOpTodoModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var workflowId = dlg.LookupItemId ?? 0;
          if (workflowId == 0) {
            throw new Exception("Workflow ID is required to add a Comfy Todo.");
          }
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddComfyTodo(mediator, newItemName, workflowId);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add comfy todo - error:" + ex.Message);
        MessageBox.Show($"Error adding comfy todo: {ex.Message}", "Add Comfy Todo Failed");
      }
    }

    private async void miRelocateMedia_Click(object sender, EventArgs e) {
      using var scope = _serviceScopeFactory.CreateScope();
      var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var selectedNode = tvKb.SelectedNode as ItemNode;
      if (selectedNode == null || selectedNode.Item == null) {
        MessageBox.Show("Please select a media file node to relocate.", "Relocate Media", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }
      try {
        await mediator.Send(new RelocateMediaToParentsPathCommand(selectedNode.Item.Id));
        _appDataService.RemoveCacheItem(selectedNode.Item.Id);
        await _tree.ReloadAsync(selectedNode);
        //MessageBox.Show("Media file relocated successfully.", "Relocate Media", MessageBoxButtons.OK, MessageBoxIcon.Information);
      } catch (Exception ex) {
        MessageBox.Show($"Error relocating media file: {ex.Message}", "Relocate Media Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }
    #endregion
    #region project handlers
    private async void miAddProjectRoot_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.ProjectFolderModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddProjectRoot(mediator, newItemName, edAppDefaultFolder.Text);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add project root - error:" + ex.Message);
        MessageBox.Show($"Error adding project: {ex.Message}", "Add Project Failed");
      }
    }
    private async void miAddSubProject_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.RelativeFolderModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddSubFolder(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add subfolder - error:" + ex.Message);
        MessageBox.Show($"Error adding folder: {ex.Message}", "Add Folder Failed");
      }
    }
    private async void miAddFile_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.FileMdModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var fileType = dlg.NewFileType;
          if (fileType != null) {
            using var scope = _serviceScopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            switch (fileType) {
              case WeItemType.FileMdModel:
                await tvKb.AddMdFile(mediator, newItemName, "");
                break;
              case WeItemType.FileHtmlModel:
                await tvKb.AddHtmlFile(mediator, newItemName, "");
                break;
              case WeItemType.FileConfigModel:
                await tvKb.AddConfigFile(mediator, newItemName, "");
                break;
              default:
                break;
            }
          }
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add file - error:" + ex.Message);
        MessageBox.Show($"Error adding file: {ex.Message}", "Add File Failed");
      }
    }
    #endregion    
    #region Storytime handlers
    private async void miAddRealm_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewStorytimeItemDetailsDialog(_serviceScopeFactory, WeItemType.RealmModel, tvKb);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var newItemDesc = dlg.Description;
          var tone = dlg.Tone ?? "";
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddRealm(mediator, newItemName, newItemDesc, tone);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add realm - error: " + ex.Message);
        MessageBox.Show($"Error adding realm: {ex.Message}", "Add Realm failed");
      }
    }

    private async void miAddStory_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewStorytimeItemDetailsDialog(_serviceScopeFactory, WeItemType.StoryModel, tvKb);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var newItemDesc = dlg.Description;
          int povId = dlg.PovTypeId ?? (int)WeItemType.PovUndefined;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddStory(mediator, _defaultAppTodoId, newItemName, newItemDesc, povId, dlg.TargetSceneCount);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add story - error: " + ex.Message);
        MessageBox.Show($"Error adding story: {ex.Message}", "Add Story failed");
      }
    }

    private async void miAddScene_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewStorytimeItemDetailsDialog(_serviceScopeFactory, WeItemType.SceneModel, tvKb);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var newItemDesc = dlg.Description;
          int povId = dlg.PovTypeId ?? (int)WeItemType.PovUndefined;
          var entryState = dlg.EntryState ?? "";
          var exitState = dlg.ExitState ?? "";
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddScene(mediator, _defaultAppTodoId, newItemName, newItemDesc, povId, entryState, exitState);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add scene - error: " + ex.Message);
        MessageBox.Show($"Error adding scene: {ex.Message}", "Add Scene failed");
      }
    }

    private async void miAddBeat_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewStorytimeItemDetailsDialog(_serviceScopeFactory, WeItemType.BeatModel, tvKb);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var newItemDesc = dlg.Description;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddBeat(mediator, _defaultAppTodoId, newItemName, newItemDesc);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add beat - error: " + ex.Message);
        MessageBox.Show($"Error adding beat: {ex.Message}", "Add Beat failed");
      }
    }

    private async void miAddCallSheet_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewStorytimeItemDetailsDialog(_serviceScopeFactory, WeItemType.CallSheetModel, tvKb);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var newItemDesc = dlg.Description;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddCallSheet(mediator, _defaultAppTodoId, newItemName, newItemDesc);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add call sheet - error: " + ex.Message);
        MessageBox.Show($"Error adding call sheet: {ex.Message}", "Add Call Sheet failed");
      }
    }

    private async void miAddCharacter_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewStorytimeItemDetailsDialog(_serviceScopeFactory, WeItemType.CharacterModel, tvKb);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var newItemDesc = dlg.Description;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddCharacter(mediator, newItemName, newItemDesc);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add character - error: " + ex.Message);
        MessageBox.Show($"Error adding character: {ex.Message}", "Add Character failed");
      }
    }

    private async void miAddPerformance_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewStorytimeItemDetailsDialog(_serviceScopeFactory, WeItemType.PerformanceModel, tvKb);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var newItemDesc = dlg.Description;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddPerformance(mediator, newItemName, newItemDesc);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add performance - error: " + ex.Message);
        MessageBox.Show($"Error adding performance: {ex.Message}", "Add Performance failed");
      }
    }

    private async void miAddObserved_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewStorytimeItemDetailsDialog(_serviceScopeFactory, WeItemType.ObservationModel, tvKb);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var newItemDesc = dlg.Description;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddObserved(mediator, _defaultAppTodoId, newItemName, newItemDesc);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add observed - error: " + ex.Message);
        MessageBox.Show($"Error adding observed: {ex.Message}", "Add Observed failed");
      }
    }

    private async void miAddMusicAlbum_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewStorytimeItemDetailsDialog(_serviceScopeFactory, WeItemType.MusicAlbumModel, tvKb);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var newItemDesc = dlg.Description;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddMusicAlbum(mediator, newItemName, newItemDesc);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add music album - error: " + ex.Message);
        MessageBox.Show($"Error adding music album: {ex.Message}", "Add Music Album failed");
      }
    }

    private async void miAddMusicTrack_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewStorytimeItemDetailsDialog(_serviceScopeFactory, WeItemType.AlbumTrackModel, tvKb);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var newItemDesc = dlg.Description;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddAlbumTrack(mediator, newItemName, newItemDesc);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add music track - error: " + ex.Message);
        MessageBox.Show($"Error adding music track: {ex.Message}", "Add Music Track failed");
      }
    }

    private async void miAddLinkedOn_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewStorytimeItemDetailsDialog(_serviceScopeFactory, WeItemType.LinkedOnModel, tvKb);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var newItemDesc = dlg.Description;
          var newItemLinkUrl = dlg.LinkUrl;
          var newItemLinkIconUrl = dlg.LinkIconUrl;
          var newItemLinkEmbed = dlg.LinkEmbed;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddLinkedOn(mediator, newItemName, newItemLinkUrl, newItemLinkEmbed, newItemLinkIconUrl);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add linked on - error: " + ex.Message);
        MessageBox.Show($"Error adding linked on: {ex.Message}", "Add Linked On failed");
      }
    }


    #endregion

    #region Solution handlers
    private async void miAddSolution_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.SolutionModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddSolution(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add solution - error: " + ex.Message);
        MessageBox.Show($"Error adding solution: {ex.Message}", "Add Solution failed");
      }
    }
    private async void miAddSolutionImport_Click(object sender, EventArgs e) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await tvKb.AddSolutionImport(mediator);
      } catch (Exception ex) {
        DoLogMessage("Failed to add solution import - error: " + ex.Message);
        MessageBox.Show($"Error adding solution import: {ex.Message}", "Add Solution failed");
      }
    }

    private async void miAddTestSuite_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.TestSuiteModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var newItemFilePath = dlg?.RemoteUrl ?? "";
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddTestSuite(mediator, newItemName, newItemFilePath);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add test suite - error: " + ex.Message);
        MessageBox.Show($"Error adding test suite: {ex.Message}", "Add Test Suite failed");
      }
    }

    private async void miRunTestSuite_Click(object sender, EventArgs e) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await tvKb.RunTestSuite(mediator);
      } catch (Exception ex) {
        DoLogMessage("Failed to run test suite - error: " + ex.Message);
        MessageBox.Show($"Error running test suite: {ex.Message}", "Run Test Suite failed");
      }
    }

    private async void miAddLibrary_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.LibraryModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddLibrary(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add library - error:" + ex.Message);
        MessageBox.Show($"Error adding library: {ex.Message}", "Add Library Failed");
      }
    }

    private async void miAddDiModel_Click(object sender, EventArgs e) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await tvKb.AddDiModel(mediator);
      } catch (Exception ex) {
        DoLogMessage("Failed to add DI model - error:" + ex.Message);
        MessageBox.Show($"Error adding DI model: {ex.Message}", "Add DI Model Failed");
      }
    }
    private async void miAddNamespace_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.NamespaceModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddNamespaceModel(mediator, newItemName);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add namespace model - error:" + ex.Message);
        MessageBox.Show($"Error adding namespace model: {ex.Message}", "Add Namespace Model Failed");
      }
    }
    private async void miAddClass_Click(object sender, EventArgs e) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.ClassModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          await tvKb.AddClassModel(mediator, newItemName);
        }


      } catch (Exception ex) {
        DoLogMessage("Failed to add class model - error:" + ex.Message);
        MessageBox.Show($"Error adding class model: {ex.Message}", "Add Class Model Failed");
      }
    }
    private async void miAddClassImport_Click(object sender, EventArgs e) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await tvKb.AddClassImportModel(mediator);
      } catch (Exception ex) {
        DoLogMessage("Failed to add class Import - error:" + ex.Message);
        MessageBox.Show($"Error adding class import: {ex.Message}", "Add Class Import Failed");
      }
    }
    private async void miAddClassProp_Click(object sender, EventArgs e) {
      try {
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.ClassPropertyModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          int? newItemTypeId = dlg.NewDataType.HasValue ? (int?)dlg.NewDataType.Value : null;
          int? newItemClassId = dlg.LookupItemId;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddClassPropModel(mediator, newItemName, newItemTypeId, newItemClassId);
        }
      } catch (Exception ex) {
        DoLogMessage("Failed to add class property - error:" + ex.Message);
        MessageBox.Show($"Error adding class property: {ex.Message}", "Add Class Property Failed");
      }
    }
    private async void miAddClassMethod_Click(object sender, EventArgs e) {
      try {
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.ClassMethodModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          bool? isAsync = dlg.IsAsync;
          int? returnTypeId = dlg.NewDataType.HasValue ? (int?)dlg.NewDataType.Value : null;
          int? returnClassId = dlg.LookupItemId;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddClassMethodModel(mediator, newItemName, isAsync, returnTypeId, returnClassId);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add class method - error:" + ex.Message);
        MessageBox.Show($"Error adding class method: {ex.Message}", "Add Class Method Failed");
      }
    }
    private async void miAddClassMethodParam_Click(object sender, EventArgs e) {
      try {
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.ClassMethodParameterModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          int? paramTypeId = dlg.NewDataType.HasValue ? (int?)dlg.NewDataType.Value : null;
          int? paramClassId = dlg.LookupItemId;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddClassMethodParameterModel(mediator, newItemName, paramTypeId, paramClassId);
        }
      } catch (Exception ex) {
        DoLogMessage("Failed to add class method parameter - error:" + ex.Message);
        MessageBox.Show($"Error adding class method parameter: {ex.Message}", "Add Class Method Parameter Failed");
      }
    }

    private async void miAddEntity_Click(object sender, EventArgs e) {
      try {
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.EntityClassModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var className = dlg.ItemName;
          var dbTableName = dlg.DbTableName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddEntityClassModel(mediator, className, dbTableName);
        }
      } catch (Exception ex) {
        DoLogMessage("Failed to add entity - error:" + ex.Message);
        MessageBox.Show($"Error adding entity: {ex.Message}", "Add Entity Failed");
      }
    }

    private async void miAddEntityProperty_Click(object sender, EventArgs e) {
      try {
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.EntityPropertyModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          bool isNavigation = dlg.IsNav;
          var propertyName = dlg.ItemName;
          var propertyType = dlg.NewDataType;
          var entityId = dlg.LookupItemId;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddEntityPropertyModel(mediator, propertyName, (int?)propertyType, isNavigation, entityId);
        }
      } catch (Exception ex) {
        DoLogMessage("Failed to add entity property - error:" + ex.Message);
        MessageBox.Show($"Error adding entity property: {ex.Message}", "Add Entity Property Failed");
      }
    }

    #endregion
    #region Game handlers
    private async void miAddGameRoom_Click(object sender, EventArgs e) {
      try {
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.GameRoomModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddGameRoomModel(mediator, newItemName);
        }
      } catch (Exception ex) {
        DoLogMessage("Failed to add game room model - error:" + ex.Message);
        MessageBox.Show($"Error adding game room model: {ex.Message}", "Add Game Room Model Failed");
      }
    }

    private async void miAddChessGame_Click(object sender, EventArgs e) {
      try {
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.ChessGameModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddChessGameModel(mediator, newItemName);
        }
      } catch (Exception ex) {
        DoLogMessage("Failed to add chess game model - error:" + ex.Message);
        MessageBox.Show($"Error adding chess game model: {ex.Message}", "Add Chess Game Model Failed");
      }
    }
    #endregion
    #region Archive handlers
    private async void miAddArchive_Click(object sender, EventArgs e) {
      try {
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.AssetArchiveModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddAssetArchiveModel(mediator, newItemName);
        }
      } catch (Exception ex) {
        DoLogMessage("Failed to add asset archive model - error:" + ex.Message);
        MessageBox.Show($"Error adding asset archive model: {ex.Message}", "Add Asset Archive Model Failed");
      }
    }

    private void miReSyncArchive_Click(object sender, EventArgs e) {
      var selectedNode = tvKb.SelectedNode as ItemNode;
      var selectedItem = selectedNode?.Item;
      if (selectedItem == null || selectedItem.ItemTypeId != (int)WeItemType.AssetArchiveModel) {
        MessageBox.Show("Please select an Asset Archive node to re-sync.", "Re-Sync Asset Archive Model", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }
      try {

        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        using var dlg = new ArchiveProgressDlg(mediator, selectedItem, CancellationToken.None);
        dlg.ShowDialog(this);

      } catch (Exception ex) {
        DoLogMessage("Failed to re-sync asset archive model - error:" + ex.Message);
        MessageBox.Show($"Error re-syncing asset archive model: {ex.Message}", "Re-Sync Asset Archive Model Failed");
      }

      DoLogMessage("Re-synced asset archive model finished.");

    }

    private async void miAddReplicaPolicy_Click(object sender, EventArgs e) {
      try {
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.ReplicaPolicyModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddReplicaPolicyModel(mediator, newItemName);
        }
      } catch (Exception ex) {
        DoLogMessage("Failed to add replica policy model - error:" + ex.Message);
        MessageBox.Show($"Error adding replica policy model: {ex.Message}", "Add Replica Policy Model Failed");
      }
    }

    private async void miAddOffloadPolicy_Click(object sender, EventArgs e) {
      try {
        using var dlg = new GetNewItemDetailsDialog(_serviceScopeFactory, WeItemType.OffloadPolicyModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddOffloadPolicyModel(mediator, newItemName);
        }
      } catch (Exception ex) {
        DoLogMessage("Failed to add offload policy model - error:" + ex.Message);
        MessageBox.Show($"Error adding offload policy model: {ex.Message}", "Add Offload Policy Model Failed");
      }
    }

    private async void miBuildPlan_Click(object sender, EventArgs e) {
      var selectedNode = tvKb.SelectedNode as ItemNode;
      var selectedItem = selectedNode?.Item;
      if (selectedItem == null || (
        selectedItem.ItemTypeId != (int)WeItemType.ReplicaPolicyModel
        && selectedItem.ItemTypeId != (int)WeItemType.OffloadPolicyModel
      )) {
        MessageBox.Show("Please select a Replica Policy or Offload Policy node to re-sync.", "Re-Sync Asset Archive Model", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        if (selectedItem.ItemTypeId == (int)WeItemType.ReplicaPolicyModel) {
          var plan = await mediator.Send(new BuildPlanReplicaCommand(selectedItem.Id));
          if (plan == null) {
            MessageBox.Show($"BuildPlan returned null item '{selectedItem.Name}'.", "Build Replica Plan Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
          }
          if (!plan.Success) {
            MessageBox.Show($"Failed to build Replica Plan for item '{selectedItem.Name}': {plan.Message}", "Build Replica Plan Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
          }
          var lineCount = plan.PlanSummary.Count();
          while (lineCount > 0) {
            lineCount--;
            DoLogMessage(plan.PlanSummary[lineCount]);
          }
          MessageBox.Show($"Replica Plan built successfully:\n{plan}", "Build Replica Plan", MessageBoxButtons.OK, MessageBoxIcon.Information);
        } else if (selectedItem.ItemTypeId == (int)WeItemType.OffloadPolicyModel) {
          MessageBox.Show($"Feature not implemented yet", "Build Offload Plan", MessageBoxButtons.OK, MessageBoxIcon.Information);
          //  var plan = await mediator.Send(new BuildOffloadPlanCommand(selectedItem.Id));
          //  MessageBox.Show($"Offload Plan built successfully:\n{plan}", "Build Offload Plan", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to build plan - error:" + ex.Message);
        MessageBox.Show($"Error building plan: {ex.Message}", "Build Plan Failed");
      }

    }

    #endregion
    #region Survey handlers

    private async void miAddSurvey_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewSurveyItemDetailsDialog(_serviceScopeFactory, WeItemType.SurveyModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var newItemName = dlg.ItemName;
          var version = dlg.Version;
          var refItem = dlg.LookupItemId ?? 0;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddSurvey(mediator, newItemName, version, refItem);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add survey - error: " + ex.Message);
        MessageBox.Show($"Error adding survey: {ex.Message}", "Add Survey failed");
      }
    }

    private async void miAddQuestion_Click(object sender, EventArgs e) {
      try {

        using var dlg = new GetNewSurveyItemDetailsDialog(_serviceScopeFactory, WeItemType.QuestionModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var questionNumber = dlg.QuestionNumber;
          var questionType = dlg.QuestionTypeId;
          var questionText = dlg.QuestionText;
          var questionRequired = dlg.QuestionRequired;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddQuestion(mediator, questionNumber, questionType, questionText, questionRequired);
        }

      } catch (Exception ex) {
        DoLogMessage("Failed to add survey - error: " + ex.Message);
        MessageBox.Show($"Error adding survey: {ex.Message}", "Add Survey failed");
      }
    }

    private async void miAddOption_Click(object sender, EventArgs e) {
      try {
        using var dlg = new GetNewSurveyItemDetailsDialog(_serviceScopeFactory, WeItemType.OptionModel);
        if (dlg.ShowDialog() == DialogResult.OK) {
          var optionNumber = dlg.QuestionNumber;
          var optionText = dlg.QuestionText;
          var score = dlg.Score.AsInt();
          var nextQuestionId = 0;
          var endSurvey = dlg.EndsSurvey;
          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.AddOption(mediator, optionNumber, optionText, score, nextQuestionId, endSurvey);
        }
      } catch (Exception ex) {
        DoLogMessage("Failed to add survey - error: " + ex.Message);
        MessageBox.Show($"Error adding survey: {ex.Message}", "Add Survey failed");
      }
    }

    #endregion
    #region Item handlers

    private async void miDuplicateItem_Click(object sender, EventArgs e) {
      try {
        var itemName = _selectedNode?.Item?.Name ?? "";
        if (MessageBox.Show($"Are you sure you want to duplicate the item '{itemName}'?", "Confirm Duplicate", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {

          using var scope = _serviceScopeFactory.CreateScope();
          var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
          await tvKb.DuplicateItem(mediator);

        }
      } catch (Exception ex) {
        DoLogMessage("Failed to duplicate item - error:" + ex.Message);
        MessageBox.Show($"Error duplicating item: {ex.Message}", "Duplicate Item Failed");
      }
    }
    private async void miMoveItemUp_Click(object sender, EventArgs e) {
      if (_selectedNode == null || _selectedNode.Parent == null) { return; }
      var parentNode = _selectedNode.Parent as ItemNode;
      if (parentNode == null) { return; }
      var siblings = parentNode.Nodes.OfType<ItemNode>().ToList();
      var index = siblings.IndexOf(_selectedNode);
      var index2 = index - 1;
      if (index2 < 0) { return; }
      var siblingNode = siblings[index2];

      var item1 = _selectedNode.Relation!.Rank;
      var item2 = siblingNode.Relation!.Rank;
      if (item1 == item2) {
        item2++;
      }

      _selectedNode.Relation.Rank = item2;
      await _appDataService.UpdateRelationAsync(_selectedNode.Relation);

      siblingNode.Relation.Rank = item1;
      await _appDataService.UpdateRelationAsync(siblingNode.Relation);
      await _tree.ReloadAsync(_selectedNode);
      if (tvKb.SelectedNode != null && (tvKb.SelectedNode.Nodes.Count) > _selectedNode.Index - 1) {
        tvKb.SelectedNode = tvKb.SelectedNode.Nodes[_selectedNode.Index - 1];
      }

    }

    private void miDeleteItem_Click(object sender, EventArgs e) {
      var itemNode = _selectedNode;
      if (itemNode == null || itemNode.Item == null) return;
      DialogResult dlgResult = DialogResult.Yes;
      if (itemNode.Item.Relations.Count > 0) {
        dlgResult = MessageBox.Show($"Are you sure you want to delete '{itemNode.Item.Name}'? This action cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
      }
      if (dlgResult == DialogResult.Yes) {
        _appDataService.DeleteItemAsync(itemNode.Item.Id);
        var parentNode = itemNode.Parent;
        tvKb.SelectedNode = parentNode;  // this sets the selected node.
        tvKb.Nodes.Remove(itemNode);
      }
    }

    private async void miRemoveCompletedTodo_Click(object sender, EventArgs e) {
      var itemNode = _selectedNode;
      if (itemNode == null || itemNode.Item == null) return;

      if (itemNode.Item.ItemTypeId != (int)WeItemType.DeskModel) {
        var dlgError = MessageBox.Show("Selected item is not a Desk. Please select a Desk item to remove its completed todos.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }

      var needsRefresh = false;
      var item = itemNode.Item;
      foreach (var relation in item.Relations.ToList()) {
        if (relation.RelatedItemTypeId == (int)WeItemType.TodoModel && relation.RelatedItemId.HasValue) {
          var todoItem = await _appDataService.GetItemById(relation.RelatedItemId.Value);
          if (todoItem != null) {
            var statusProp = todoItem.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
            if (statusProp != null) {
              int completeStatusId = (int)WeItemType.TodoCompleteForward;
              if (statusProp.Value.AsInt() == completeStatusId) {
                await _appDataService.ArchiveItemAsync(todoItem.Id, true);
                needsRefresh = true;
              }
            }
          }
        }
      }

      if (needsRefresh) {
        await _tree.ReloadAsync(_selectedNode);
      }


    }

    private async void miEmptyDesk_Click(object sender, EventArgs e) {
      var itemNode = _selectedNode;
      if (itemNode == null || itemNode.Item == null) return;

      if (itemNode.Item.ItemTypeId != (int)WeItemType.DeskModel && itemNode.Item.ItemTypeId != (int)WeItemType.DeskLogModel) {
        var dlgError = MessageBox.Show("Selected item is not a Desk. Please select a Desk item to remove its completed todos.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }

      var humanTodoKey = _sessionDetails!.HarnessId.GetHumanTodoKey();
      var skipTodo = _settings[humanTodoKey]?.Value.AsInt();

      var needsRefresh = false;
      var item = itemNode.Item;
      foreach (var relation in item.Relations.ToList()) {
        if (relation.RelatedItemTypeId == (int)WeItemType.TodoModel && relation.RelatedItemId.HasValue && skipTodo != relation.RelatedItemId.Value) {
          var todoItem = await _appDataService.GetItemById(relation.RelatedItemId.Value);
          if (todoItem != null) {
            await _appDataService.ArchiveItemAsync(todoItem.Id, true);
            needsRefresh = true;
          }
        }
      }

      if (needsRefresh) {
        await _tree.ReloadAsync(_selectedNode);
      }
    }

    #endregion
    #endregion

    #region Application Swarm Configure
    private SwarmNode? _swarmNode;
    private bool _swarmBusy;
    private bool _closeReady;
    private async void cbJoinSwarm_CheckedChanged(object sender, EventArgs e) {
      if (_swarmBusy) return;                       // guards the revert below from re-entering
      _swarmBusy = true;
      cbJoinSwarm.Enabled = false;
      try {
        if (cbJoinSwarm.Checked) await JoinSwarmAsync();
        else await LeaveSwarmAsync();
      } catch (Exception ex) {
        DoLogMessage($"Swarm failed: {ex.Message}");
        await LeaveSwarmAsync();                    // clean up a half-started node
        cbJoinSwarm.Checked = false;
      } finally {
        cbJoinSwarm.Enabled = true; _swarmBusy = false;
      }
    }

    private async Task JoinSwarmAsync() {
      if (_sessionDetails == null) throw new InvalidOperationException("App gateway session not created yet.");
      var node = new SwarmNode(_registry, _sessionDetails, Dns.GetHostName(), SwarmLines.All); // UI thread → captures SyncContext
      node.LineStateChanged += OnSwarmLineState;
      node.PeerJoined += OnSwarmPeerJoined;
      node.PeerLeft += OnSwarmPeerLeft;
      node.ViewChanged += RefreshStartButtons;
      node.Log += DoLogMessage;
      node.ViewChanged += MarkSwarmDirty;
      node.PeerJoined += _ => MarkSwarmDirty();
      _swarmNode = node;                            // assign before start so Leave can dispose a partial start
      await node.SetLineAsync(SwarmLines.Main, _engineRunning || _isRunning);
      await node.SetLineAsync(SwarmLines.Comfy, _comfyEngineRunning || _isComfyEngineRunning);
      await node.StartAsync();
      lbSwarmConStatus.Text = $"Swarm: port {node.Port}";
      DoLogMessage("Join swarm completes.");
      RefreshStartButtons();
      tSwarm.Enabled = true;
    }

    private async Task LeaveSwarmAsync() {
      tSwarm.Enabled = false;
      var node = _swarmNode;
      _swarmNode = null;
      if (node is null) return;
      node.LineStateChanged -= OnSwarmLineState;
      node.PeerJoined -= OnSwarmPeerJoined;
      node.PeerLeft -= OnSwarmPeerLeft;
      node.ViewChanged -= RefreshStartButtons;
      node.Log -= DoLogMessage;
      node.ViewChanged -= MarkSwarmDirty;
      node.PeerJoined -= _ => MarkSwarmDirty();
      await node.DisposeAsync();                    // RemoveAsync + close peers + stop Kestrel
      lbSwarmConStatus.Text = "Swarm: off";
      DoLogMessage("Leave swarm completes.");
      RefreshStartButtons();
      lvActiveSwarm.Items.Clear();
      lvActiveSwarm.Groups.Clear();
    }

    private void OnSwarmPeerJoined(PeerInfo info) {
      DoLogMessage($"Peer joined: session {info.HarnessAppSessionId} at {info.Address}:{info.Port}");
    }

    private void OnSwarmPeerLeft(int sessionId) {
      DoLogMessage($"Peer left: session {sessionId}");
    }

    private void OnSwarmLineState(LineState s) {
      var who = s.HarnessAppSessionId == _swarmNode?.GatewaySessionId ? "self" : $"session {s.HarnessAppSessionId}";
      if (!btnChangeDetected.Visible) {
        btnChangeDetected.Visible = true;
      }
      DoLogMessage($"Line {s.Line} {(s.Running ? "On" : "Off")} ({who}, machine {s.MachineName})");
    }

    private void RefreshStartButtons() {
      if (_swarmNode is null) {
        btnTestLine.Enabled = false;
        btnTestLine.Text = "Test Line";
        btnStartStop.Enabled = !_isStopping;
        btnAttemptComfyTodo.Enabled = !_isComfyStopping;
        return;
      }
      var free = _swarmNode.IsMachineFree();
      bool Can(string line) => _swarmNode.IsRunningHere(line) || free;

      var testHere = _swarmNode.IsRunningHere(SwarmLines.MainTest);
      btnTestLine.Enabled = Can(SwarmLines.MainTest);
      btnTestLine.Text = testHere ? "Stop Test" : "Test Line";

      btnStartStop.Enabled = !_isStopping && Can(SwarmLines.Main);
      if (tabControl1.SelectedTab == tpMain && tcMainSchedule.SelectedTab == tpSchedule) {
        ReloadSchedules();
      } else if (tabControl1.SelectedTab == tpComfy) {
        tcComfyScheduleSwitch_SelectedIndexChanged(this, new EventArgs());
      }

      btnAttemptComfyTodo.Enabled = !_isComfyStopping && Can(SwarmLines.Comfy);

      var h = _swarmNode.MachineHolder();
      lbSwarmConStatus.Text = h is null ? $"Swarm: port {_swarmNode.Port} · idle"
        : $"Swarm: port {_swarmNode.Port} · {h.Line} on session {h.HarnessAppSessionId}";
      if (!btnChangeDetected.Visible) {
        btnChangeDetected.Visible = true;
      }
    }

    #endregion

    #region Settings Tab

    private bool _settingDefaultFolderDirty = true;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool SettingDefaultFolderDirty {
      get { return _settingDefaultFolderDirty; }
      set {
        _settingDefaultFolderDirty = value;
        btnSaveDefaultFolder.Visible = value;
        btnCancelAppDefaultF.Visible = value;
      }
    }
    private void edAppDefaultFolder_TextChanged(object sender, EventArgs e) {
      if (this.InvokeRequired) {
        this.Invoke(new Action(() => edAppDefaultFolder_TextChanged(sender, e)));
      } else {
        SettingDefaultFolderDirty = true;
      }
    }

    private void btnSaveDefaultFolder_Click(object sender, EventArgs e) {
      if (this.InvokeRequired) {
        this.Invoke(new Action(() => btnSaveDefaultFolder_Click(sender, e)));
      } else {
        var setting = _settings[Cx.ApsDefaultFolder];
        if (setting == null) {
          setting = new AppSetting { Key = Cx.ApsDefaultFolder, Value = edAppDefaultFolder.Text };
          _settings[Cx.ApsDefaultFolder] = setting;
        } else {
          setting.Value = edAppDefaultFolder.Text;
          _settings[Cx.ApsDefaultFolder] = setting;
        }
        SettingDefaultFolderDirty = false;
      }
    }

    private void btnCancelAppDefaultF_Click(object sender, EventArgs e) {
      if (this.InvokeRequired) {
        this.Invoke(new Action(() => btnCancelAppDefaultF_Click(sender, e)));
      } else {
        var aDefaultFolder = _settings[Cx.ApsDefaultFolder];
        if (aDefaultFolder != null && !string.IsNullOrEmpty(aDefaultFolder.Value)) {
          edAppDefaultFolder.Text = aDefaultFolder.Value;
        } else {
          edAppDefaultFolder.Text = WeaverExt.AppProjectsPath;
        }
        SettingDefaultFolderDirty = false;
      }
    }

    private void btnAppDefaultFolderBrowse_Click(object sender, EventArgs e) {
      var defFolder = edAppDefaultFolder.Text;
      using (var fbd = new FolderBrowserDialog()) {
        fbd.Description = "Select default folder for projects and files";
        fbd.SelectedPath = Directory.Exists(defFolder) ? defFolder : WeaverExt.AppProjectsPath;
        if (fbd.ShowDialog() == DialogResult.OK) {
          edAppDefaultFolder.Text = fbd.SelectedPath;
        }
      }
    }

    private bool _showPkgInLib = false;
    private async void cbShowPkgInLib_CheckedChanged(object sender, EventArgs e) {
      _showPkgInLib = cbShowPkgInLib.Checked;
      await _tree.RefreshAsync(false);
    }

    private bool _showSessions = false;
    private async void cbShowSessions_CheckedChanged(object sender, EventArgs e) {
      _showSessions = cbShowSessions.Checked;
      await _tree.RefreshAsync(false);
    }

    private async void btnImportOrgDocs_Click(object sender, EventArgs e) {
      using (var fbd = new ImportOrgDocsDialog()) {
        var orgItemId = _sessionDetails?.OrganizationId ?? 0;
        if (orgItemId == 0) { return; } // no session?
        if (_itemCache.TryGetValue(orgItemId, out var orgItem)) {
          if (orgItem != null && orgItem.Item != null) {
            var rootFolder = orgItem.Item.Properties.FirstOrDefault(p => p.Name == Cx.ItRootFolder)?.Value ?? "";
            fbd.OrgRootFileName = Path.Combine(rootFolder, Cx.AppOrgExport); ;
          }
        }
        List<string> deskList = new List<string>();
        if (fbd.ShowDialog() == DialogResult.OK) {
          var resultList = fbd.FinalRelToFullPathDict;
          foreach (var key in resultList.Keys) {
            string relPath = key;
            string fullPath = resultList[key];

            string fileExt = Path.GetExtension(fullPath).ToLower();
            bool isOrgDoc = fileExt == ".md" || fileExt == ".txt";
            bool isDigitalOperator = fileExt == ".json" && fullPath.Contains(Cx.AppTeamFolder);
            bool isDesk = fileExt == ".json" && fullPath.Contains(Cx.AppWorkGroupFolder);
            bool isRole = fileExt == ".json" && fullPath.Contains(Cx.AppDeskRolesFolder);

            if (isOrgDoc || isDigitalOperator || isRole || isDesk) {
              var result = await _appDataService.ImportOrgDoc(fullPath, relPath, false);
              if (!result.IsSuccess) {
                DoLogMessage($"Failed to import {relPath} - error: {result.Message}");
              }
              if (isDesk) {
                deskList.Add(relPath);
              }
            }
          }

          foreach (var deskRelPath in deskList) {  // second time for properties that refer to other desks
            string fullPath = resultList[deskRelPath];
            var result = await _appDataService.ImportOrgDoc(fullPath, deskRelPath, false);
            if (!result.IsSuccess) {
              DoLogMessage($"Failed to import desk {deskRelPath} - error: {result.Message}");
            }
          }

          await _tree.RefreshAsync(false);
        }


      }
    }

    private void cbSwarmOnStartup_CheckedChanged(object sender, EventArgs e) {
      var key = $"{_sessionDetails!.HarnessId}-AutoJoinSwarm";
      var autoJoinSwarmSetting = _settings[key];
      if (autoJoinSwarmSetting == null) {
        autoJoinSwarmSetting = new AppSetting { Key = key, Value = (cbSwarmOnStartup.Checked ? "1" : "0") };
        _settings[key] = autoJoinSwarmSetting;
      } else {
        autoJoinSwarmSetting.Value = (cbSwarmOnStartup.Checked ? "1" : "0");
        _settings[key] = autoJoinSwarmSetting;
      }
      if (autoJoinSwarmSetting != null) {
        if (cbSwarmOnStartup.Checked) {
          cbJoinSwarm.Checked = true;
          cbJoinSwarm.Enabled = false;
        } else {
          cbJoinSwarm.Enabled = true;
        }
      }
    }

    private async void btnTestLine_Click(object sender, EventArgs e) {
      if (_swarmNode is null) return;
      var running = _swarmNode.IsRunningHere(SwarmLines.MainTest);
      var shouldContinue = await _swarmNode.SetLineAsync(SwarmLines.MainTest, !running);   // ViewChanged → RefreshStartButtons
    }

    #endregion

    #region ViewSwarm 
    private readonly Dictionary<int, ListViewItem> _memberRows = new();
    private readonly Dictionary<string, ListViewGroup> _machineGroups = new();
    private bool _swarmDirty;

    private void tSwarm_Tick(object sender, EventArgs e) {
      if (_swarmDirty || AnyRunning()) {
        _swarmDirty = false;
        RenderSwarm();
      }
    }

    private void MarkSwarmDirty() => _swarmDirty = true;
    private bool AnyRunning() => _swarmNode?.View.Any(v => v.Running) ?? false;

    private void RenderSwarm() {
      var members = _swarmNode?.Members() ?? [];
      lvActiveSwarm.BeginUpdate();
      try {
        var seen = new HashSet<int>();
        foreach (var m in members.OrderBy(m => m.Peer.MachineName).ThenBy(m => m.Peer.HarnessAppSessionId)) {
          var sid = m.Peer.HarnessAppSessionId;
          seen.Add(sid);
          if (!_memberRows.TryGetValue(sid, out var row)) {
            row = new ListViewItem(["", "", "", ""]) { Tag = m.Peer };
            lvActiveSwarm.Items.Add(row);
            _memberRows[sid] = row;
          }
          var g = GroupFor(m.Peer.MachineName);
          if (row.Group != g) row.Group = g;
          var run = m.Lines.FirstOrDefault(l => l.Running);
          SetCell(row, 0, m.IsSelf ? $"{sid} (self)" : sid.ToString());
          SetCell(row, 1, $"{m.Peer.Address}:{m.Peer.Port}");
          SetCell(row, 2, run?.Line ?? "idle");
          SetCell(row, 3, run is null ? "" : Elapsed(run.ChangedUtc));
        }
        foreach (var gone in _memberRows.Keys.Except(seen).ToList()) {
          lvActiveSwarm.Items.Remove(_memberRows[gone]);
          _memberRows.Remove(gone);
        }
        foreach (var (machine, g) in _machineGroups.ToList()) {
          if (g.Items.Count == 0) { lvActiveSwarm.Groups.Remove(g); _machineGroups.Remove(machine); continue; }
          var holder = members.SelectMany(x => x.Lines).FirstOrDefault(l => l.Running && l.MachineName == machine);
          var header = holder is null ? $"{machine} — idle" : $"{machine} — {holder.Line} running (session {holder.HarnessAppSessionId})";
          if (g.Header != header) g.Header = header;
        }
      } finally { lvActiveSwarm.EndUpdate(); }
    }

    private ListViewGroup GroupFor(string machine) {
      if (!_machineGroups.TryGetValue(machine, out var g)) {
        g = new ListViewGroup(machine, machine);
        lvActiveSwarm.Groups.Add(g);
        _machineGroups[machine] = g;
      }
      return g;
    }

    private static void SetCell(ListViewItem r, int i, string v) { if (r.SubItems[i].Text != v) r.SubItems[i].Text = v; }
    private static string Elapsed(DateTime utc) {
      var t = DateTime.UtcNow - utc;
      return t.TotalHours >= 1 ? $"{(int)t.TotalHours}h {t.Minutes}m" : $"{t.Minutes}m {t.Seconds:00}s";
    }
    #endregion

    #region Details Tab Btn Clicks 
    private async void miGenerate_Click(object sender, EventArgs e) {
      if (_selectedNode == null || _selectedNode.Item == null) {
        MessageBox.Show("Please select an item to generate.", "No Item Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return;
      }
      if (this.InvokeRequired) {
        this.Invoke(new Action(() => miGenerate_Click(sender, e)));
        return;
      }
      List<string> log = new List<string>();
      try {
        log = await _selectedNode.Regenerate(log);
      } catch (Exception ex) {
        DoLogMessage("Failed to generate - error:" + ex.Message);
        MessageBox.Show($"Error during generation: {ex.Message}", "Generation Failed");
      } finally {
        DoLogMessage("Generation log:");
        foreach (var logEntry in log) {
          DoLogMessage(logEntry);
        }
      }
    }

    private async void btnGenerateDesc_Click(object sender, EventArgs e) {
      if (_selectedNode == null || _selectedNode.Item == null) {
        MessageBox.Show("Please select an item to generate description for.", "No Item Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return;
      }
      try {
        TreeViewEventArgs ee = new TreeViewEventArgs(_selectedNode);
        var item = _selectedNode.Item;
        WeItemType itemType = (WeItemType)item.ItemTypeId;
        if (_generatableTypes.Contains(itemType)) {
          switch (itemType) {
            case WeItemType.SolutionModel:
              var code = await _itemTemplateService.GetSolutionTemplateCommand(item.Id);
              if (code != null) {
                item.Description = code;
                await _appDataService.UpdateItemAsync(item);
              }
              break;
            case WeItemType.LibraryModel:
              var libCode = await _itemTemplateService.GetLibraryTemplate(item.Id);
              if (libCode != null) {
                item.Description = libCode;
                await _appDataService.UpdateItemAsync(item);
              }
              break;
            case WeItemType.DependencyInjectionModel:
              var diCode = await _itemTemplateService.GetDependencyInjectionTemplate(item.Id);
              if (diCode != null) {
                item.Description = diCode;
                await _appDataService.UpdateItemAsync(item);
              }
              break;
            case WeItemType.DbContextModel:
              var dbContextCode = await _itemTemplateService.GetDbContextTemplate(item.Id);
              if (dbContextCode != null) {
                item.Description = dbContextCode;
                await _appDataService.UpdateItemAsync(item);
              }
              break;
            case WeItemType.ClassModel:
              var classCode = await _itemTemplateService.GetClassTemplate(item.Id);
              if (classCode != null) {
                item.Description = classCode;
                await _appDataService.UpdateItemAsync(item);
              }
              break;
            case WeItemType.EntityClassModel:
              var entityCode = await _itemTemplateService.GetEntityClassTemplate(item.Id);
              if (entityCode != null) {
                item.Description = entityCode;
                await _appDataService.UpdateItemAsync(item);
              }
              break;
            case WeItemType.EntityConfigurationModel:
              var entityConfigCode = await _itemTemplateService.GetEntityClassConfigTemplate(item.Id);
              if (entityConfigCode != null) {
                item.Description = entityConfigCode;
                await _appDataService.UpdateItemAsync(item);
              }
              break;
            default:
              break;
          }
        }
        tvKb_AfterSelect(sender, ee);

      } catch (Exception ex) {
        DoLogMessage("Failed to generate description - error:" + ex.Message);
        MessageBox.Show($"Error during description generation: {ex.Message}", "Generation Failed");
      }
    }

    private async void btnWriteFile_Click(object sender, EventArgs e) {
      if (_selectedNode == null || _selectedNode.Item == null) {
        MessageBox.Show("Please select a item to write.", "No Item Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return;
      }
      if (_selectedNode.Item.ItemTypeId == (int)WeItemType.LibraryModel) {
        var result = await _appDataService.WriteLibrary(_selectedNode.Item.Id, true);

        foreach (var errorLine in result.Errors) {
          DoLogMessage("Error: " + errorLine);
        }
        foreach (var warnLine in result.Warnings) {
          DoLogMessage("Warning: " + warnLine);
        }
        DoLogMessage($"Written: {result.FilesWritten}");
        DoLogMessage($"Skipped: {result.FilesSkipped}");
        DoLogMessage($"Removed: {result.FilesRemoved}");

      }
      if (_selectedNode.Item.ItemTypeId == (int)WeItemType.SolutionModel) {
        var result = await _appDataService.WriteSolution(_selectedNode.Item.Id, true);

        foreach (var errorLine in result.Errors) {
          DoLogMessage("Error: " + errorLine);
        }
        foreach (var warnLine in result.Warnings) {
          DoLogMessage("Warning: " + warnLine);
        }
        DoLogMessage($"Written: {result.FilesWritten}");
        DoLogMessage($"Skipped: {result.FilesSkipped}");
        DoLogMessage($"Removed: {result.FilesRemoved}");
        DoLogMessage($"Shell Output: {result.ShellOutput}");
        DoLogMessage($"Success: {result.Success}");
      }
      if (_selectedNode.Item.ItemTypeId == (int)WeItemType.OrganizationModel) {
        var result = await _appDataService.WriteOrganization(_selectedNode.Item.Id, true);
        foreach (var errorLine in result.Errors) {
          DoLogMessage("Error: " + errorLine);
        }
        foreach (var warnLine in result.Warnings) {
          DoLogMessage("Warning: " + warnLine);
        }
        DoLogMessage($"Written: {result.FilesWritten}");
        DoLogMessage($"Skipped: {result.FilesSkipped}");
        DoLogMessage($"Removed: {result.FilesRemoved}");
      }
      if (_selectedNode.Item.ItemTypeId.IsWriteFileType()) {
        try {
          var result = await _appDataService.WriteDocument(_selectedNode.Item.Id);
          DoLogMessage($"Success: {result.Success} {result.Message}");
        } catch (Exception ex) {
          DoLogMessage($"Error writing document: {ex.Message}");
        }
      }
    }

    private async void btnAttemptTodo_Click(object sender, EventArgs e) {
      var item = _selectedNode?.Item;
      if (item != null && item.ItemTypeId == (int)WeItemType.TodoModel) {
        var result = await _appDataService.RunTodoItem(item.Id, true);
        var pad = new PreviewAttemptDialog();
        pad.Operator = $"{result.Operator} (Id: {result.OperatorId})";
        pad.SystemPrompt = result.SystemPrompt;
        pad.UserPrompt = result.UserPrompt;
        pad.Harness = $"{result.HarnessName} (Id:{result.HarnessId})";
        if (pad.ShowDialog() == DialogResult.OK) {
          if (result.HarnessId != _sessionDetails!.HarnessId) {
            MessageBox.Show("The harness for this todo is not accessible from the current session harness.", "Harness Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DoLogMessage($"{DateTime.Now}: Aborted Attempting TodoId {item.Id}");
            return;
          }
          DoLogMessage($"{DateTime.Now}: {result.Operator} Attempting TodoId {item.Id}");
          var attemptResult = await _appDataService.RunTodoItem(item.Id, false);
          if (attemptResult.Status == RunTodoAttemptOutcome.SuccessWithResponse) {
            DoLogMessage($"TodoId {item.Id} Attempt Successful, Response: {attemptResult.ResponseText}");
            await _tree.ReloadAsync(_selectedNode);
          } else {
            DoLogMessage($"TodoId {item.Id} Attempt Failed, Status: {attemptResult.Status}, Error: {attemptResult.ErrorMessage}");
          }
        }
      } else if (item != null && item.ItemTypeId == (int)WeItemType.ComfyOpTodoModel) {
        RunComfyTodoAttemptResult result;

        result = await _appDataService.RunComfyTodoItem(item.Id, true);
        var pad = new PreviewComfyAttemptDialog();
        pad.Operator = $"{result.TodoName} (Id: {result.TodoId})";
        if (result.Status == RunComfyTodoAttemptOutcome.InvocationFailed) {
          pad.SystemPrompt = result.ErrorMessage ?? "Error and no message?";
        } else {
          pad.SystemPrompt = result.ResolvedPromptJson.TryToPretty();
        }

        pad.Harness = $"{result.HarnessName} (Id:{result.HarnessId})";
        if (pad.ShowDialog() == DialogResult.OK) {
          if (result.HarnessId != _sessionDetails!.HarnessId) {
            MessageBox.Show("The harness for this todo is not accessible from the current session harness.", "Harness Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DoLogMessage($"{DateTime.Now}: Aborted Attempting TodoId {item.Id}");
            return;
          }
          DoLogMessage($"{DateTime.Now}: {result.TodoName} Attempting TodoId {item.Id}");
          var attemptResult = await _appDataService.RunComfyTodoItem(item.Id, false);
          if (attemptResult.Status == RunComfyTodoAttemptOutcome.SuccessWithResponse) {
            DoLogMessage($"TodoId {item.Id} Attempt Successful, Response: {attemptResult.ResponseText}");
            await _tree.ReloadAsync(_selectedNode);
          } else {
            DoLogMessage($"TodoId {item.Id} Attempt Failed, Status: {attemptResult.Status}, Error: {attemptResult.ErrorMessage}");
          }
        }
      }
    }

    private void miDescSelectAll_Click(object sender, EventArgs e) {
      edItemDesc.SelectAll();
    }

    private void miDescCopy_Click(object sender, EventArgs e) {
      if (!string.IsNullOrEmpty(edItemDesc.Text)) {
        if (edItemDesc.SelectedText.Length > 0) {
          Clipboard.SetText(edItemDesc.SelectedText);
        } else {
          Clipboard.SetText(edItemDesc.Text);
        }
      }
    }

    private void miDescPaste_Click(object sender, EventArgs e) {
      if (Clipboard.ContainsText()) {
        if (edItemDesc.SelectedText.Length > 0) {
          edItemDesc.Paste();
        } else {
          edItemDesc.SelectAll();
          edItemDesc.Paste();
        }
      }
    }

    #endregion

    #region Ready tab
    public async Task RelaodMainTabAsync(TabPage? selectedTab) {
      if (selectedTab == tpSchedule) {
        ReloadSchedules();
      } else if (selectedTab == tpReview) {
        ReloadReadyTab();
      } else if (selectedTab == tpResults) {
        ReloadResultsTab();
      }
    }

    private async void tcMainSchedule_SelectedIndexChanged(object sender, EventArgs e) {
      await RelaodMainTabAsync(tcMainSchedule.SelectedTab);
    }

    private readonly ConcurrentDictionary<int, ReadyTodoRow> _notReadyDict = new();

    private async void ReloadReadyTab() {
      await ReloadReadyTabAsync();
    }

    private async Task<bool> ReloadReadyTabAsync() {
      int lbNotReadyIndex = lbNotReady.SelectedIndex;
      if (lbNotReadyIndex == -1) {
        lbNotReadyIndex = 0;
      }
      var notReady = await _appDataService.GetTodoByStatusReady(_sessionDetails!.HarnessId, WeItemType.TodoNotStarted, false);
      RunOnUi(() => {
        edReadyTodoName.Text = "";
        edReadyRefItem.Text = "";
        edReadyPrompt.Text = "";
        btnUpdateReady.Visible = false;
        btnAbortReadUpdate.Visible = false;
        cbSetReadyfromReview.Checked = false;
        cbDeleteNotReady.Checked = false;
        lbNotReady.Items.Clear();
        _notReadyDict.Clear();
        foreach (var todo in notReady) {
          var todoStr = $"{todo.Id}: on " + todo.DeskName + " " + todo.Name;
          var index = lbNotReady.Items.Add(todoStr);
          _notReadyDict[index] = todo;
        }

        if (lbNotReady.Items.Count > 0) {
          lbNotReady.SelectedIndex = Math.Min(lbNotReadyIndex, lbNotReady.Items.Count - 1);
        }
      });
      return true;
    }

    private async void lbNotReady_SelectedIndexChanged(object sender, EventArgs e) {
      edReadyTodoName.Text = "";
      edReadyRefItem.Text = "";
      edReadyPrompt.Text = "";
      btnUpdateReady.Visible = false;
      btnAbortReadUpdate.Visible = false;
      cbSetReadyfromReview.Checked = false;
      cbDeleteNotReady.Checked = false;

      var selectedIndex = lbNotReady.SelectedIndex;
      if (selectedIndex >= 0 && _notReadyDict.TryGetValue(selectedIndex, out var todo)) {
        edReadyTodoName.Text = todo.Id.ToString() + ": " + todo.Name + " on " + todo.DeskName;
        var item = await _appDataService.GetItemById(todo.Id);
        if (item != null) {
          var refId = item.Properties.FirstOrDefault(p => p.Name == Cx.ItReferenceItem)?.Value ?? "0";
          if (refId != null && refId != "0" && int.TryParse(refId, out var refIdInt)) {
            var refItem = await _appDataService.GetItemById(refIdInt);
            if (refItem != null) {
              edReadyRefItem.Text = $"RefId: {refItem.Id}, {refItem.Name}";
            }
          }

          var preview = await _appDataService.RunTodoItem(item.Id, true);
          if (preview != null) {
            string previewText = $"System Prompt: {preview.SystemPrompt}{Environment.NewLine}User Prompt: {preview.UserPrompt}{Environment.NewLine}Harness: {preview.HarnessName} (Id:{preview.HarnessId})";
            edReadyPrompt.Text = previewText;
          }
        }

      }
    }

    private void cbSetReadyfromReview_CheckedChanged(object sender, EventArgs e) {
      btnUpdateReady.Visible = cbSetReadyfromReview.Checked || cbDeleteNotReady.Checked;
      btnAbortReadUpdate.Visible = cbSetReadyfromReview.Checked || cbDeleteNotReady.Checked;
    }

    private void btnAbortReadUpdate_Click(object sender, EventArgs e) {
      btnUpdateReady.Visible = false;
      btnAbortReadUpdate.Visible = false;
      cbSetReadyfromReview.Checked = false;
      cbDeleteNotReady.Checked = false;
    }

    private async void btnUpdateReady_Click(object sender, EventArgs e) {
      btnUpdateReady.Visible = false;
      btnAbortReadUpdate.Visible = false;
      var isSetReady = cbSetReadyfromReview.Checked;
      var isDelete = cbDeleteNotReady.Checked;
      cbSetReadyfromReview.Checked = false;
      cbDeleteNotReady.Checked = false;

      var selectedIndex = lbNotReady.SelectedIndex;
      if (selectedIndex >= 0 && _notReadyDict.TryGetValue(selectedIndex, out var todo)) {
        var item = await _appDataService.GetItemById(todo.Id);
        if (item != null) {
          if (isSetReady) {
            var readyProp = item.Properties.FirstOrDefault(p => p.Name == Cx.ItConfirmedReady);
            if (readyProp != null) {
              readyProp.Value = "1";
              await _appDataService.AddUpdateItemPropertyAsync(readyProp);

            }
          }
          if (isDelete) {
            await _appDataService.DeleteItemAsync(item.Id);
          }
          await ReloadReadyTabAsync();
        }
      }

    }

    #endregion

    #region Schedule Tab

    private readonly ConcurrentDictionary<int, ReadyTodoRow> _readyDict = new();
    private async void ReloadSchedules() {
      await ReloadSchedulesAsync();
    }
    private void cbHarness_SelectedIndexChanged(object sender, EventArgs e) {
      if (_cbHarnessLoading) {
        return;
      }
      ReloadSchedules();
    }

    bool _cbHarnessLoading = false;
    int _currentHarnessId = 0;
    private async Task<bool> ReloadSchedulesAsync() {
      int lbReadyIndex = lbReady.SelectedIndex;
      if (lbReadyIndex == -1) {
        lbReadyIndex = 0;
      }
      await ReloadCbHarnessAsync();
      var selectedHarness = cbHarness.SelectedItem as ItemLookup;
      var selectedHarnessId = Convert.ToInt32(selectedHarness?.Value ?? _sessionDetails!.HarnessId);
      var schedules = await _appDataService.GetTodoByStatusReady(selectedHarnessId, WeItemType.TodoNotStarted, true);
      RunOnUi(() => {
        edWorkingName.Text = "";
        edWorkingRefItem.Text = "";
        edWorkingPrompt.Text = "";
        lbReady.Items.Clear();
        _readyDict.Clear();
        foreach (var schedule in schedules) {
          var todoStr = $"{schedule.Id}: on " + schedule.DeskName + " " + schedule.Name;
          var index = lbReady.Items.Add(todoStr);
          _readyDict[index] = schedule;
        }
        if (lbReady.Items.Count > 0) {
          lbReady.SelectedIndex = Math.Min(lbReadyIndex, lbReady.Items.Count - 1);
        }
      });
      return true;
    }

    private async Task<bool> ReloadCbHarnessAsync() {
      _cbHarnessLoading = true;
      var selectedHarness = cbHarness.SelectedItem as ItemLookup;
      _currentHarnessId = Convert.ToInt32(selectedHarness?.Value ?? _sessionDetails!.HarnessId);

      var orgItem = await _appDataService.GetItemById(_sessionDetails!.OrganizationId);
      var harnesses = orgItem!.Relations
        .Where(r => r.RelatedItemTypeId == (int)WeItemType.HarnessAppModel && r.RelatedItemId.HasValue)
        .Select(r => new ItemLookup(r!.RelatedItemId!.Value, r.RelatedItemName, r.RelatedItemName)).ToList();

      RunOnUi(() => {
        cbHarness.Items.Clear();
        int selIndx = 0;
        foreach (var harness in harnesses) {
          var index = cbHarness.Items.Add(harness);
          if (Convert.ToInt32(harness.Value) == _currentHarnessId) {
            selIndx = index;
          }
        }
        if (cbHarness.Items.Count > 0) {
          cbHarness.SelectedIndex = selIndx;
          btnStartStop.Visible = _currentHarnessId == _sessionDetails?.HarnessId;
        }
      });

      _cbHarnessLoading = false;
      return true;
    }

    private async void tRun_Tick(object sender, EventArgs e) {
      tRun.Enabled = false;
      bool isError = false;
      bool result = false;
      try {
        result = await DoNextScheduledTodo();
      } catch {
        isError = true;
      } finally {

        if (isError || !result || _isStopping || !_engineRunning) {
          _isStopping = true;
          EngineRunning = false;
        } else {
          if (cbCoolDown.Checked) {
            var delaySec = edCoolDownMs.Value.AsInt();
            DoLogMessage($"Cooling down for {delaySec} seconds before next scheduled todo.");
            await Task.Delay(delaySec * 1000);
            if (_isStopping || !_engineRunning) {
              _isStopping = true;
              EngineRunning = false;
            }
          }
          if (EngineRunning) {
            if (_swarmNode != null) {
              await _swarmNode.TouchLineAsync(SwarmLines.Main);
            }
            tRun.Enabled = true;
          }
        }
        if (_swarmNode != null && !EngineRunning) {
          await _swarmNode.SetLineAsync(SwarmLines.Main, false);
        }

      }
    }

    private bool _isRunning = false;
    private ReadyTodoRow? _workingTodo = null;
    private async Task<bool> DoNextScheduledTodo() {
      if (_isRunning) {
        return false;
      }
      _isRunning = true;
      bool shouldContinue = false;
      try {
        if (_workingTodo == null) {
          await ReloadSchedulesAsync();
          if (_readyDict.Count == 0) {
            return false;
          }
          if (_readyDict.TryGetValue(0, out var nextTodo)) {
            _workingTodo = nextTodo;
          }
        }
        if (_workingTodo != null) {
          DoLogMessage($"Running scheduled todo {_workingTodo.Name} on {_workingTodo.DeskName} (Id: {_workingTodo.Id})");
          RunOnUi(() => {
            lbWorkingStatus.Text = "Status: Pipeline running " + _workingTodo.Id.ToString() + ": " + _workingTodo.Name + " on " + _workingTodo.DeskName;
          });
          var result = await _appDataService.RunTodoItem(_workingTodo.Id, false);
          if (result.Status == RunTodoAttemptOutcome.SuccessWithResponse ||
              result.Status == RunTodoAttemptOutcome.MaxAttemptsReached) {
            if (result.Status == RunTodoAttemptOutcome.SuccessWithResponse) {
              DoLogMessage($"Scheduled TodoId {_workingTodo.Id} Attempt Completed, Response: {result.ResponseText}");
            } else {
              DoLogMessage($"Scheduled TodoId {_workingTodo.Id} Failed Forward Max Attempts Reached, Response: {result.ResponseText}");
            }
            if (_selectedNode != null && _selectedNode.Item != null) {
              _appDataService.RemoveCacheItem(_selectedNode.Item.Id);
              await _tree.ReloadAsync(_selectedNode);      // UI reload treeview control.
            } else {
              await _tree.ReloadAsync(_selectedNode);
            }
            await ReloadReadyTabAsync();
            _workingTodo = null;
            shouldContinue = true;
          } else if (result.Status == RunTodoAttemptOutcome.RanWithoutClose) {
            DoLogMessage($"Scheduled TodoId {_workingTodo.Id} Attempt did not complete. retrying next. Response: {result.ResponseText}");
            shouldContinue = true;
          } else if (result.Status == RunTodoAttemptOutcome.NotConfigured ||
            result.Status == RunTodoAttemptOutcome.InvocationFailed) {
            DoLogMessage($"Scheduled TodoId {_workingTodo.Id} Attempt Failed, Status: {result.Status}, Error: {result.ErrorMessage}");
            _workingTodo = null;
          }
        }
      } catch (Exception ex) {
        DoLogMessage("Error in scheduled todo execution: " + ex.Message);
        return false;
      } finally {
        _isRunning = false;
      }
      return shouldContinue;
    }

    private void RunOnUi(Action action) {
      if (InvokeRequired) Invoke(action);
      else action();
    }

    private bool _engineRunning = false;
    private bool _isStopping = false;

    private async void btnStartStop_Click(object sender, EventArgs e) {
      if (btnStartStop.Text == "Start") {
        if (_swarmNode != null) {
          var shouldContinue = await _swarmNode.SetLineAsync(SwarmLines.Main, true);
          if (!shouldContinue) {
            MessageBox.Show("Another machine is running the pipeline. This machine will wait until it is free.", "Swarm Line Busy", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
          }
        }
        EngineRunning = true;
        tRun.Enabled = true;

      } else {
        tRun.Enabled = false;
        EngineRunning = false;
      }
    }


    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool EngineRunning {
      get { return _engineRunning; }
      set {
        _engineRunning = value;
        if (_engineRunning) {
          lbWorkingStatus.Text = "Status: Pipeline Running";
          btnStartStop.Text = "Stop";
          cbHarness.Enabled = false;
          _isStopping = false;
        } else {
          if (!_isStopping) {
            lbWorkingStatus.Text = "Status: Pipeline Stopping";
            btnStartStop.Text = "Waiting";
            btnStartStop.Enabled = false;
            _isStopping = true;
          } else {
            lbWorkingStatus.Text = "Status: Pipeline Stopped";
            btnStartStop.Text = "Start";
            btnStartStop.Enabled = true;
            cbHarness.Enabled = true;
            _isStopping = false;
          }
        }
      }
    }

    private async void lbReady_SelectedIndexChanged(object sender, EventArgs e) {
      edWorkingName.Text = "";
      edWorkingRefItem.Text = "";
      edWorkingPrompt.Text = "";
      cbReadyWorking.Checked = true;
      btnAbortWorking.Visible = false;
      btnUpdateWorking.Visible = false;

      var selectedIndex = lbReady.SelectedIndex;
      if (selectedIndex >= 0 && _readyDict.TryGetValue(selectedIndex, out var todo)) {
        edWorkingName.Text = todo.Id.ToString() + ": " + todo.Name + " on " + todo.DeskName;
        var item = await _appDataService.GetItemById(todo.Id);
        if (item != null) {
          var refId = item.Properties.FirstOrDefault(p => p.Name == Cx.ItReferenceItem)?.Value ?? "0";
          if (refId != null && refId != "0" && int.TryParse(refId, out var refIdInt)) {
            var refItem = await _appDataService.GetItemById(refIdInt);
            if (refItem != null) {
              edWorkingRefItem.Text = $"RefId: {refItem.Id}, {refItem.Name}";
            }
          }

          var preview = await _appDataService.RunTodoItem(item.Id, true);
          if (preview != null) {
            string previewText = $"System Prompt: {preview.SystemPrompt}{Environment.NewLine}User Prompt: {preview.UserPrompt}{Environment.NewLine}Harness: {preview.HarnessName} (Id:{preview.HarnessId})";
            edWorkingPrompt.Text = previewText;
          }
        }

      }
    }

    private void cbReadyWorking_CheckedChanged(object sender, EventArgs e) {
      btnAbortWorking.Visible = !cbReadyWorking.Checked;
      btnUpdateWorking.Visible = !cbReadyWorking.Checked;
    }

    private void btnAbortWorking_Click(object sender, EventArgs e) {
      btnAbortWorking.Visible = false;
      btnUpdateWorking.Visible = false;
      cbReadyWorking.Checked = true;
    }

    private async void btnUpdateWorking_Click(object sender, EventArgs e) {
      btnAbortWorking.Visible = false;
      btnUpdateWorking.Visible = false;
      cbReadyWorking.Checked = true;

      var selectedIndex = lbReady.SelectedIndex;
      if (selectedIndex >= 0 && _readyDict.TryGetValue(selectedIndex, out var todo)) {
        var item = await _appDataService.GetItemById(todo.Id);
        if (item != null) {
          var readyProp = item.Properties.FirstOrDefault(p => p.Name == Cx.ItConfirmedReady);
          if (readyProp != null) {
            readyProp.Value = "0";  // update is set it back to not ready. 
            await _appDataService.AddUpdateItemPropertyAsync(readyProp);
            await ReloadSchedulesAsync();
          }
        }

      }


    }

    #endregion

    #region Results tab
    private async void ReloadResultsTab() {
      await ReloadResultsTabAsync();
    }

    private readonly ConcurrentDictionary<int, ReadyTodoRow> _ResultsDict = new();
    private async void cbTodoResultType_SelectedIndexChanged(object sender, EventArgs e) {
      await ReloadResultsTabAsync();
    }
    private async Task<bool> ReloadResultsTabAsync() {
      if (cbTodoResultType.SelectedIndex == -1) {
        cbTodoResultType.SelectedIndex = 0;
      }

      int lbResultIndex = lbTodoResults.SelectedIndex;
      if (lbResultIndex == -1) {
        lbResultIndex = 0;
      }
      var statusFilter = WeItemType.TodoCompleteForward;
      switch (cbTodoResultType.SelectedIndex) {
        case 0:
          statusFilter = WeItemType.TodoCompleteForward;
          break;
        case 1:
          statusFilter = WeItemType.TodoAbortedPushBack;
          break;
        case 2:
          statusFilter = WeItemType.TodoFailedForward;
          break;
      }

      var completed = await _appDataService.GetTodoByStatusReady(_sessionDetails!.HarnessId, statusFilter, true);
      RunOnUi(() => {
        btnUpdateResultStatus.Visible = false;
        btnCancelUpdateResultStatus.Visible = false;
        edResultTodoDetails.Text = "";
        lbTodoResults.Items.Clear();
        _ResultsDict.Clear();
        foreach (var todo in completed) {
          var todoStr = $"{todo.Id}: on " + todo.DeskName + " " + todo.Name;
          var index = lbTodoResults.Items.Add(todoStr);
          _ResultsDict[index] = todo;
        }

        if (lbTodoResults.Items.Count > 0) {
          lbTodoResults.SelectedIndex = Math.Min(lbResultIndex, lbTodoResults.Items.Count - 1);
        }
      });
      return true;
    }

    private async void lbTodoResults_SelectedIndexChanged(object sender, EventArgs e) {
      btnUpdateResultStatus.Visible = false;
      btnCancelUpdateResultStatus.Visible = false;
      cbArchiveResult.Checked = false;
      cbDeleteResult.Checked = false;
      edResultTodoDetails.Text = "";
      var sb = new StringBuilder();
      var selectedIndex = lbTodoResults.SelectedIndex;
      if (selectedIndex >= 0 && _ResultsDict.TryGetValue(selectedIndex, out var todo)) {
        sb.AppendLine(todo.Id.ToString() + ": " + todo.Name + " on " + todo.DeskName);
        var item = await _appDataService.GetItemById(todo.Id);
        if (item != null) {
          var refId = item.Properties.FirstOrDefault(p => p.Name == Cx.ItReferenceItem)?.Value ?? "0";
          if (refId != null && refId != "0" && int.TryParse(refId, out var refIdInt)) {
            var refItem = await _appDataService.GetItemById(refIdInt);
            if (refItem != null) {
              sb.AppendLine($"RefId: {refItem.Id}, {refItem.Name}");
            }
          }

          int lastId = 0;
          string lastTodoName = "";
          foreach (var relation in item.Relations.Where(r => r.RelatedItemTypeId == (int)WeItemType.TodoAttemptModel)) {
            lastId = relation.RelatedItemId ?? 0;
            lastTodoName = relation.RelatedItemName;
          }
          if (lastId != 0) {
            var relatedItem = await _appDataService.GetItemById(lastId);
            if (relatedItem != null) {

              var continueTodo = relatedItem.Properties.FirstOrDefault(p => p.Name == Cx.ItContinueTodo);
              if (continueTodo != null) {
                sb.AppendLine("Continued to TodoId:" + continueTodo.Value);
              }

              var response = relatedItem.Properties.FirstOrDefault(p => p.Name == Cx.ItResponse);
              if (response != null) {
                sb.AppendLine("Response: " + response.Value);
              }

              var userPrompt = relatedItem.Properties.FirstOrDefault(p => p.Name == Cx.ItUserPrompt);
              if (userPrompt != null) {
                sb.AppendLine("User Prompt: " + userPrompt.Value);
              }

              var systemPrompt = relatedItem.Properties.FirstOrDefault(p => p.Name == Cx.ItSystemPrompt);
              if (systemPrompt != null) {
                sb.AppendLine("System Prompt: " + systemPrompt.Value);
              }

            }
          }
          edResultTodoDetails.Text = sb.ToString();
        }

      }
    }


    private void cbArchiveResult_CheckedChanged(object sender, EventArgs e) {
      if (cbDeleteResult.Checked) {
        cbDeleteResult.Checked = false;
      }
      btnUpdateResultStatus.Visible = cbArchiveResult.Checked;
      btnCancelUpdateResultStatus.Visible = cbArchiveResult.Checked;
    }

    private void cbDeleteResult_CheckedChanged(object sender, EventArgs e) {
      if (cbArchiveResult.Checked) {
        cbArchiveResult.Checked = false;
      }
      btnUpdateResultStatus.Visible = cbDeleteResult.Checked;
      btnCancelUpdateResultStatus.Visible = cbDeleteResult.Checked;
    }

    private async void btnUpdateResultStatus_Click(object sender, EventArgs e) {
      btnCancelUpdateResultStatus.Visible = false;
      btnUpdateResultStatus.Visible = false;
      bool isArchive = cbArchiveResult.Checked;
      bool isDelete = cbDeleteResult.Checked;
      cbArchiveResult.Checked = false;
      cbDeleteResult.Checked = false;

      var selectedIndex = lbTodoResults.SelectedIndex;
      if (selectedIndex >= 0 && _ResultsDict.TryGetValue(selectedIndex, out var todo)) {
        if (isArchive) {
          var item = await _appDataService.GetItemById(todo.Id);
          if (item != null) {
            item.IsActive = false;
            await _appDataService.UpdateItemAsync(item);
          }
        }
        if (isDelete) {
          await _appDataService.DeleteItemAsync(todo.Id);
        }
        await ReloadResultsTabAsync();
      }
    }

    private void btnCancelUpdateResultStatus_Click(object sender, EventArgs e) {
      btnCancelUpdateResultStatus.Visible = false;
      btnUpdateResultStatus.Visible = false;
      cbArchiveResult.Checked = false;
      cbDeleteResult.Checked = false;
    }

    #endregion

    #region Search Tab
    private async void btnSearchText_Click(object sender, EventArgs e) {
      if (!string.IsNullOrWhiteSpace(tbSearchText.Text)) {
        try {
          var searchText = tbSearchText.Text.Trim();
          var searchType = (cbSearchTypeFilter.SelectedItem as ItemLookup)?.Value is { } v
             && int.TryParse(v.ToString(), out var id) ? id : 0;
          var searchMaxResults = edSearchMaxResults.Value.AsInt();
          var searchResults = await _summaryToolsHandler.Search(searchText, searchType, searchMaxResults);
          tbSearchResults.Text = searchResults.TryToPretty();
        } catch (Exception ex) {
          DoLogMessage("Error during search: " + ex.Message);
          MessageBox.Show($"An error occurred during the search operation: {ex.Message}", "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
      }
    }
    #endregion

    #region Comfy Tabs

    private async void tcComfyScheduleSwitch_SelectedIndexChanged(object sender, EventArgs e) {
      var selectedTab = tcComfyScheduleSwitch.SelectedTab;
      await ReloadComfyTabAsync(selectedTab);
    }
    private readonly ConcurrentDictionary<int, ReadyTodoRow> _notReadyComfyDict = new();
    private readonly ConcurrentDictionary<int, ReadyTodoRow> _scheduleComfyDict = new();
    private readonly ConcurrentDictionary<int, ReadyTodoRow> _resultComfyDict = new();

    public async Task ReloadComfyTabAsync(TabPage? selectedTab) {

      ListBox? list = null;
      IReadOnlyList<ReadyTodoRow> schedules = new List<ReadyTodoRow>();
      ConcurrentDictionary<int, ReadyTodoRow> dict = new();

      //var selectedTab = tcComfyScheduleSwitch.SelectedTab;
      int selectedHarnessId = _sessionDetails!.HarnessId;
      if (selectedTab == tpComfyReadyReview) {
        list = lbComfyNotReady;
        schedules = await _appDataService.GetComfyTodoByStatusReady(selectedHarnessId, WeItemType.TodoNotStarted, false);
        dict = _notReadyComfyDict;
      } else if (selectedTab == tpComfySchedule) {
        list = lbComfySchedule;
        schedules = await _appDataService.GetComfyTodoByStatusReady(selectedHarnessId, WeItemType.TodoInProgress, true);
        dict = _scheduleComfyDict;
      } else if (selectedTab == tpComfyResultReview) {
        list = lbComfyResult;
        schedules = await _appDataService.GetComfyTodoByStatusReady(selectedHarnessId, WeItemType.TodoCompleteForward, true);
        dict = _resultComfyDict;
      }
      if (list == null) {
        return;
      }
      int selectedIndex = list.SelectedIndex;
      if (selectedIndex == -1 && list.Items.Count > 0) {
        selectedIndex = 0;
      }
      RunOnUi(() => {
        lbComfyNotReady.Items.Clear();
        lbComfySchedule.Items.Clear();
        lbComfyResult.Items.Clear();
        dict.Clear();
        edComfySchedulePreview.Text = "";
        foreach (var schedule in schedules) {
          var todoStr = $"{schedule.Id}: on " + schedule.DeskName + " " + schedule.Name;
          var index = list.Items.Add(todoStr);
          dict[index] = schedule;
        }
        if (list.Items.Count > 0) {
          list.SelectedIndex = Math.Min(selectedIndex, list.Items.Count - 1);
        }
      });

      return;

    }

    private async void lbComfyNotReady_SelectedIndexChanged(object sender, EventArgs e) {
      //edReadyTodoName.Text = "";
      //edReadyRefItem.Text = "";
      //edReadyPrompt.Text = "";

      btnUpdateComfyReadyTodo.Visible = false;
      btnAbortComfyReadyTodoUpdate.Visible = false;
      cbComfyReadySetReady.Checked = false;
      cbComfyReadyDoDelete.Checked = false;

      var selectedIndex = lbComfyNotReady.SelectedIndex;
      if (selectedIndex >= 0 && _notReadyComfyDict.TryGetValue(selectedIndex, out var todo)) {
        edReadyTodoName.Text = todo.Id.ToString() + ": " + todo.Name + " on " + todo.DeskName;
        var item = await _appDataService.GetItemById(todo.Id);
        if (item != null) {

          var preview = await _appDataService.RunComfyTodoItem(item.Id, true);
          if (preview != null) {
            string previewText = $"{preview.ResolvedPromptJson.TryToPretty()}";
            if (previewText == "") {
              previewText = preview.ErrorMessage ?? "No preview available.";
            }
            edComfyReadyPreview.Text = previewText;
          }
        }

      }
    }
    private async void lbComfySchedule_SelectedIndexChanged(object sender, EventArgs e) {
      btnUpdateComfyScheduleTodo.Visible = false;
      btnAbortComfyScheduleTodoUpdate.Visible = false;
      cbComfyScheduleSetReady.Checked = true;

      var selectedIndex = lbComfySchedule.SelectedIndex;
      if (selectedIndex >= 0 && _scheduleComfyDict.TryGetValue(selectedIndex, out var todo)) {
        var item = await _appDataService.GetItemById(todo.Id);
        if (item != null) {

          var preview = await _appDataService.RunComfyTodoItem(item.Id, true);
          if (preview != null) {
            string previewText = $"{preview.ResolvedPromptJson.TryToPretty()}";
            if (previewText == "") {
              previewText = preview.ErrorMessage ?? "No preview available.";
            }
            edComfySchedulePreview.Text = previewText;
          }
        }

      }
    }
    private async void lbComfyResult_SelectedIndexChanged(object sender, EventArgs e) {
      btnUpdateComfyResultTodo.Visible = false;
      btnAbortComfyResultTodoUpdate.Visible = false;
      cbComfyResultSetReady.Checked = false;

      var selectedIndex = lbComfyResult.SelectedIndex;
      if (selectedIndex >= 0 && _resultComfyDict.TryGetValue(selectedIndex, out var todo)) {
        edReadyTodoName.Text = todo.Id.ToString() + ": " + todo.Name + " on " + todo.DeskName;
        var item = await _appDataService.GetItemById(todo.Id);
        if (item != null) {

          var preview = await _appDataService.RunComfyTodoItem(item.Id, true);
          if (preview != null) {
            string previewText = $"{preview.ResolvedPromptJson.TryToPretty()}";
            if (previewText == "") {
              previewText = preview.ErrorMessage ?? "No preview available.";
            }
            edComfyResultPreview.Text = previewText;
          }
        }

      }
    }

    private void cbComfyReadySetReady_CheckedChanged(object sender, EventArgs e) {
      btnUpdateComfyReadyTodo.Visible = cbComfyReadySetReady.Checked || cbDeleteNotReady.Checked;
      btnAbortComfyReadyTodoUpdate.Visible = cbComfyReadySetReady.Checked || cbDeleteNotReady.Checked;
    }
    private void cbComfyScheduleSetReady_CheckedChanged(object sender, EventArgs e) {
      btnUpdateComfyScheduleTodo.Visible = !cbComfyScheduleSetReady.Checked;
      btnAbortComfyScheduleTodoUpdate.Visible = !cbComfyScheduleSetReady.Checked;
    }
    private void cbComfyResultSetReady_CheckedChanged(object sender, EventArgs e) {
      btnUpdateComfyResultTodo.Visible = cbComfyResultSetReady.Checked || cbDeleteNotReady.Checked;
      btnAbortComfyResultTodoUpdate.Visible = cbComfyResultSetReady.Checked || cbDeleteNotReady.Checked;
    }

    private async void btnUpdateComfyReadyTodo_Click(object sender, EventArgs e) {
      btnUpdateComfyReadyTodo.Visible = false;
      btnAbortComfyReadyTodoUpdate.Visible = false;
      var isSetReady = cbComfyReadySetReady.Checked;
      var isDelete = cbComfyReadyDoDelete.Checked;
      cbComfyReadySetReady.Checked = false;
      cbComfyReadyDoDelete.Checked = false;

      var selectedIndex = lbComfyNotReady.SelectedIndex;
      if (selectedIndex >= 0 && _notReadyComfyDict.TryGetValue(selectedIndex, out var todo)) {
        var item = await _appDataService.GetItemById(todo.Id);
        if (item != null) {
          if (isSetReady) {
            var readyProp = item.Properties.FirstOrDefault(p => p.Name == Cx.ItConfirmedReady);
            if (readyProp != null) {
              readyProp.Value = "1";
              await _appDataService.AddUpdateItemPropertyAsync(readyProp);
            }
          }
          if (isDelete) {
            await _appDataService.DeleteItemAsync(item.Id);
          }
          await ReloadComfyTabAsync(tpComfyReadyReview);
        }
      }

    }

    private void btnAbortComfyReadyTodoUpdate_Click(object sender, EventArgs e) {
      btnUpdateComfyReadyTodo.Visible = false;
      btnAbortComfyReadyTodoUpdate.Visible = false;
      cbComfyReadySetReady.Checked = false;
      cbComfyReadyDoDelete.Checked = false;
    }

    private async void btnUpdateComfyScheduleTodo_Click(object sender, EventArgs e) {
      btnUpdateComfyScheduleTodo.Visible = false;
      btnAbortComfyScheduleTodoUpdate.Visible = false;
      var isSetReady = cbComfyScheduleSetReady.Checked;
      cbComfyScheduleSetReady.Checked = true;

      var selectedIndex = lbComfySchedule.SelectedIndex;
      if (selectedIndex >= 0 && _scheduleComfyDict.TryGetValue(selectedIndex, out var todo)) {
        var item = await _appDataService.GetItemById(todo.Id);
        if (item != null) {
          if (!isSetReady) {
            var readyProp = item.Properties.FirstOrDefault(p => p.Name == Cx.ItConfirmedReady);
            if (readyProp != null) {
              readyProp.Value = "0";
              await _appDataService.AddUpdateItemPropertyAsync(readyProp);
            }
          }
          await ReloadComfyTabAsync(tpComfySchedule);
        }
      }
    }

    private void btnAbortComfyScheduleTodoUpdate_Click(object sender, EventArgs e) {
      btnUpdateComfyScheduleTodo.Visible = false;
      btnAbortComfyScheduleTodoUpdate.Visible = false;
      cbComfyScheduleSetReady.Checked = false;
    }

    private async void btnUpdateComfyResultTodo_Click(object sender, EventArgs e) {
      btnUpdateComfyResultTodo.Visible = false;
      btnAbortComfyResultTodoUpdate.Visible = false;
      var isSetReady = cbComfyResultSetReady.Checked;
      var isDelete = cbComfyResultDoDelete.Checked;
      cbComfyResultSetReady.Checked = false;
      cbComfyResultDoDelete.Checked = false;

      var selectedIndex = lbComfyResult.SelectedIndex;
      if (selectedIndex >= 0 && _resultComfyDict.TryGetValue(selectedIndex, out var todo)) {
        var item = await _appDataService.GetItemById(todo.Id);
        if (item != null) {
          if (isSetReady) {
            var readyProp = item.Properties.FirstOrDefault(p => p.Name == Cx.ItConfirmedReady);
            if (readyProp != null) {
              readyProp.Value = "1";
              await _appDataService.AddUpdateItemPropertyAsync(readyProp);
            }
            var statusProp = item.Properties.FirstOrDefault(p => p.Name == Cx.ItStatus);
            if (statusProp != null) {
              statusProp.Value = ((int)WeItemType.TodoNotStarted).ToString();
              await _appDataService.AddUpdateItemPropertyAsync(statusProp);
            }
          }
          if (isDelete) {
            await _appDataService.DeleteItemAsync(item.Id);
          }
          await ReloadComfyTabAsync(tpComfyResultReview);
        }
      }
    }

    private void btnAbortComfyResultTodoUpdate_Click(object sender, EventArgs e) {
      btnUpdateComfyResultTodo.Visible = false;
      btnAbortComfyResultTodoUpdate.Visible = false;
      cbComfyResultSetReady.Checked = false;
    }

    private bool _isComfyEngineRunning = false;
    private ReadyTodoRow? _workingComfyTodo = null;
    private bool _comfyEngineRunning = false;
    private bool _isComfyStopping = false;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ComfyEngineRunning {
      get { return _comfyEngineRunning; }
      set {
        _comfyEngineRunning = value;
        if (_comfyEngineRunning) {
          lbComfyWorkingStatus.Text = "Status: Pipeline Running";
          btnAttemptComfyTodo.Text = "Stop";
          _isComfyStopping = false;
        } else {
          if (!_isComfyStopping) {
            lbComfyWorkingStatus.Text = "Status: Pipeline Stopping";
            btnAttemptComfyTodo.Text = "Waiting";
            btnAttemptComfyTodo.Enabled = false;
            _isComfyStopping = true;
          } else {
            lbComfyWorkingStatus.Text = "Status: Pipeline Stopped";
            btnAttemptComfyTodo.Text = "Start";
            btnAttemptComfyTodo.Enabled = true;
            _isComfyStopping = false;
          }
        }
      }
    }
    private async void btnAttemptComfyTodo_Click(object sender, EventArgs e) {
      if (btnAttemptComfyTodo.Text == "Start") {
        if (_swarmNode != null) {
          var shouldContinue = await _swarmNode.SetLineAsync(SwarmLines.Comfy, true);
          if (!shouldContinue) {
            MessageBox.Show("Machine is currently busy running another line.", "Machine Line Busy", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
          }
        }
        ComfyEngineRunning = true;
        tRunComfy.Enabled = true;
      } else {
        tRunComfy.Enabled = false;
        ComfyEngineRunning = false;
      }
    }

    private async void tRunComfy_Tick(object sender, EventArgs e) {
      tRunComfy.Enabled = false;
      bool isError = false;
      bool result = false;
      try {
        result = await DoNextScheduledComfyTodo();
      } catch {
        isError = true;
      } finally {

        if (isError || !result || _isComfyStopping || !_comfyEngineRunning) {
          _isComfyStopping = true;
          ComfyEngineRunning = false;
        } else {
          if (cbCoolDown.Checked) {
            var delaySec = edCoolDownMs.Value.AsInt();
            DoLogMessage($"Cooling down for {delaySec} seconds before next scheduled todo.");
            await Task.Delay(delaySec * 1000);
            if (_isComfyStopping || !_comfyEngineRunning) {
              _isComfyStopping = true;
              ComfyEngineRunning = false;
            }
          }
          if (ComfyEngineRunning) {
            if (_swarmNode != null) {
              await _swarmNode.TouchLineAsync(SwarmLines.Comfy);
            }
            tRunComfy.Enabled = true;
          }
        }
        if (!_comfyEngineRunning && _swarmNode != null) {
          await _swarmNode.SetLineAsync(SwarmLines.Comfy, false);
        }
      }
    }

    private async Task<bool> DoNextScheduledComfyTodo() {
      if (_isComfyEngineRunning) {
        return false;
      }
      _isComfyEngineRunning = true;
      bool shouldContinue = false;
      try {
        // reload the schedule
        await ReloadComfyTabAsync(tpComfySchedule);
        if (_scheduleComfyDict.Count == 0) {
          return false;
        }
        if (_scheduleComfyDict.TryGetValue(0, out var nextTodo)) {
          _workingComfyTodo = nextTodo;
        } else {
          _workingComfyTodo = null;
        }

        if (_workingComfyTodo != null) {
          DoLogMessage($"Running scheduled Comfy todo {_workingComfyTodo.Name} on {_workingComfyTodo.DeskName} (Id: {_workingComfyTodo.Id})");
          RunOnUi(() => {
            lbWorkingStatus.Text = "Status: Pipeline running " + _workingComfyTodo.Id.ToString() + ": " + _workingComfyTodo.Name + " on " + _workingComfyTodo.DeskName;
          });

          var result = await _appDataService.RunComfyTodoItem(_workingComfyTodo.Id, false);

          if (result.Status == RunComfyTodoAttemptOutcome.SuccessWithResponse) {
            DoLogMessage($"Scheduled Comfy TodoId {_workingComfyTodo.Id} Attempt Completed, Response: {result.ResponseText}");
            await ReloadComfyTabAsync(tpComfySchedule);
            shouldContinue = true;
          } else if (result.Status == RunComfyTodoAttemptOutcome.GenerationFailed) {
            DoLogMessage($"Scheduled Comfy TodoId {_workingComfyTodo.Id} timed out waiting for generation to complete. Attempt did not complete. Response: {result.ResponseText}");
            shouldContinue = false;
          } else if (result.Status == RunComfyTodoAttemptOutcome.NotConfigured ||
            result.Status == RunComfyTodoAttemptOutcome.InvocationFailed) {
            DoLogMessage($"Scheduled Comfy TodoId {_workingComfyTodo.Id} Attempt Failed, Status: {result.Status}, Error: {result.ErrorMessage}");
          }
          _workingComfyTodo = null;

        } else {
          DoLogMessage("No scheduled Comfy todo found to run.");
          shouldContinue = false;
        }
      } catch (Exception ex) {
        DoLogMessage("Error in scheduled Comfy todo execution: " + ex.Message);
        return false;
      } finally {
        _isComfyEngineRunning = false;
      }
      return shouldContinue;
    }





    #endregion
    #region Archive Ops Tab handlers

    bool _inReloadArchiveOps = false;
    private async Task ReloadArchiveOpsTabAsync(TabPage selectedTab) {
      if (_inReloadArchiveOps) return;
      _inReloadArchiveOps = true;
      try {
        TextBox? tbSummaryReview = null;
        ListView? lvReview = null;
        PlanBoard? board = null;
        if (selectedTab == tpArchiveReview) {
          lvReview = lvArchiveReview;
          board = await _appDataService.GetPlanBoard(new[] { (byte)AssetPlanStatus.Draft }, 200);
          tbSummaryReview = tbReviewSummary;
          cbArcReviewSetReady.Checked = false;
          cbArcReviewDeletePlan.Checked = false;
          if (btnUpdateArcReview.Visible) {
            btnUpdateArcReview.Visible = false;
            btnCancelArcReview.Visible = false;
          }
        } else if (selectedTab == tpArchiveCommands) {
          lvReview = lvArchiveCommands;
          board = await _appDataService.GetPlanBoard(new[] { (byte)AssetPlanStatus.Approved, (byte)AssetPlanStatus.Running, (byte)AssetPlanStatus.Paused }, 200);
          tbSummaryReview = tbArchiveOpSummary;
          cbArcOpsCancelPlan.Checked = false;
          if (btnUpdateArcOps.Visible) {
            btnUpdateArcOps.Visible = false;
            btnAbortArcOps.Visible = false;
          }
        } else if (selectedTab == tpArchiveCompletes) {
          lvReview = lvArchiveResults;
          board = await _appDataService.GetPlanBoard(new[] { (byte)AssetPlanStatus.Done, (byte)AssetPlanStatus.Failed, (byte)AssetPlanStatus.Cancelled }, 200);
          tbSummaryReview = tbArchiveResultsSummary;
          cbArcResultRestore.Checked = false;
          cbArcResultDeletePlan.Checked = false;
          if (btnUpdateArcResult.Visible) {
            btnUpdateArcResult.Visible = false;
            btnAbortArcResult.Visible = false;
          }
        }
        if (board == null) {
          throw new InvalidOperationException("No plan board found for the selected tab.");
        }
        if (lvReview == null) {
          throw new InvalidOperationException("No ListView found for the selected tab.");
        }
        if (tbSummaryReview == null) {
          throw new InvalidOperationException("No TextBox found for the selected tab.");
        }

        lvReview.RenderPlanBoard(board, 200);
        tbSummaryReview.Text = lvReview.DescribeSelection();
      } finally {
        _inReloadArchiveOps = false;
      }
    }

    private async void tcArchiveOps_SelectedIndexChanged(object sender, EventArgs e) {
      var selectedTab = tcArchiveOps.SelectedTab;
      if (selectedTab == null) return;
      await ReloadArchiveOpsTabAsync(selectedTab);
    }


    private void lvArchiveReview_SelectedIndexChanged(object sender, EventArgs e) {
      var selected = lvArchiveReview.SelectedItems;
      if (selected.Count > 0) {
        CommandRow? planRow = selected[0].Tag as CommandRow;
        string? header = selected[0].Group?.Header ?? "No Header";
        if (planRow == null) {
          tbReviewSummary.Text = "No plan selected.";
          return;
        } else {
          lbArcReviewMain.Text = $"Selected Plan: {header} ";
          tbReviewSummary.Text = lvArchiveReview.DescribeSelection();
        }
        cbArcReviewSetReady.Checked = false;
        cbArcReviewDeletePlan.Checked = false;
        btnUpdateArcReview.Visible = false;
        btnCancelArcReview.Visible = false;
      }
    }

    private void lvArchiveCommands_SelectedIndexChanged(object sender, EventArgs e) {
      var selected = lvArchiveCommands.SelectedItems;
      if (selected.Count > 0) {
        CommandRow? planRow = selected[0].Tag as CommandRow;
        string? header = selected[0].Group?.Header ?? "No Header";
        if (planRow == null) {
          lbArcOpsCurrent.Text = "No plan selected.";
          return;
        } else {
          lbArcOpsCurrent.Text = $"Selected Plan: {header} ";
          tbArchiveOpSummary.Text = lvArchiveCommands.DescribeSelection();
        }
        cbArcOpsCancelPlan.Checked = false;
        btnUpdateArcOps.Visible = false;
        btnAbortArcOps.Visible = false;
      }
    }

    private void lvArchiveResults_SelectedIndexChanged(object sender, EventArgs e) {
      var selected = lvArchiveResults.SelectedItems;
      if (selected.Count > 0) {
        CommandRow? planRow = selected[0].Tag as CommandRow;
        string? header = selected[0].Group?.Header ?? "No Header";
        if (planRow == null) {
          tbArchiveResultsSummary.Text = "No plan selected.";
          lvArchiveResults.Text = "";
          return;
        } else {
          lbArcResultPlan.Text = $"Selected Plan: {header} ";
          tbArchiveResultsSummary.Text = lvArchiveResults.DescribeSelection();
        }
        cbArcResultRestore.Checked = false;
        cbArcResultDeletePlan.Checked = false;
        btnUpdateArcResult.Visible = false;
        btnAbortArcResult.Visible = false;
      }
    }


    private void cbArcReviewSetReady_CheckedChanged(object sender, EventArgs e) {
      bool updated = cbArcReviewSetReady.Checked || cbArcReviewDeletePlan.Checked;
      btnUpdateArcReview.Visible = updated;
      btnCancelArcReview.Visible = updated;
    }

    private void btnCancelArcReview_Click(object sender, EventArgs e) {
      cbArcReviewSetReady.Checked = false;
      cbArcReviewDeletePlan.Checked = false;
      btnUpdateArcReview.Visible = false;
      btnCancelArcReview.Visible = false;
    }

    private async void btnUpdateArcReview_Click(object sender, EventArgs e) {
      var selected = lvArchiveReview.SelectedItems;
      if (selected.Count == 0) {
        MessageBox.Show("No plan selected. Please select a plan to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }
      CommandRow? planRow = selected[0].Tag as CommandRow;
      if (planRow == null) {
        MessageBox.Show("Selected item is not a valid plan. Please select a valid plan to update.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }
      DoLogMessage($"do set planRow id: {planRow.AssetPlanId}");
      bool isSetReady = cbArcReviewSetReady.Checked;
      bool isDelete = cbArcReviewDeletePlan.Checked;
      cbArcReviewSetReady.Checked = false;
      cbArcReviewDeletePlan.Checked = false;
      btnUpdateArcReview.Visible = false;
      btnCancelArcReview.Visible = false;

      if (isDelete) {
        var r = await _appDataService.ChangePlanStatus(planRow.AssetPlanId, PlanAction.Delete, true);
        lbArcReviewMain.Text = "";
        await ReloadArchiveOpsTabAsync(tpArchiveReview);
      } else if (isSetReady) {
        var r = await _appDataService.ChangePlanStatus(planRow.AssetPlanId, PlanAction.Approve, false);
        if (r.IsStale) {
          var choice = MessageBox.Show(this, r.Message + "\n\nYes = Rebuild   No = Approve anyway",
            "Plan is stale", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

          if (choice == DialogResult.Yes) {
            var br = await _appDataService.BuildPlanReplica(r.PolicyItemId);
          } else if (choice == DialogResult.No)
            r = await _appDataService.ChangePlanStatus(planRow.AssetPlanId, PlanAction.Approve, true);
          else return;
        }
        lbArcReviewMain.Text = "";
        await ReloadArchiveOpsTabAsync(tpArchiveReview);
      }
    }


    private void cbArcOpsCancelPlan_CheckedChanged(object sender, EventArgs e) {
      bool isCancel = cbArcOpsCancelPlan.Checked;
      btnUpdateArcOps.Visible = isCancel;
      btnAbortArcOps.Visible = isCancel;
    }

    private void btnAbortArcOps_Click(object sender, EventArgs e) {
      btnUpdateArcOps.Visible = false;
      btnAbortArcOps.Visible = false;
    }

    private async void btnUpdateArcOps_Click(object sender, EventArgs e) {
      bool isCancel = cbArcOpsCancelPlan.Checked;
      cbArcOpsCancelPlan.Checked = false;
      btnUpdateArcOps.Visible = false;
      btnAbortArcOps.Visible = false;

      if (isCancel) {
        var selected = lvArchiveCommands.SelectedItems;
        if (selected.Count == 0) {
          MessageBox.Show("No plan selected. Please select a plan to cancel.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
          return;
        }
        CommandRow? planRow = selected[0].Tag as CommandRow;
        if (planRow == null) {
          MessageBox.Show("Selected item is not a valid plan. Please select a valid plan to cancel.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
          return;
        }
        var r = await _appDataService.ChangePlanStatus(planRow.AssetPlanId, PlanAction.Cancel, true);
        DoLogMessage($"Canceled AssetPlan Id: {planRow.AssetPlanId}");
        lbArcOpsCurrent.Text = "";
        await ReloadArchiveOpsTabAsync(tpArchiveCommands);
      }
    }


    private void cbArcResultRestore_CheckedChanged(object sender, EventArgs e) {
      bool isRestore = cbArcResultRestore.Checked || cbArcResultDeletePlan.Checked;
      btnUpdateArcResult.Visible = isRestore;
      btnAbortArcResult.Visible = isRestore;
    }

    private void btnAbortArcResult_Click(object sender, EventArgs e) {
      btnUpdateArcResult.Visible = false;
      btnAbortArcResult.Visible = false;
    }

    private async void btnUpdateArcResult_Click(object sender, EventArgs e) {
      var selected = lvArchiveResults.SelectedItems;
      if (selected.Count == 0) {
        MessageBox.Show("No plan selected. Please select a plan to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }
      CommandRow? planRow = selected[0].Tag as CommandRow;
      if (planRow == null) {
        MessageBox.Show("Selected item is not a valid plan. Please select a valid plan to update.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }
      bool isSetReady = cbArcResultRestore.Checked;
      bool isDelete = cbArcResultDeletePlan.Checked;

      if (isDelete) {
        var r = await _appDataService.ChangePlanStatus(planRow.AssetPlanId, PlanAction.Delete, true);
        lbArcResultPlan.Text = "";
        await ReloadArchiveOpsTabAsync(tpArchiveCompletes);
      } else if (isSetReady) {
        var r = await _appDataService.ChangePlanStatus(planRow.AssetPlanId, PlanAction.Approve, false);
        if (r.IsStale) {
          var choice = MessageBox.Show(this, r.Message + "\n\nYes = Rebuild   No = Approve anyway",
            "Plan is stale", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

          if (choice == DialogResult.Yes) {
            var br = await _appDataService.BuildPlanReplica(r.PolicyItemId);
          } else if (choice == DialogResult.No)
            r = await _appDataService.ChangePlanStatus(planRow.AssetPlanId, PlanAction.Approve, true);
          else return;
        }
        lbArcResultPlan.Text = "";
        await ReloadArchiveOpsTabAsync(tpArchiveCompletes);
      }


    }

    #endregion
    #region Archive Ops Tab Run handlers
    bool _archiveEngineRunning = false;
    bool _isArchiveStopping = false;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ArchiveEngineRunning {
      get { return _archiveEngineRunning; }
      set {
        _archiveEngineRunning = value;
        if (_archiveEngineRunning) {
          lbArcOpsCurrent.Text = "Status: Pipeline Running";
          btnArchiveOpsStartStop.Text = "Stop";
          _isArchiveStopping = false;
        } else {
          if (!_isArchiveStopping) {
            lbArcOpsCurrent.Text = "Status: Pipeline Stopping";
            btnArchiveOpsStartStop.Text = "Waiting";
            btnArchiveOpsStartStop.Enabled = false;
            _isArchiveStopping = true;
          } else {
            lbArcOpsCurrent.Text = "Status: Pipeline Stopped";
            btnArchiveOpsStartStop.Text = "Start";
            btnArchiveOpsStartStop.Enabled = true;
            _isArchiveStopping = false;
          }
        }
      }
    }


    CancellationTokenSource? _archiveCts;
    bool _archiveTickInFlight;

    private async void btnArchiveOpsStartStop_Click(object sender, EventArgs e) {
      if (btnArchiveOpsStartStop.Text == "Start") {
        if (_swarmNode != null) {
          var shouldContinue = await _swarmNode.SetLineAsync(SwarmLines.Archive, true);
          if (!shouldContinue) {
            MessageBox.Show("Machine is currently busy running another line.", "Machine Line Busy", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
          }
        }
        _archiveCts?.Dispose();
        _archiveCts = new CancellationTokenSource();
        ArchiveEngineRunning = true;
        tRunArchiveLine.Enabled = true;
      } else {
        _archiveCts?.Cancel();
        ArchiveEngineRunning = false;
        if (!_archiveTickInFlight) {
          tRunArchiveLine.Enabled = false;
          ArchiveEngineRunning = false;
        }
      }
    }

    delegate void SetMsgCallback(string msg);
    public void SetProgress(string msg) {
      if (this.lbArcOpsCurrent.InvokeRequired) {
        SetMsgCallback d = new(SetProgress);
        this.BeginInvoke(d, new object[] { msg });
      } else {
        lbArcOpsCurrent.Text = msg;
      }
    }

    private async void tRunArchiveLine_Tick(object sender, EventArgs e) {
      tRunArchiveLine.Enabled = false;
      _archiveTickInFlight = true;
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var r = await Task.Run(() => mediator.Send(
          new ExecuteNextArchiveOpsCommand(_harnessId, _instanceId.ToString(), 10) {
            Progress = new Progress<string>(s => SetProgress(s))
          }, _archiveCts!.Token));

        DoLogMessage(r.Message);

        if (r.Outcome == ArchiveOpOutcome.Idle) {
          _isArchiveStopping = true;
        } else {
          if (cbCoolDown.Checked) {
            var delay = TimeSpan.FromSeconds(edCoolDownMs.Value.AsInt());
            DoLogMessage($"Cooling down for {delay.TotalSeconds} seconds before next archive operation.");
            await Task.Delay(delay, _archiveCts!.Token);
          }
        }

      } catch (OperationCanceledException) {
        // Stop pressed mid-batch; the handler already released its claims
        DoLogMessage($"ArchiveOps canceled.");
        _isArchiveStopping = true;
      } catch (Exception ex) {
        DoLogMessage($"ArchiveOps error: {ex.Message}");
        _isArchiveStopping = true;
      } finally {
        _archiveTickInFlight = false;
      }

      if (_isArchiveStopping || !_archiveEngineRunning) {
        if (_swarmNode != null) {
          await _swarmNode.SetLineAsync(SwarmLines.Archive, false);
        }
        _isArchiveStopping = true;
        ArchiveEngineRunning = false;            // -> "Stopped"
        await ReloadArchiveOpsTabAsync(tpArchiveCommands);
        return;
      }
      tRunArchiveLine.Enabled = true;
    }


    #endregion

    #region Mediator Log Tab

    private void splitContainer4_Panel1_Resize(object sender, EventArgs e) {
      btnLogRefresh.Left = scLogViewerRoot.Panel1.Width - btnLogRefresh.Width - 10;
      lvLog.Height = scLogViewerRoot.Panel1.Height - btnLogRefresh.Top - btnLogRefresh.Height - 10;
    }


    // The list row: no JSON. Input/output are fetched only for the selected row.
    private sealed record LogRow(int Id, DateTime CalledAtUtc, string OpName, int DurationMs, bool Success, int SessionId, string? ErrorSnippet);

    private readonly List<LogRow> _logRows = new();   // newest first; index == ListView row
    private const int LogPageSize = 500;
    private bool _logBusy;                            // one query at a time (refresh or load-older)
    private bool _logHasOlder = true;
    private int _logDetailVersion;                    // drops detail results that arrive after the selection moved

    // Call once from Form1_Shown.
    private void SetupLogListView() {
      lvLog.View = View.Details;
      lvLog.FullRowSelect = true;
      lvLog.MultiSelect = false;
      lvLog.HideSelection = false;
      lvLog.VirtualMode = true;                       // 20k rows cost nothing; only visible rows are built
      lvLog.Columns.Add("Id", 70, HorizontalAlignment.Right);
      lvLog.Columns.Add("Called", 140);
      lvLog.Columns.Add("Op", 280);
      lvLog.Columns.Add("ms", 60, HorizontalAlignment.Right);
      lvLog.Columns.Add("OK", 40);
      lvLog.Columns.Add("Session", 60, HorizontalAlignment.Right);
      lvLog.Columns.Add("Error", 400);
      lvLog.RetrieveVirtualItem += LvLog_RetrieveVirtualItem;
      // lvLog.SelectedIndexChanged += LvLog_SelectedIndexChanged;
      btnLogRefresh.Click += async (_, _) => await RenderLogAsync();
    }

    /// <summary>
    /// Pulls rows newer than the top row and puts them on top, keeping the selection and,
    /// if you've scrolled down, your place. First call loads the newest page.
    /// </summary>
    private async Task RenderLogAsync() {
      if (_logBusy) return;
      _logBusy = true;
      try {
        int? afterId = _logRows.Count > 0 ? _logRows[0].Id : null;
        var newer = await QueryLogRowsAsync(afterId, beforeId: null, LogPageSize);
        if (newer.Count == 0) return;

        var selectedId = SelectedLogRow()?.Id;
        var topIndex = lvLog.VirtualListSize > 0 ? lvLog.TopItem?.Index ?? 0 : 0;

        if (afterId.HasValue && newer.Count == LogPageSize) {
          // More arrived than one page: there's a gap between this page and what we hold. Start over from the top.
          _logRows.Clear();
          _logHasOlder = true;
          topIndex = 0;
        }
        _logRows.InsertRange(0, newer);

        lvLog.VirtualListSize = _logRows.Count;
        RestoreLogSelection(selectedId);
        if (topIndex > 0 && topIndex + newer.Count < _logRows.Count) {
          lvLog.TopItem = lvLog.Items[topIndex + newer.Count];   // reading lower down: don't get pushed
        }
        lvLog.Invalidate();
      } catch (Exception ex) {
        DoLogMessage("Mediator log refresh: " + ex.Message);
      } finally {
        _logBusy = false;
      }
    }

    // Scrolling near the bottom pages in older rows (keyset on Id, so it stays fast at any depth).
    private async Task LoadOlderLogRowsAsync() {
      if (_logBusy || !_logHasOlder || _logRows.Count == 0) return;
      _logBusy = true;
      try {
        var older = await QueryLogRowsAsync(afterId: null, beforeId: _logRows[^1].Id, LogPageSize);
        if (older.Count < LogPageSize) _logHasOlder = false;
        if (older.Count == 0) return;
        _logRows.AddRange(older);
        lvLog.VirtualListSize = _logRows.Count;
      } catch (Exception ex) {
        DoLogMessage("Mediator log page: " + ex.Message);
      } finally {
        _logBusy = false;
      }
    }

    private async Task<List<LogRow>> QueryLogRowsAsync(int? afterId, int? beforeId, int take) {
      await using var db = await _dbFactory.CreateDbContextAsync();
      var q = db.McpLogEntries.AsNoTracking();
      if (afterId is int a) q = q.Where(l => l.Id > a);
      if (beforeId is int b) q = q.Where(l => l.Id < b);
      return await q
        .OrderByDescending(l => l.Id)                 // clustered PK: a seek, no sort
        .Take(take)
        .Select(l => new LogRow(l.Id, l.CalledAt, l.OpName, l.DurationMs, l.Success, l.SessionId,
                                l.ErrorMsg != null ? l.ErrorMsg.Substring(0, 300) : null))
        .ToListAsync();
    }

    private void LvLog_RetrieveVirtualItem(object? sender, RetrieveVirtualItemEventArgs e) {
      var r = _logRows[e.ItemIndex];
      var item = new ListViewItem(r.Id.ToString());
      item.SubItems.Add(r.CalledAtUtc.ToLocalTime().ToString("MM-dd HH:mm:ss.fff"));
      item.SubItems.Add(r.OpName);
      item.SubItems.Add(r.DurationMs.ToString());
      item.SubItems.Add(r.Success ? "✓" : "✗");
      item.SubItems.Add(r.SessionId.ToString());
      item.SubItems.Add(r.ErrorSnippet ?? "");
      if (!r.Success) item.ForeColor = Color.Firebrick;
      else if (r.DurationMs >= 1000) item.ForeColor = Color.DarkOrange;   // slow ones stand out
      e.Item = item;

      if (e.ItemIndex >= _logRows.Count - 50 && _logHasOlder && !_logBusy) {
        BeginInvoke(new Action(async () => await LoadOlderLogRowsAsync()));
      }
    }

    private async void LvLog_SelectedIndexChanged(object? sender, EventArgs e) {
      var row = SelectedLogRow();
      if (row == null) return;
      var version = ++_logDetailVersion;
      try {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var d = await db.McpLogEntries.AsNoTracking()
          .Where(l => l.Id == row.Id)
          .Select(l => new { l.InputJson, l.OutputJson, l.ErrorMsg })
          .FirstOrDefaultAsync();
        if (version != _logDetailVersion || d == null) return;   // user moved on while we were loading
        tbLogInput.Text = d.InputJson.TryToPretty();
        tbLogOutput.Text = d.OutputJson != null ? d.OutputJson.TryToPretty() : (d.ErrorMsg ?? "");
      } catch (Exception ex) {
        DoLogMessage("Mediator log detail: " + ex.Message);
      }
    }

    private LogRow? SelectedLogRow() =>
      lvLog.SelectedIndices.Count > 0 && lvLog.SelectedIndices[0] < _logRows.Count ? _logRows[lvLog.SelectedIndices[0]] : null;

    private void RestoreLogSelection(int? id) {
      if (id == null) return;
      var idx = _logRows.FindIndex(r => r.Id == id);
      if (idx < 0) return;
      _logDetailVersion++;                            // same row; skip a detail reload if the event fires
      lvLog.SelectedIndices.Clear();
      lvLog.SelectedIndices.Add(idx);
    }

    private void tpLogViewer_Enter(object sender, EventArgs e) {
      if (!tRefreshLogViewer.Enabled) { 
        tRefreshLogViewer.Enabled = true;
      }      
    }

    private void tpLogViewer_Leave(object sender, EventArgs e) {
      if (tRefreshLogViewer.Enabled) {
        tRefreshLogViewer.Enabled = false;
      }
    }

    private async void tRefreshLogViewer_Tick(object sender, EventArgs e) {
      await RenderLogAsync();
    }



    #endregion


    //  -- end of form and namespace below, no need to edit. 
  }
}