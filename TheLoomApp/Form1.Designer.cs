namespace TheLoomApp {
  partial class Form1 {
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      components = new System.ComponentModel.Container();
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
      splitContainer1 = new SplitContainer();
      splitContainer2 = new SplitContainer();
      btnChangeDetected = new Button();
      tvKb = new TreeView();
      cmsTreeMenus = new ContextMenuStrip(components);
      miReloadTree = new ToolStripMenuItem();
      miMoveItemUp = new ToolStripMenuItem();
      miDuplicateItem = new ToolStripMenuItem();
      miSepRefreshBottom = new ToolStripSeparator();
      miAddGithubToken = new ToolStripMenuItem();
      miAddDigitalOperator = new ToolStripMenuItem();
      miAddOrgRole = new ToolStripMenuItem();
      miAddWorkGroup = new ToolStripMenuItem();
      miAddOrgDesk = new ToolStripMenuItem();
      miAddDeskTodo = new ToolStripMenuItem();
      miAddForeachTodo = new ToolStripMenuItem();
      miAddOrgFolder = new ToolStripMenuItem();
      miAddOrgFile = new ToolStripMenuItem();
      miAddOrgRssFolder = new ToolStripMenuItem();
      miAddRssChannel = new ToolStripMenuItem();
      miResyncChannel = new ToolStripMenuItem();
      miAddRssLinkedHtml = new ToolStripMenuItem();
      miResolveLink = new ToolStripMenuItem();
      miExtractLinks = new ToolStripMenuItem();
      miAddPattern = new ToolStripMenuItem();
      miAddPatDimension = new ToolStripMenuItem();
      miAddPatDimOption = new ToolStripMenuItem();
      miGetNextDraw = new ToolStripMenuItem();
      miAddComfyWorkflow = new ToolStripMenuItem();
      miAddComfyWfParam = new ToolStripMenuItem();
      miAddComfyOpFolder = new ToolStripMenuItem();
      miAddComfyTodo = new ToolStripMenuItem();
      miRelocateMedia = new ToolStripMenuItem();
      miAddProjectRoot = new ToolStripMenuItem();
      miAddSubProject = new ToolStripMenuItem();
      miAddGitHubRepo = new ToolStripMenuItem();
      miDoGitClone = new ToolStripMenuItem();
      miDoGitRefStatus = new ToolStripMenuItem();
      miDoCheckout = new ToolStripMenuItem();
      miAddRealm = new ToolStripMenuItem();
      miAddStory = new ToolStripMenuItem();
      miAddScene = new ToolStripMenuItem();
      miAddBeat = new ToolStripMenuItem();
      miAddCallSheet = new ToolStripMenuItem();
      miAddCharacter = new ToolStripMenuItem();
      miAddPerformance = new ToolStripMenuItem();
      miAddObserved = new ToolStripMenuItem();
      miAddMusicAlbum = new ToolStripMenuItem();
      miAddMusicTrack = new ToolStripMenuItem();
      miAddLinkedOn = new ToolStripMenuItem();
      miAddSolution = new ToolStripMenuItem();
      miAddSolutionImport = new ToolStripMenuItem();
      miAddFile = new ToolStripMenuItem();
      miAddTestSuite = new ToolStripMenuItem();
      miAddLibrary = new ToolStripMenuItem();
      miAddDiModel = new ToolStripMenuItem();
      miAddNamespace = new ToolStripMenuItem();
      miAddClass = new ToolStripMenuItem();
      miAddClassImport = new ToolStripMenuItem();
      miAddClassProp = new ToolStripMenuItem();
      miAddClassMethod = new ToolStripMenuItem();
      miAddClassMethodParam = new ToolStripMenuItem();
      miAddEntity = new ToolStripMenuItem();
      miAddEntityProperty = new ToolStripMenuItem();
      miAddGameRoom = new ToolStripMenuItem();
      miAddChessGame = new ToolStripMenuItem();
      miAddArchive = new ToolStripMenuItem();
      miAddReplicaPolicy = new ToolStripMenuItem();
      miAddOffloadPolicy = new ToolStripMenuItem();
      miReSyncArchive = new ToolStripMenuItem();
      miBuildPlan = new ToolStripMenuItem();
      miAddSurvey = new ToolStripMenuItem();
      miAddQuestion = new ToolStripMenuItem();
      miAddOption = new ToolStripMenuItem();
      miSepAddBottom = new ToolStripSeparator();
      miGenerate = new ToolStripMenuItem();
      miSepGenBottom = new ToolStripSeparator();
      miEmptyDesk = new ToolStripMenuItem();
      miRemoveCompletedTodo = new ToolStripMenuItem();
      miDeleteItem = new ToolStripMenuItem();
      miRunTestSuite = new ToolStripMenuItem();
      ilTreeImages = new ImageList(components);
      splitContainer3 = new SplitContainer();
      tabControl1 = new TabControl();
      tpSettings = new TabPage();
      label8 = new Label();
      lbGrokLaunch = new LinkLabel();
      label7 = new Label();
      lvActiveSwarm = new ListView();
      columnHeader1 = new ColumnHeader();
      columnHeader2 = new ColumnHeader();
      columnHeader3 = new ColumnHeader();
      columnHeader4 = new ColumnHeader();
      btnTestLine = new Button();
      lbSwarmConStatus = new Label();
      cbJoinSwarm = new CheckBox();
      cbSwarmOnStartup = new CheckBox();
      label6 = new Label();
      label5 = new Label();
      edCoolDownMs = new NumericUpDown();
      cbCoolDown = new CheckBox();
      lbClaudeLaunch = new LinkLabel();
      btnImportOrgDocs = new Button();
      cbShowSessions = new CheckBox();
      cbShowPkgInLib = new CheckBox();
      btnShowErrors = new Button();
      btnCancelAppDefaultF = new Button();
      btnSaveDefaultFolder = new Button();
      btnAppDefaultFolderBrowse = new Button();
      label2 = new Label();
      edAppDefaultFolder = new TextBox();
      tpItem = new TabPage();
      lbRelationId = new TextBox();
      btnAttemptTodo = new Button();
      btnWriteFile = new Button();
      btnGenerateDesc = new Button();
      tabControl2 = new TabControl();
      tpItemDesc = new TabPage();
      edItemDesc = new FastColoredTextBoxNS.FastColoredTextBox();
      cmsEditor = new ContextMenuStrip(components);
      miDescSelectAll = new ToolStripMenuItem();
      miDescCopy = new ToolStripMenuItem();
      miDescPaste = new ToolStripMenuItem();
      tpData = new TabPage();
      edItemData = new TextBox();
      tpHtml = new TabPage();
      wvDescription = new Microsoft.Web.WebView2.WinForms.WebView2();
      btnArchive = new Button();
      lbItemId = new Label();
      btnAbortItem = new Button();
      btnUpdateItem = new Button();
      lbType = new Label();
      lbItemName = new Label();
      edItemType = new ComboBox();
      edItemName = new TextBox();
      tpSearch = new TabPage();
      label4 = new Label();
      label3 = new Label();
      edSearchMaxResults = new NumericUpDown();
      cbSearchTypeFilter = new ComboBox();
      tbSearchResults = new TextBox();
      btnSearchText = new Button();
      lbSearchText = new Label();
      tbSearchText = new TextBox();
      tpMain = new TabPage();
      tcMainSchedule = new TabControl();
      tpReview = new TabPage();
      cbDeleteNotReady = new CheckBox();
      btnAbortReadUpdate = new Button();
      btnUpdateReady = new Button();
      cbSetReadyfromReview = new CheckBox();
      edReadyRefItem = new TextBox();
      edReadyPrompt = new TextBox();
      edReadyTodoName = new TextBox();
      labelNotReady = new Label();
      lbNotReady = new ListBox();
      tpSchedule = new TabPage();
      cbHarness = new ComboBox();
      btnAbortWorking = new Button();
      btnUpdateWorking = new Button();
      cbReadyWorking = new CheckBox();
      edWorkingRefItem = new TextBox();
      edWorkingPrompt = new TextBox();
      edWorkingName = new TextBox();
      lbWorkingStatus = new Label();
      btnStartStop = new Button();
      lbReady = new ListBox();
      tpResults = new TabPage();
      cbDeleteResult = new CheckBox();
      btnCancelUpdateResultStatus = new Button();
      btnUpdateResultStatus = new Button();
      cbArchiveResult = new CheckBox();
      edResultTodoDetails = new TextBox();
      cbTodoResultType = new ComboBox();
      label1 = new Label();
      lbTodoResults = new ListBox();
      tpComfy = new TabPage();
      tcComfyScheduleSwitch = new TabControl();
      tpComfyReadyReview = new TabPage();
      cbComfyReadyDoDelete = new CheckBox();
      btnAbortComfyReadyTodoUpdate = new Button();
      btnUpdateComfyReadyTodo = new Button();
      cbComfyReadySetReady = new CheckBox();
      edComfyReadyPreview = new TextBox();
      lbComfyNotReady = new ListBox();
      tpComfySchedule = new TabPage();
      lbComfyWorkingStatus = new Label();
      btnAbortComfyScheduleTodoUpdate = new Button();
      btnUpdateComfyScheduleTodo = new Button();
      cbComfyScheduleSetReady = new CheckBox();
      edComfySchedulePreview = new TextBox();
      btnAttemptComfyTodo = new Button();
      lbComfySchedule = new ListBox();
      tpComfyResultReview = new TabPage();
      cbComfyResultDoDelete = new CheckBox();
      btnAbortComfyResultTodoUpdate = new Button();
      btnUpdateComfyResultTodo = new Button();
      cbComfyResultSetReady = new CheckBox();
      edComfyResultPreview = new TextBox();
      lbComfyResult = new ListBox();
      tpArchiveOps = new TabPage();
      tcArchiveOps = new TabControl();
      tpArchiveReview = new TabPage();
      cbArcReviewDeletePlan = new CheckBox();
      btnCancelArcReview = new Button();
      btnUpdateArcReview = new Button();
      cbArcReviewSetReady = new CheckBox();
      lbArcReviewMain = new Label();
      tbReviewSummary = new TextBox();
      lvArchiveReview = new ListView();
      lvcArcReviewSelect = new ColumnHeader();
      lvcArcReviewSize = new ColumnHeader();
      lvcArcReviewSource = new ColumnHeader();
      lvcArcReviewTarget = new ColumnHeader();
      lvcArcReviewInfo = new ColumnHeader();
      tpArchiveCommands = new TabPage();
      btnAbortArcOps = new Button();
      btnUpdateArcOps = new Button();
      cbArcOpsCancelPlan = new CheckBox();
      lbArcOpsCurrent = new Label();
      btnArchiveOpsStartStop = new Button();
      tbArchiveOpSummary = new TextBox();
      lvArchiveCommands = new ListView();
      lvcArcCmdSelect = new ColumnHeader();
      lvcArcCmdSize = new ColumnHeader();
      lvcArcCmdSource = new ColumnHeader();
      lvcArcCmdTarget = new ColumnHeader();
      lvcArcCmdInfo = new ColumnHeader();
      tpArchiveCompletes = new TabPage();
      cbArcResultDeletePlan = new CheckBox();
      btnAbortArcResult = new Button();
      btnUpdateArcResult = new Button();
      cbArcResultRestore = new CheckBox();
      lbArcResultPlan = new Label();
      tbArchiveResultsSummary = new TextBox();
      lvArchiveResults = new ListView();
      lvcArcResultSelect = new ColumnHeader();
      lvcArcResultSize = new ColumnHeader();
      lvcArcResultSource = new ColumnHeader();
      lvcArcResultTarget = new ColumnHeader();
      lvcArcResultInfo = new ColumnHeader();
      tpLogViewer = new TabPage();
      scLogViewerRoot = new SplitContainer();
      btnLogRefresh = new Button();
      lvLog = new ListView();
      scLogViewerBottom = new SplitContainer();
      tbLogInput = new FastColoredTextBoxNS.FastColoredTextBox();
      tbLogOutput = new FastColoredTextBoxNS.FastColoredTextBox();
      tbErrorOut = new TextBox();
      tsErrorPopup = new ToolStrip();
      toolStripLabel1 = new ToolStripLabel();
      tsBtnDismiss = new ToolStripButton();
      splitter1 = new Splitter();
      tRun = new System.Windows.Forms.Timer(components);
      tRunComfy = new System.Windows.Forms.Timer(components);
      tSwarm = new System.Windows.Forms.Timer(components);
      tLog = new System.Windows.Forms.Timer(components);
      tRunArchiveLine = new System.Windows.Forms.Timer(components);
      tRefreshLogViewer = new System.Windows.Forms.Timer(components);
      ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
      splitContainer1.Panel1.SuspendLayout();
      splitContainer1.Panel2.SuspendLayout();
      splitContainer1.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
      splitContainer2.Panel1.SuspendLayout();
      splitContainer2.Panel2.SuspendLayout();
      splitContainer2.SuspendLayout();
      cmsTreeMenus.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)splitContainer3).BeginInit();
      splitContainer3.Panel1.SuspendLayout();
      splitContainer3.Panel2.SuspendLayout();
      splitContainer3.SuspendLayout();
      tabControl1.SuspendLayout();
      tpSettings.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)edCoolDownMs).BeginInit();
      tpItem.SuspendLayout();
      tabControl2.SuspendLayout();
      tpItemDesc.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)edItemDesc).BeginInit();
      cmsEditor.SuspendLayout();
      tpData.SuspendLayout();
      tpHtml.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)wvDescription).BeginInit();
      tpSearch.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)edSearchMaxResults).BeginInit();
      tpMain.SuspendLayout();
      tcMainSchedule.SuspendLayout();
      tpReview.SuspendLayout();
      tpSchedule.SuspendLayout();
      tpResults.SuspendLayout();
      tpComfy.SuspendLayout();
      tcComfyScheduleSwitch.SuspendLayout();
      tpComfyReadyReview.SuspendLayout();
      tpComfySchedule.SuspendLayout();
      tpComfyResultReview.SuspendLayout();
      tpArchiveOps.SuspendLayout();
      tcArchiveOps.SuspendLayout();
      tpArchiveReview.SuspendLayout();
      tpArchiveCommands.SuspendLayout();
      tpArchiveCompletes.SuspendLayout();
      tpLogViewer.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)scLogViewerRoot).BeginInit();
      scLogViewerRoot.Panel1.SuspendLayout();
      scLogViewerRoot.Panel2.SuspendLayout();
      scLogViewerRoot.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)scLogViewerBottom).BeginInit();
      scLogViewerBottom.Panel1.SuspendLayout();
      scLogViewerBottom.Panel2.SuspendLayout();
      scLogViewerBottom.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)tbLogInput).BeginInit();
      ((System.ComponentModel.ISupportInitialize)tbLogOutput).BeginInit();
      tsErrorPopup.SuspendLayout();
      SuspendLayout();
      // 
      // splitContainer1
      // 
      splitContainer1.BackColor = SystemColors.ActiveCaption;
      splitContainer1.Dock = DockStyle.Fill;
      splitContainer1.Location = new Point(0, 0);
      splitContainer1.Margin = new Padding(3, 2, 3, 2);
      splitContainer1.Name = "splitContainer1";
      // 
      // splitContainer1.Panel1
      // 
      splitContainer1.Panel1.Controls.Add(splitContainer2);
      // 
      // splitContainer1.Panel2
      // 
      splitContainer1.Panel2.BackColor = SystemColors.Control;
      splitContainer1.Panel2.Controls.Add(splitContainer3);
      splitContainer1.Panel2.Controls.Add(splitter1);
      splitContainer1.Size = new Size(840, 661);
      splitContainer1.SplitterDistance = 247;
      splitContainer1.TabIndex = 0;
      splitContainer1.SplitterMoved += splitContainer1_SplitterMoved;
      // 
      // splitContainer2
      // 
      splitContainer2.BackColor = SystemColors.ActiveCaption;
      splitContainer2.Dock = DockStyle.Fill;
      splitContainer2.Location = new Point(0, 0);
      splitContainer2.Margin = new Padding(3, 2, 3, 2);
      splitContainer2.Name = "splitContainer2";
      splitContainer2.Orientation = Orientation.Horizontal;
      // 
      // splitContainer2.Panel1
      // 
      splitContainer2.Panel1.BackColor = SystemColors.Control;
      splitContainer2.Panel1.Controls.Add(btnChangeDetected);
      // 
      // splitContainer2.Panel2
      // 
      splitContainer2.Panel2.Controls.Add(tvKb);
      splitContainer2.Size = new Size(247, 661);
      splitContainer2.SplitterDistance = 61;
      splitContainer2.SplitterWidth = 3;
      splitContainer2.TabIndex = 0;
      // 
      // btnChangeDetected
      // 
      btnChangeDetected.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      btnChangeDetected.BackColor = Color.Lavender;
      btnChangeDetected.Location = new Point(10, 10);
      btnChangeDetected.Name = "btnChangeDetected";
      btnChangeDetected.Size = new Size(222, 41);
      btnChangeDetected.TabIndex = 0;
      btnChangeDetected.Text = "Reload Tree";
      btnChangeDetected.UseVisualStyleBackColor = false;
      btnChangeDetected.Click += btnChangeDetected_Click;
      // 
      // tvKb
      // 
      tvKb.AllowDrop = true;
      tvKb.ContextMenuStrip = cmsTreeMenus;
      tvKb.Dock = DockStyle.Fill;
      tvKb.ImageIndex = 0;
      tvKb.ImageList = ilTreeImages;
      tvKb.Location = new Point(0, 0);
      tvKb.Margin = new Padding(3, 2, 3, 2);
      tvKb.Name = "tvKb";
      tvKb.SelectedImageIndex = 0;
      tvKb.Size = new Size(247, 597);
      tvKb.TabIndex = 0;
      tvKb.BeforeExpand += TvKb_BeforeExpand;
      tvKb.ItemDrag += tvKb_ItemDrag;
      tvKb.AfterSelect += tvKb_AfterSelect;
      tvKb.DragDrop += tvKb_DragDrop;
      tvKb.DragEnter += tvKb_DragEnter;
      tvKb.DragOver += tvKb_DragOver;
      tvKb.MouseDown += tvKb_MouseDown;
      // 
      // cmsTreeMenus
      // 
      cmsTreeMenus.ImageScalingSize = new Size(20, 20);
      cmsTreeMenus.Items.AddRange(new ToolStripItem[] { miReloadTree, miMoveItemUp, miDuplicateItem, miSepRefreshBottom, miAddGithubToken, miAddDigitalOperator, miAddOrgRole, miAddWorkGroup, miAddOrgDesk, miAddDeskTodo, miAddForeachTodo, miAddOrgFolder, miAddOrgFile, miAddOrgRssFolder, miAddRssChannel, miResyncChannel, miAddRssLinkedHtml, miResolveLink, miExtractLinks, miAddPattern, miAddPatDimension, miAddPatDimOption, miGetNextDraw, miAddComfyWorkflow, miAddComfyWfParam, miAddComfyOpFolder, miAddComfyTodo, miRelocateMedia, miAddProjectRoot, miAddSubProject, miAddGitHubRepo, miDoGitClone, miDoGitRefStatus, miDoCheckout, miAddRealm, miAddStory, miAddScene, miAddBeat, miAddCallSheet, miAddCharacter, miAddPerformance, miAddObserved, miAddMusicAlbum, miAddMusicTrack, miAddLinkedOn, miAddSolution, miAddSolutionImport, miAddFile, miAddTestSuite, miAddLibrary, miAddDiModel, miAddNamespace, miAddClass, miAddClassImport, miAddClassProp, miAddClassMethod, miAddClassMethodParam, miAddEntity, miAddEntityProperty, miAddGameRoom, miAddChessGame, miAddArchive, miAddReplicaPolicy, miAddOffloadPolicy, miReSyncArchive, miBuildPlan, miAddSurvey, miAddQuestion, miAddOption, miSepAddBottom, miGenerate, miSepGenBottom, miEmptyDesk, miRemoveCompletedTodo, miDeleteItem, miRunTestSuite });
      cmsTreeMenus.Name = "cmsTreeMenus";
      cmsTreeMenus.Size = new Size(212, 1628);
      // 
      // miReloadTree
      // 
      miReloadTree.Name = "miReloadTree";
      miReloadTree.Size = new Size(211, 22);
      miReloadTree.Text = "Reload Projects";
      miReloadTree.Click += miReloadTree_Click;
      // 
      // miMoveItemUp
      // 
      miMoveItemUp.Name = "miMoveItemUp";
      miMoveItemUp.Size = new Size(211, 22);
      miMoveItemUp.Text = "Move Item Up";
      miMoveItemUp.Click += miMoveItemUp_Click;
      // 
      // miDuplicateItem
      // 
      miDuplicateItem.Name = "miDuplicateItem";
      miDuplicateItem.Size = new Size(211, 22);
      miDuplicateItem.Text = "Duplicate Item";
      miDuplicateItem.Click += miDuplicateItem_Click;
      // 
      // miSepRefreshBottom
      // 
      miSepRefreshBottom.Name = "miSepRefreshBottom";
      miSepRefreshBottom.Size = new Size(208, 6);
      // 
      // miAddGithubToken
      // 
      miAddGithubToken.Name = "miAddGithubToken";
      miAddGithubToken.Size = new Size(211, 22);
      miAddGithubToken.Text = "Add GitHub Token";
      miAddGithubToken.Click += miAddGithubToken_Click;
      // 
      // miAddDigitalOperator
      // 
      miAddDigitalOperator.Name = "miAddDigitalOperator";
      miAddDigitalOperator.Size = new Size(211, 22);
      miAddDigitalOperator.Text = "Add Digital Operator";
      miAddDigitalOperator.Click += miAddDigitalOperator_Click;
      // 
      // miAddOrgRole
      // 
      miAddOrgRole.Name = "miAddOrgRole";
      miAddOrgRole.Size = new Size(211, 22);
      miAddOrgRole.Text = "Add Org DeskRole";
      miAddOrgRole.Click += miAddOrgRole_Click;
      // 
      // miAddWorkGroup
      // 
      miAddWorkGroup.Name = "miAddWorkGroup";
      miAddWorkGroup.Size = new Size(211, 22);
      miAddWorkGroup.Text = "Add Work Group";
      miAddWorkGroup.Click += miAddWorkGroup_Click;
      // 
      // miAddOrgDesk
      // 
      miAddOrgDesk.Name = "miAddOrgDesk";
      miAddOrgDesk.Size = new Size(211, 22);
      miAddOrgDesk.Text = "Add Desk";
      miAddOrgDesk.Click += miAddOrgDesk_Click;
      // 
      // miAddDeskTodo
      // 
      miAddDeskTodo.Name = "miAddDeskTodo";
      miAddDeskTodo.Size = new Size(211, 22);
      miAddDeskTodo.Text = "Add Desk Todo";
      miAddDeskTodo.Click += miAddDeskTodo_Click;
      // 
      // miAddForeachTodo
      // 
      miAddForeachTodo.Name = "miAddForeachTodo";
      miAddForeachTodo.Size = new Size(211, 22);
      miAddForeachTodo.Text = "Add Foreach Todo";
      miAddForeachTodo.Click += miAddForeachTodo_Click;
      // 
      // miAddOrgFolder
      // 
      miAddOrgFolder.Name = "miAddOrgFolder";
      miAddOrgFolder.Size = new Size(211, 22);
      miAddOrgFolder.Text = "Add Org Folder";
      miAddOrgFolder.Click += miAddOrgFolder_Click;
      // 
      // miAddOrgFile
      // 
      miAddOrgFile.Name = "miAddOrgFile";
      miAddOrgFile.Size = new Size(211, 22);
      miAddOrgFile.Text = "Add Org File";
      miAddOrgFile.Click += miAddOrgFile_Click;
      // 
      // miAddOrgRssFolder
      // 
      miAddOrgRssFolder.Name = "miAddOrgRssFolder";
      miAddOrgRssFolder.Size = new Size(211, 22);
      miAddOrgRssFolder.Text = "Add Org Rss Folder";
      miAddOrgRssFolder.Click += miAddOrgRssFolder_Click;
      // 
      // miAddRssChannel
      // 
      miAddRssChannel.Name = "miAddRssChannel";
      miAddRssChannel.Size = new Size(211, 22);
      miAddRssChannel.Text = "Add Rss Channel";
      miAddRssChannel.Click += miAddRssChannel_Click;
      // 
      // miResyncChannel
      // 
      miResyncChannel.Name = "miResyncChannel";
      miResyncChannel.Size = new Size(211, 22);
      miResyncChannel.Text = "Resync Channel";
      miResyncChannel.Click += miResyncChannel_Click;
      // 
      // miAddRssLinkedHtml
      // 
      miAddRssLinkedHtml.Name = "miAddRssLinkedHtml";
      miAddRssLinkedHtml.Size = new Size(211, 22);
      miAddRssLinkedHtml.Text = "Add Web Link";
      miAddRssLinkedHtml.Click += miAddRssLinkedHtml_Click;
      // 
      // miResolveLink
      // 
      miResolveLink.Name = "miResolveLink";
      miResolveLink.Size = new Size(211, 22);
      miResolveLink.Text = "Resolve Link";
      miResolveLink.Click += miResolveLink_Click;
      // 
      // miExtractLinks
      // 
      miExtractLinks.Name = "miExtractLinks";
      miExtractLinks.Size = new Size(211, 22);
      miExtractLinks.Text = "Extract Links";
      miExtractLinks.Click += miExtractLinks_Click;
      // 
      // miAddPattern
      // 
      miAddPattern.Name = "miAddPattern";
      miAddPattern.Size = new Size(211, 22);
      miAddPattern.Text = "Add Pattern";
      miAddPattern.Click += miAddPattern_Click;
      // 
      // miAddPatDimension
      // 
      miAddPatDimension.Name = "miAddPatDimension";
      miAddPatDimension.Size = new Size(211, 22);
      miAddPatDimension.Text = "Add Dimension";
      miAddPatDimension.Click += miAddPatDimension_Click;
      // 
      // miAddPatDimOption
      // 
      miAddPatDimOption.Name = "miAddPatDimOption";
      miAddPatDimOption.Size = new Size(211, 22);
      miAddPatDimOption.Text = "Add Option";
      miAddPatDimOption.Click += miAddPatDimOption_Click;
      // 
      // miGetNextDraw
      // 
      miGetNextDraw.Name = "miGetNextDraw";
      miGetNextDraw.Size = new Size(211, 22);
      miGetNextDraw.Text = "Get Next Draw";
      miGetNextDraw.Click += miGetNextDraw_Click;
      // 
      // miAddComfyWorkflow
      // 
      miAddComfyWorkflow.Name = "miAddComfyWorkflow";
      miAddComfyWorkflow.Size = new Size(211, 22);
      miAddComfyWorkflow.Text = "Add Comfy Workflow";
      miAddComfyWorkflow.Click += miAddComfyWorkflow_Click;
      // 
      // miAddComfyWfParam
      // 
      miAddComfyWfParam.Name = "miAddComfyWfParam";
      miAddComfyWfParam.Size = new Size(211, 22);
      miAddComfyWfParam.Text = "Add Workflow Param";
      miAddComfyWfParam.Click += miAddComfyWfParam_Click;
      // 
      // miAddComfyOpFolder
      // 
      miAddComfyOpFolder.Name = "miAddComfyOpFolder";
      miAddComfyOpFolder.Size = new Size(211, 22);
      miAddComfyOpFolder.Text = "Add Comfy Op Folder";
      miAddComfyOpFolder.Click += miAddComfyOpFolder_Click;
      // 
      // miAddComfyTodo
      // 
      miAddComfyTodo.Name = "miAddComfyTodo";
      miAddComfyTodo.Size = new Size(211, 22);
      miAddComfyTodo.Text = "Add Comfy Todo";
      miAddComfyTodo.Click += miAddComfyTodo_Click;
      // 
      // miRelocateMedia
      // 
      miRelocateMedia.Name = "miRelocateMedia";
      miRelocateMedia.Size = new Size(211, 22);
      miRelocateMedia.Text = "Relocate Media";
      miRelocateMedia.Click += miRelocateMedia_Click;
      // 
      // miAddProjectRoot
      // 
      miAddProjectRoot.Name = "miAddProjectRoot";
      miAddProjectRoot.Size = new Size(211, 22);
      miAddProjectRoot.Text = "Add Project Root";
      miAddProjectRoot.Click += miAddProjectRoot_Click;
      // 
      // miAddSubProject
      // 
      miAddSubProject.Name = "miAddSubProject";
      miAddSubProject.Size = new Size(211, 22);
      miAddSubProject.Text = "Add Folder";
      miAddSubProject.Click += miAddSubProject_Click;
      // 
      // miAddGitHubRepo
      // 
      miAddGitHubRepo.Name = "miAddGitHubRepo";
      miAddGitHubRepo.Size = new Size(211, 22);
      miAddGitHubRepo.Text = "Add GitHub Repo";
      miAddGitHubRepo.Click += miAddGitHubRepo_Click;
      // 
      // miDoGitClone
      // 
      miDoGitClone.Name = "miDoGitClone";
      miDoGitClone.Size = new Size(211, 22);
      miDoGitClone.Text = "Do Git Clone Repo";
      miDoGitClone.Click += miDoGitClone_Click;
      // 
      // miDoGitRefStatus
      // 
      miDoGitRefStatus.Name = "miDoGitRefStatus";
      miDoGitRefStatus.Size = new Size(211, 22);
      miDoGitRefStatus.Text = "Do Git Status Refresh";
      miDoGitRefStatus.Click += miDoGitRefStatus_Click;
      // 
      // miDoCheckout
      // 
      miDoCheckout.Name = "miDoCheckout";
      miDoCheckout.Size = new Size(211, 22);
      miDoCheckout.Text = "Do Git Checkout";
      miDoCheckout.Click += miDoCheckout_Click;
      // 
      // miAddRealm
      // 
      miAddRealm.Name = "miAddRealm";
      miAddRealm.Size = new Size(211, 22);
      miAddRealm.Text = "Add Story Realm";
      miAddRealm.Click += miAddRealm_Click;
      // 
      // miAddStory
      // 
      miAddStory.Name = "miAddStory";
      miAddStory.Size = new Size(211, 22);
      miAddStory.Text = "Add Story";
      miAddStory.Click += miAddStory_Click;
      // 
      // miAddScene
      // 
      miAddScene.Name = "miAddScene";
      miAddScene.Size = new Size(211, 22);
      miAddScene.Text = "Add Scene";
      miAddScene.Click += miAddScene_Click;
      // 
      // miAddBeat
      // 
      miAddBeat.Name = "miAddBeat";
      miAddBeat.Size = new Size(211, 22);
      miAddBeat.Text = "Add Beat";
      miAddBeat.Click += miAddBeat_Click;
      // 
      // miAddCallSheet
      // 
      miAddCallSheet.Name = "miAddCallSheet";
      miAddCallSheet.Size = new Size(211, 22);
      miAddCallSheet.Text = "Add Call Sheet";
      miAddCallSheet.Click += miAddCallSheet_Click;
      // 
      // miAddCharacter
      // 
      miAddCharacter.Name = "miAddCharacter";
      miAddCharacter.Size = new Size(211, 22);
      miAddCharacter.Text = "Add Character";
      miAddCharacter.Click += miAddCharacter_Click;
      // 
      // miAddPerformance
      // 
      miAddPerformance.Name = "miAddPerformance";
      miAddPerformance.Size = new Size(211, 22);
      miAddPerformance.Text = "Add Performance";
      miAddPerformance.Click += miAddPerformance_Click;
      // 
      // miAddObserved
      // 
      miAddObserved.Name = "miAddObserved";
      miAddObserved.Size = new Size(211, 22);
      miAddObserved.Text = "Add Observed";
      miAddObserved.Click += miAddObserved_Click;
      // 
      // miAddMusicAlbum
      // 
      miAddMusicAlbum.Name = "miAddMusicAlbum";
      miAddMusicAlbum.Size = new Size(211, 22);
      miAddMusicAlbum.Text = "Add Music Album";
      miAddMusicAlbum.Click += miAddMusicAlbum_Click;
      // 
      // miAddMusicTrack
      // 
      miAddMusicTrack.Name = "miAddMusicTrack";
      miAddMusicTrack.Size = new Size(211, 22);
      miAddMusicTrack.Text = "Add Music Track";
      miAddMusicTrack.Click += miAddMusicTrack_Click;
      // 
      // miAddLinkedOn
      // 
      miAddLinkedOn.Name = "miAddLinkedOn";
      miAddLinkedOn.Size = new Size(211, 22);
      miAddLinkedOn.Text = "Add Realms Linked On";
      miAddLinkedOn.Click += miAddLinkedOn_Click;
      // 
      // miAddSolution
      // 
      miAddSolution.Name = "miAddSolution";
      miAddSolution.Size = new Size(211, 22);
      miAddSolution.Text = "Add Solution";
      miAddSolution.Click += miAddSolution_Click;
      // 
      // miAddSolutionImport
      // 
      miAddSolutionImport.Name = "miAddSolutionImport";
      miAddSolutionImport.Size = new Size(211, 22);
      miAddSolutionImport.Text = "Add Solution Import";
      miAddSolutionImport.Click += miAddSolutionImport_Click;
      // 
      // miAddFile
      // 
      miAddFile.Name = "miAddFile";
      miAddFile.Size = new Size(211, 22);
      miAddFile.Text = "Add File";
      miAddFile.Click += miAddFile_Click;
      // 
      // miAddTestSuite
      // 
      miAddTestSuite.Name = "miAddTestSuite";
      miAddTestSuite.Size = new Size(211, 22);
      miAddTestSuite.Text = "Add Test Suite";
      miAddTestSuite.Click += miAddTestSuite_Click;
      // 
      // miAddLibrary
      // 
      miAddLibrary.Name = "miAddLibrary";
      miAddLibrary.Size = new Size(211, 22);
      miAddLibrary.Text = "Add Library";
      miAddLibrary.Click += miAddLibrary_Click;
      // 
      // miAddDiModel
      // 
      miAddDiModel.Name = "miAddDiModel";
      miAddDiModel.Size = new Size(211, 22);
      miAddDiModel.Text = "Add DI Model";
      miAddDiModel.Click += miAddDiModel_Click;
      // 
      // miAddNamespace
      // 
      miAddNamespace.Name = "miAddNamespace";
      miAddNamespace.Size = new Size(211, 22);
      miAddNamespace.Text = "Add Namespace";
      miAddNamespace.Click += miAddNamespace_Click;
      // 
      // miAddClass
      // 
      miAddClass.Name = "miAddClass";
      miAddClass.Size = new Size(211, 22);
      miAddClass.Text = "Add Class";
      miAddClass.Click += miAddClass_Click;
      // 
      // miAddClassImport
      // 
      miAddClassImport.Name = "miAddClassImport";
      miAddClassImport.Size = new Size(211, 22);
      miAddClassImport.Text = "Add Class Import";
      miAddClassImport.Click += miAddClassImport_Click;
      // 
      // miAddClassProp
      // 
      miAddClassProp.Name = "miAddClassProp";
      miAddClassProp.Size = new Size(211, 22);
      miAddClassProp.Text = "Add Class Property";
      miAddClassProp.Click += miAddClassProp_Click;
      // 
      // miAddClassMethod
      // 
      miAddClassMethod.Name = "miAddClassMethod";
      miAddClassMethod.Size = new Size(211, 22);
      miAddClassMethod.Text = "Add Class Method";
      miAddClassMethod.Click += miAddClassMethod_Click;
      // 
      // miAddClassMethodParam
      // 
      miAddClassMethodParam.Name = "miAddClassMethodParam";
      miAddClassMethodParam.Size = new Size(211, 22);
      miAddClassMethodParam.Text = "Add Class Method Param";
      miAddClassMethodParam.Click += miAddClassMethodParam_Click;
      // 
      // miAddEntity
      // 
      miAddEntity.Name = "miAddEntity";
      miAddEntity.Size = new Size(211, 22);
      miAddEntity.Text = "Add Entity";
      miAddEntity.Click += miAddEntity_Click;
      // 
      // miAddEntityProperty
      // 
      miAddEntityProperty.Name = "miAddEntityProperty";
      miAddEntityProperty.Size = new Size(211, 22);
      miAddEntityProperty.Text = "Add Entity Property";
      miAddEntityProperty.Click += miAddEntityProperty_Click;
      // 
      // miAddGameRoom
      // 
      miAddGameRoom.Name = "miAddGameRoom";
      miAddGameRoom.Size = new Size(211, 22);
      miAddGameRoom.Text = "Add Game Room";
      miAddGameRoom.Click += miAddGameRoom_Click;
      // 
      // miAddChessGame
      // 
      miAddChessGame.Name = "miAddChessGame";
      miAddChessGame.Size = new Size(211, 22);
      miAddChessGame.Text = "Add Chess Game";
      miAddChessGame.Click += miAddChessGame_Click;
      // 
      // miAddArchive
      // 
      miAddArchive.Name = "miAddArchive";
      miAddArchive.Size = new Size(211, 22);
      miAddArchive.Text = "Add Archive";
      miAddArchive.Click += miAddArchive_Click;
      // 
      // miAddReplicaPolicy
      // 
      miAddReplicaPolicy.Name = "miAddReplicaPolicy";
      miAddReplicaPolicy.Size = new Size(211, 22);
      miAddReplicaPolicy.Text = "Add Replication Policy";
      miAddReplicaPolicy.Click += miAddReplicaPolicy_Click;
      // 
      // miAddOffloadPolicy
      // 
      miAddOffloadPolicy.Name = "miAddOffloadPolicy";
      miAddOffloadPolicy.Size = new Size(211, 22);
      miAddOffloadPolicy.Text = "Add Offload Policy";
      miAddOffloadPolicy.Click += miAddOffloadPolicy_Click;
      // 
      // miReSyncArchive
      // 
      miReSyncArchive.Name = "miReSyncArchive";
      miReSyncArchive.Size = new Size(211, 22);
      miReSyncArchive.Text = "Resync Archive";
      miReSyncArchive.Click += miReSyncArchive_Click;
      // 
      // miBuildPlan
      // 
      miBuildPlan.Name = "miBuildPlan";
      miBuildPlan.Size = new Size(211, 22);
      miBuildPlan.Text = "Build Plan";
      miBuildPlan.Click += miBuildPlan_Click;
      // 
      // miAddSurvey
      // 
      miAddSurvey.Name = "miAddSurvey";
      miAddSurvey.Size = new Size(211, 22);
      miAddSurvey.Text = "Add Survey";
      miAddSurvey.Click += miAddSurvey_Click;
      // 
      // miAddQuestion
      // 
      miAddQuestion.Name = "miAddQuestion";
      miAddQuestion.Size = new Size(211, 22);
      miAddQuestion.Text = "Add Question";
      miAddQuestion.Click += miAddQuestion_Click;
      // 
      // miAddOption
      // 
      miAddOption.Name = "miAddOption";
      miAddOption.Size = new Size(211, 22);
      miAddOption.Text = "Add Option";
      miAddOption.Click += miAddOption_Click;
      // 
      // miSepAddBottom
      // 
      miSepAddBottom.Name = "miSepAddBottom";
      miSepAddBottom.Size = new Size(208, 6);
      // 
      // miGenerate
      // 
      miGenerate.Name = "miGenerate";
      miGenerate.Size = new Size(211, 22);
      miGenerate.Text = "Generate";
      miGenerate.Click += miGenerate_Click;
      // 
      // miSepGenBottom
      // 
      miSepGenBottom.Name = "miSepGenBottom";
      miSepGenBottom.Size = new Size(208, 6);
      // 
      // miEmptyDesk
      // 
      miEmptyDesk.Name = "miEmptyDesk";
      miEmptyDesk.Size = new Size(211, 22);
      miEmptyDesk.Text = "Empy Desk Archive";
      miEmptyDesk.Click += miEmptyDesk_Click;
      // 
      // miRemoveCompletedTodo
      // 
      miRemoveCompletedTodo.Name = "miRemoveCompletedTodo";
      miRemoveCompletedTodo.Size = new Size(211, 22);
      miRemoveCompletedTodo.Text = "Archive Completed Todos";
      miRemoveCompletedTodo.Click += miRemoveCompletedTodo_Click;
      // 
      // miDeleteItem
      // 
      miDeleteItem.Name = "miDeleteItem";
      miDeleteItem.Size = new Size(211, 22);
      miDeleteItem.Text = "Delete Selected";
      miDeleteItem.Click += miDeleteItem_Click;
      // 
      // miRunTestSuite
      // 
      miRunTestSuite.Name = "miRunTestSuite";
      miRunTestSuite.Size = new Size(211, 22);
      miRunTestSuite.Text = "Run Test Suite";
      miRunTestSuite.Click += miRunTestSuite_Click;
      // 
      // ilTreeImages
      // 
      ilTreeImages.ColorDepth = ColorDepth.Depth32Bit;
      ilTreeImages.ImageStream = (ImageListStreamer)resources.GetObject("ilTreeImages.ImageStream");
      ilTreeImages.TransparentColor = Color.Transparent;
      ilTreeImages.Images.SetKeyName(0, "transparent.png");
      ilTreeImages.Images.SetKeyName(1, "folder.png");
      ilTreeImages.Images.SetKeyName(2, "callsheet.png");
      ilTreeImages.Images.SetKeyName(3, "filemodel.png");
      ilTreeImages.Images.SetKeyName(4, "DiModel.png");
      ilTreeImages.Images.SetKeyName(5, "InterfaceModel.png");
      ilTreeImages.Images.SetKeyName(6, "propertyModel.png");
      ilTreeImages.Images.SetKeyName(7, "MethodModel.png");
      ilTreeImages.Images.SetKeyName(8, "paramModel.png");
      ilTreeImages.Images.SetKeyName(9, "ClassModel.png");
      ilTreeImages.Images.SetKeyName(10, "HandlerModel.png");
      ilTreeImages.Images.SetKeyName(11, "DblCabnet.png");
      ilTreeImages.Images.SetKeyName(12, "deliverable.png");
      ilTreeImages.Images.SetKeyName(13, "story.png");
      ilTreeImages.Images.SetKeyName(14, "EntityProperty.png");
      ilTreeImages.Images.SetKeyName(15, "importBrick.png");
      ilTreeImages.Images.SetKeyName(16, "globe.png");
      ilTreeImages.Images.SetKeyName(17, "scroll.png");
      ilTreeImages.Images.SetKeyName(18, "scene.png");
      ilTreeImages.Images.SetKeyName(19, "character.png");
      ilTreeImages.Images.SetKeyName(20, "Galactic-Senate--Streamline-Font-Awesome.png");
      ilTreeImages.Images.SetKeyName(21, "Ai-Settings-Cog-Spark--Streamline-Micro.png");
      ilTreeImages.Images.SetKeyName(22, "Mail-Send--Streamline-Micro.png");
      ilTreeImages.Images.SetKeyName(23, "Inbox-Open--Streamline-Micro.png");
      ilTreeImages.Images.SetKeyName(24, "narration.png");
      ilTreeImages.Images.SetKeyName(25, "GatwayWeave.png");
      ilTreeImages.Images.SetKeyName(26, "beat.png");
      ilTreeImages.Images.SetKeyName(27, "performance.png");
      ilTreeImages.Images.SetKeyName(28, "icons8-castle-16.png");
      ilTreeImages.Images.SetKeyName(29, "icons8-locked-16.png");
      ilTreeImages.Images.SetKeyName(30, "icons8-music-16.png");
      ilTreeImages.Images.SetKeyName(31, "icons8-bank-16.png");
      ilTreeImages.Images.SetKeyName(32, "icons8-at-sign-16.png");
      ilTreeImages.Images.SetKeyName(33, "icons8-picture-16.png");
      ilTreeImages.Images.SetKeyName(34, "icons8-color-wheel-16.png");
      ilTreeImages.Images.SetKeyName(35, "icons8-slider-16.png");
      // 
      // splitContainer3
      // 
      splitContainer3.BackColor = SystemColors.ActiveCaption;
      splitContainer3.Dock = DockStyle.Fill;
      splitContainer3.Location = new Point(4, 0);
      splitContainer3.Margin = new Padding(3, 2, 3, 2);
      splitContainer3.Name = "splitContainer3";
      splitContainer3.Orientation = Orientation.Horizontal;
      // 
      // splitContainer3.Panel1
      // 
      splitContainer3.Panel1.BackColor = SystemColors.Control;
      splitContainer3.Panel1.Controls.Add(tabControl1);
      // 
      // splitContainer3.Panel2
      // 
      splitContainer3.Panel2.Controls.Add(tbErrorOut);
      splitContainer3.Panel2.Controls.Add(tsErrorPopup);
      splitContainer3.Size = new Size(585, 661);
      splitContainer3.SplitterDistance = 535;
      splitContainer3.SplitterWidth = 3;
      splitContainer3.TabIndex = 1;
      splitContainer3.SplitterMoved += splitContainer3_SplitterMoved;
      // 
      // tabControl1
      // 
      tabControl1.Controls.Add(tpSettings);
      tabControl1.Controls.Add(tpItem);
      tabControl1.Controls.Add(tpSearch);
      tabControl1.Controls.Add(tpMain);
      tabControl1.Controls.Add(tpComfy);
      tabControl1.Controls.Add(tpArchiveOps);
      tabControl1.Controls.Add(tpLogViewer);
      tabControl1.Dock = DockStyle.Fill;
      tabControl1.Location = new Point(0, 0);
      tabControl1.Margin = new Padding(3, 2, 3, 2);
      tabControl1.Name = "tabControl1";
      tabControl1.SelectedIndex = 0;
      tabControl1.Size = new Size(585, 535);
      tabControl1.TabIndex = 0;
      tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
      // 
      // tpSettings
      // 
      tpSettings.Controls.Add(label8);
      tpSettings.Controls.Add(lbGrokLaunch);
      tpSettings.Controls.Add(label7);
      tpSettings.Controls.Add(lvActiveSwarm);
      tpSettings.Controls.Add(btnTestLine);
      tpSettings.Controls.Add(lbSwarmConStatus);
      tpSettings.Controls.Add(cbJoinSwarm);
      tpSettings.Controls.Add(cbSwarmOnStartup);
      tpSettings.Controls.Add(label6);
      tpSettings.Controls.Add(label5);
      tpSettings.Controls.Add(edCoolDownMs);
      tpSettings.Controls.Add(cbCoolDown);
      tpSettings.Controls.Add(lbClaudeLaunch);
      tpSettings.Controls.Add(btnImportOrgDocs);
      tpSettings.Controls.Add(cbShowSessions);
      tpSettings.Controls.Add(cbShowPkgInLib);
      tpSettings.Controls.Add(btnShowErrors);
      tpSettings.Controls.Add(btnCancelAppDefaultF);
      tpSettings.Controls.Add(btnSaveDefaultFolder);
      tpSettings.Controls.Add(btnAppDefaultFolderBrowse);
      tpSettings.Controls.Add(label2);
      tpSettings.Controls.Add(edAppDefaultFolder);
      tpSettings.Location = new Point(4, 24);
      tpSettings.Margin = new Padding(3, 2, 3, 2);
      tpSettings.Name = "tpSettings";
      tpSettings.Padding = new Padding(3, 2, 3, 2);
      tpSettings.Size = new Size(577, 507);
      tpSettings.TabIndex = 0;
      tpSettings.Text = "Settings";
      tpSettings.UseVisualStyleBackColor = true;
      // 
      // label8
      // 
      label8.AutoSize = true;
      label8.Location = new Point(24, 197);
      label8.Name = "label8";
      label8.Size = new Size(346, 15);
      label8.TabIndex = 23;
      label8.Text = "The Grok Build Gateway launches Claude in the following folder:";
      // 
      // lbGrokLaunch
      // 
      lbGrokLaunch.AutoSize = true;
      lbGrokLaunch.Location = new Point(41, 216);
      lbGrokLaunch.Name = "lbGrokLaunch";
      lbGrokLaunch.Size = new Size(60, 15);
      lbGrokLaunch.TabIndex = 22;
      lbGrokLaunch.TabStop = true;
      lbGrokLaunch.Text = "linkLabel1";
      lbGrokLaunch.LinkClicked += lbGrokLaunch_LinkClicked;
      // 
      // label7
      // 
      label7.AutoSize = true;
      label7.Location = new Point(23, 269);
      label7.Name = "label7";
      label7.Size = new Size(166, 15);
      label7.TabIndex = 21;
      label7.Text = "Interprocess Communications";
      // 
      // lvActiveSwarm
      // 
      lvActiveSwarm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      lvActiveSwarm.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
      lvActiveSwarm.FullRowSelect = true;
      lvActiveSwarm.Location = new Point(41, 350);
      lvActiveSwarm.Name = "lvActiveSwarm";
      lvActiveSwarm.Size = new Size(524, 141);
      lvActiveSwarm.TabIndex = 20;
      lvActiveSwarm.UseCompatibleStateImageBehavior = false;
      lvActiveSwarm.View = View.Details;
      // 
      // columnHeader1
      // 
      columnHeader1.Text = "Machine";
      columnHeader1.Width = 90;
      // 
      // columnHeader2
      // 
      columnHeader2.Text = "Address";
      columnHeader2.Width = 90;
      // 
      // columnHeader3
      // 
      columnHeader3.Text = "Status";
      columnHeader3.Width = 120;
      // 
      // columnHeader4
      // 
      columnHeader4.Text = "Last Updated";
      columnHeader4.Width = 120;
      // 
      // btnTestLine
      // 
      btnTestLine.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      btnTestLine.Location = new Point(475, 312);
      btnTestLine.Name = "btnTestLine";
      btnTestLine.Size = new Size(94, 29);
      btnTestLine.TabIndex = 19;
      btnTestLine.Text = "Test Line";
      btnTestLine.UseVisualStyleBackColor = true;
      btnTestLine.Click += btnTestLine_Click;
      // 
      // lbSwarmConStatus
      // 
      lbSwarmConStatus.AutoSize = true;
      lbSwarmConStatus.Location = new Point(131, 319);
      lbSwarmConStatus.Name = "lbSwarmConStatus";
      lbSwarmConStatus.Size = new Size(129, 15);
      lbSwarmConStatus.TabIndex = 18;
      lbSwarmConStatus.Text = "Status: Not Connected.";
      // 
      // cbJoinSwarm
      // 
      cbJoinSwarm.AutoSize = true;
      cbJoinSwarm.Location = new Point(40, 318);
      cbJoinSwarm.Name = "cbJoinSwarm";
      cbJoinSwarm.Size = new Size(85, 19);
      cbJoinSwarm.TabIndex = 17;
      cbJoinSwarm.Text = "Join swarm";
      cbJoinSwarm.UseVisualStyleBackColor = true;
      cbJoinSwarm.CheckedChanged += cbJoinSwarm_CheckedChanged;
      // 
      // cbSwarmOnStartup
      // 
      cbSwarmOnStartup.AutoSize = true;
      cbSwarmOnStartup.Location = new Point(40, 295);
      cbSwarmOnStartup.Name = "cbSwarmOnStartup";
      cbSwarmOnStartup.Size = new Size(170, 19);
      cbSwarmOnStartup.TabIndex = 16;
      cbSwarmOnStartup.Text = "Auto join swarm on startup";
      cbSwarmOnStartup.UseVisualStyleBackColor = true;
      cbSwarmOnStartup.CheckedChanged += cbSwarmOnStartup_CheckedChanged;
      // 
      // label6
      // 
      label6.AutoSize = true;
      label6.Location = new Point(24, 90);
      label6.Name = "label6";
      label6.Size = new Size(181, 15);
      label6.TabIndex = 15;
      label6.Text = "Filter from the tree the following:";
      // 
      // label5
      // 
      label5.AutoSize = true;
      label5.Location = new Point(24, 158);
      label5.Name = "label5";
      label5.Size = new Size(359, 15);
      label5.TabIndex = 14;
      label5.Text = "The Claude Code Gateway launches Claude in the following folder:";
      // 
      // edCoolDownMs
      // 
      edCoolDownMs.Increment = new decimal(new int[] { 15, 0, 0, 0 });
      edCoolDownMs.Location = new Point(304, 237);
      edCoolDownMs.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
      edCoolDownMs.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
      edCoolDownMs.Name = "edCoolDownMs";
      edCoolDownMs.Size = new Size(90, 23);
      edCoolDownMs.TabIndex = 13;
      edCoolDownMs.Value = new decimal(new int[] { 30, 0, 0, 0 });
      // 
      // cbCoolDown
      // 
      cbCoolDown.AutoSize = true;
      cbCoolDown.Location = new Point(28, 239);
      cbCoolDown.Name = "cbCoolDown";
      cbCoolDown.Size = new Size(260, 19);
      cbCoolDown.TabIndex = 12;
      cbCoolDown.Text = "Cool down? inbetween runs wait in seconds:";
      cbCoolDown.UseVisualStyleBackColor = true;
      // 
      // lbClaudeLaunch
      // 
      lbClaudeLaunch.AutoSize = true;
      lbClaudeLaunch.Location = new Point(41, 177);
      lbClaudeLaunch.Name = "lbClaudeLaunch";
      lbClaudeLaunch.Size = new Size(93, 15);
      lbClaudeLaunch.TabIndex = 10;
      lbClaudeLaunch.TabStop = true;
      lbClaudeLaunch.Text = "lbClaudeLaunch";
      lbClaudeLaunch.LinkClicked += lbClaudeLaunch_LinkClicked;
      // 
      // btnImportOrgDocs
      // 
      btnImportOrgDocs.Location = new Point(45, 55);
      btnImportOrgDocs.Name = "btnImportOrgDocs";
      btnImportOrgDocs.Size = new Size(112, 23);
      btnImportOrgDocs.TabIndex = 9;
      btnImportOrgDocs.Text = "Import OrgDocs";
      btnImportOrgDocs.UseVisualStyleBackColor = true;
      btnImportOrgDocs.Click += btnImportOrgDocs_Click;
      // 
      // cbShowSessions
      // 
      cbShowSessions.AutoSize = true;
      cbShowSessions.Location = new Point(41, 134);
      cbShowSessions.Name = "cbShowSessions";
      cbShowSessions.Size = new Size(102, 19);
      cbShowSessions.TabIndex = 8;
      cbShowSessions.Text = "Show Sessions";
      cbShowSessions.UseVisualStyleBackColor = true;
      cbShowSessions.CheckedChanged += cbShowSessions_CheckedChanged;
      // 
      // cbShowPkgInLib
      // 
      cbShowPkgInLib.AutoSize = true;
      cbShowPkgInLib.Location = new Point(41, 112);
      cbShowPkgInLib.Name = "cbShowPkgInLib";
      cbShowPkgInLib.Size = new Size(182, 19);
      cbShowPkgInLib.TabIndex = 6;
      cbShowPkgInLib.Text = "Show Library Packages in tree";
      cbShowPkgInLib.UseVisualStyleBackColor = true;
      cbShowPkgInLib.CheckedChanged += cbShowPkgInLib_CheckedChanged;
      // 
      // btnShowErrors
      // 
      btnShowErrors.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      btnShowErrors.Location = new Point(163, 55);
      btnShowErrors.Name = "btnShowErrors";
      btnShowErrors.Size = new Size(80, 23);
      btnShowErrors.TabIndex = 5;
      btnShowErrors.Text = "Show Errors";
      btnShowErrors.UseVisualStyleBackColor = true;
      btnShowErrors.Click += btnShowErrors_Click;
      // 
      // btnCancelAppDefaultF
      // 
      btnCancelAppDefaultF.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      btnCancelAppDefaultF.Location = new Point(533, 19);
      btnCancelAppDefaultF.Name = "btnCancelAppDefaultF";
      btnCancelAppDefaultF.Size = new Size(36, 23);
      btnCancelAppDefaultF.TabIndex = 4;
      btnCancelAppDefaultF.Text = "✕";
      btnCancelAppDefaultF.UseVisualStyleBackColor = true;
      btnCancelAppDefaultF.Click += btnCancelAppDefaultF_Click;
      // 
      // btnSaveDefaultFolder
      // 
      btnSaveDefaultFolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      btnSaveDefaultFolder.Location = new Point(496, 19);
      btnSaveDefaultFolder.Name = "btnSaveDefaultFolder";
      btnSaveDefaultFolder.Size = new Size(36, 23);
      btnSaveDefaultFolder.TabIndex = 3;
      btnSaveDefaultFolder.Text = "✓";
      btnSaveDefaultFolder.UseVisualStyleBackColor = true;
      btnSaveDefaultFolder.Click += btnSaveDefaultFolder_Click;
      // 
      // btnAppDefaultFolderBrowse
      // 
      btnAppDefaultFolderBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      btnAppDefaultFolderBrowse.Location = new Point(460, 19);
      btnAppDefaultFolderBrowse.Name = "btnAppDefaultFolderBrowse";
      btnAppDefaultFolderBrowse.Size = new Size(36, 23);
      btnAppDefaultFolderBrowse.TabIndex = 2;
      btnAppDefaultFolderBrowse.Text = "↗";
      btnAppDefaultFolderBrowse.UseVisualStyleBackColor = true;
      btnAppDefaultFolderBrowse.Click += btnAppDefaultFolderBrowse_Click;
      // 
      // label2
      // 
      label2.AutoSize = true;
      label2.Location = new Point(22, 21);
      label2.Name = "label2";
      label2.Size = new Size(106, 15);
      label2.TabIndex = 1;
      label2.Text = "App Default Folder";
      // 
      // edAppDefaultFolder
      // 
      edAppDefaultFolder.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      edAppDefaultFolder.Location = new Point(146, 19);
      edAppDefaultFolder.Margin = new Padding(3, 2, 3, 2);
      edAppDefaultFolder.Name = "edAppDefaultFolder";
      edAppDefaultFolder.Size = new Size(310, 23);
      edAppDefaultFolder.TabIndex = 0;
      edAppDefaultFolder.TextChanged += edAppDefaultFolder_TextChanged;
      // 
      // tpItem
      // 
      tpItem.Controls.Add(lbRelationId);
      tpItem.Controls.Add(btnAttemptTodo);
      tpItem.Controls.Add(btnWriteFile);
      tpItem.Controls.Add(btnGenerateDesc);
      tpItem.Controls.Add(tabControl2);
      tpItem.Controls.Add(btnArchive);
      tpItem.Controls.Add(lbItemId);
      tpItem.Controls.Add(btnAbortItem);
      tpItem.Controls.Add(btnUpdateItem);
      tpItem.Controls.Add(lbType);
      tpItem.Controls.Add(lbItemName);
      tpItem.Controls.Add(edItemType);
      tpItem.Controls.Add(edItemName);
      tpItem.Location = new Point(4, 24);
      tpItem.Margin = new Padding(3, 2, 3, 2);
      tpItem.Name = "tpItem";
      tpItem.Padding = new Padding(3, 2, 3, 2);
      tpItem.Size = new Size(577, 507);
      tpItem.TabIndex = 1;
      tpItem.Text = "Details";
      tpItem.UseVisualStyleBackColor = true;
      // 
      // lbRelationId
      // 
      lbRelationId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      lbRelationId.BackColor = SystemColors.GradientActiveCaption;
      lbRelationId.BorderStyle = BorderStyle.None;
      lbRelationId.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
      lbRelationId.Location = new Point(2, 2);
      lbRelationId.Name = "lbRelationId";
      lbRelationId.ReadOnly = true;
      lbRelationId.Size = new Size(571, 22);
      lbRelationId.TabIndex = 49;
      // 
      // btnAttemptTodo
      // 
      btnAttemptTodo.Location = new Point(225, 35);
      btnAttemptTodo.Name = "btnAttemptTodo";
      btnAttemptTodo.Size = new Size(101, 21);
      btnAttemptTodo.TabIndex = 48;
      btnAttemptTodo.Text = "Attempt Todo";
      btnAttemptTodo.UseVisualStyleBackColor = true;
      btnAttemptTodo.Click += btnAttemptTodo_Click;
      // 
      // btnWriteFile
      // 
      btnWriteFile.Anchor = AnchorStyles.Top;
      btnWriteFile.Location = new Point(330, 35);
      btnWriteFile.Margin = new Padding(3, 2, 3, 2);
      btnWriteFile.Name = "btnWriteFile";
      btnWriteFile.Size = new Size(92, 21);
      btnWriteFile.TabIndex = 47;
      btnWriteFile.Text = "Write updated";
      btnWriteFile.UseVisualStyleBackColor = true;
      btnWriteFile.Click += btnWriteFile_Click;
      // 
      // btnGenerateDesc
      // 
      btnGenerateDesc.Anchor = AnchorStyles.Top;
      btnGenerateDesc.Location = new Point(428, 35);
      btnGenerateDesc.Margin = new Padding(3, 2, 3, 2);
      btnGenerateDesc.Name = "btnGenerateDesc";
      btnGenerateDesc.Size = new Size(92, 21);
      btnGenerateDesc.TabIndex = 46;
      btnGenerateDesc.Text = "Generate Desc";
      btnGenerateDesc.UseVisualStyleBackColor = true;
      btnGenerateDesc.Click += btnGenerateDesc_Click;
      // 
      // tabControl2
      // 
      tabControl2.Controls.Add(tpItemDesc);
      tabControl2.Controls.Add(tpData);
      tabControl2.Controls.Add(tpHtml);
      tabControl2.Dock = DockStyle.Bottom;
      tabControl2.Location = new Point(3, 269);
      tabControl2.Margin = new Padding(3, 2, 3, 2);
      tabControl2.Name = "tabControl2";
      tabControl2.SelectedIndex = 0;
      tabControl2.Size = new Size(571, 236);
      tabControl2.TabIndex = 45;
      // 
      // tpItemDesc
      // 
      tpItemDesc.Controls.Add(edItemDesc);
      tpItemDesc.Location = new Point(4, 24);
      tpItemDesc.Margin = new Padding(3, 2, 3, 2);
      tpItemDesc.Name = "tpItemDesc";
      tpItemDesc.Padding = new Padding(3, 2, 3, 2);
      tpItemDesc.Size = new Size(563, 208);
      tpItemDesc.TabIndex = 0;
      tpItemDesc.Text = "Description";
      tpItemDesc.UseVisualStyleBackColor = true;
      // 
      // edItemDesc
      // 
      edItemDesc.AutoCompleteBracketsList = new char[]
  {
    '(',
    ')',
    '{',
    '}',
    '[',
    ']',
    '"',
    '"',
    '\'',
    '\''
  };
      edItemDesc.AutoIndentCharsPatterns = "^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;=]+);\r\n^\\s*(case|default)\\s*[^:]*(?<range>:)\\s*(?<range>[^;]+);";
      edItemDesc.AutoScrollMinSize = new Size(274, 14);
      edItemDesc.BackBrush = null;
      edItemDesc.CharHeight = 14;
      edItemDesc.CharWidth = 8;
      edItemDesc.ContextMenuStrip = cmsEditor;
      edItemDesc.DefaultMarkerSize = 8;
      edItemDesc.DisabledColor = Color.FromArgb(100, 180, 180, 180);
      edItemDesc.Dock = DockStyle.Fill;
      edItemDesc.FindForm = null;
      edItemDesc.Font = new Font("Courier New", 9.75F);
      edItemDesc.GoToForm = null;
      edItemDesc.Hotkeys = resources.GetString("edItemDesc.Hotkeys");
      edItemDesc.IsReplaceMode = false;
      edItemDesc.Location = new Point(3, 2);
      edItemDesc.Name = "edItemDesc";
      edItemDesc.Paddings = new Padding(0);
      edItemDesc.ReplaceForm = null;
      edItemDesc.SelectionColor = Color.FromArgb(60, 0, 0, 255);
      edItemDesc.ServiceColors = (FastColoredTextBoxNS.ServiceColors)resources.GetObject("edItemDesc.ServiceColors");
      edItemDesc.Size = new Size(557, 204);
      edItemDesc.TabIndex = 0;
      edItemDesc.Text = "Select item in tree to get started";
      edItemDesc.WordWrapAutoIndent = false;
      edItemDesc.WordWrapMode = FastColoredTextBoxNS.WordWrapMode.CharWrapPreferredWidth;
      edItemDesc.Zoom = 100;
      edItemDesc.TextChanged += edItemDesc2_TextChanged;
      // 
      // cmsEditor
      // 
      cmsEditor.Items.AddRange(new ToolStripItem[] { miDescSelectAll, miDescCopy, miDescPaste });
      cmsEditor.Name = "cmsEditor";
      cmsEditor.Size = new Size(123, 70);
      // 
      // miDescSelectAll
      // 
      miDescSelectAll.Name = "miDescSelectAll";
      miDescSelectAll.Size = new Size(122, 22);
      miDescSelectAll.Text = "Select All";
      miDescSelectAll.Click += miDescSelectAll_Click;
      // 
      // miDescCopy
      // 
      miDescCopy.Name = "miDescCopy";
      miDescCopy.Size = new Size(122, 22);
      miDescCopy.Text = "Copy";
      miDescCopy.Click += miDescCopy_Click;
      // 
      // miDescPaste
      // 
      miDescPaste.Name = "miDescPaste";
      miDescPaste.Size = new Size(122, 22);
      miDescPaste.Text = "Paste";
      miDescPaste.TextAlign = ContentAlignment.TopLeft;
      miDescPaste.Click += miDescPaste_Click;
      // 
      // tpData
      // 
      tpData.Controls.Add(edItemData);
      tpData.Location = new Point(4, 24);
      tpData.Margin = new Padding(3, 2, 3, 2);
      tpData.Name = "tpData";
      tpData.Padding = new Padding(3, 2, 3, 2);
      tpData.Size = new Size(563, 208);
      tpData.TabIndex = 1;
      tpData.Text = "Json Data";
      tpData.UseVisualStyleBackColor = true;
      // 
      // edItemData
      // 
      edItemData.AcceptsReturn = true;
      edItemData.AcceptsTab = true;
      edItemData.Dock = DockStyle.Fill;
      edItemData.Location = new Point(3, 2);
      edItemData.Margin = new Padding(3, 2, 3, 2);
      edItemData.MaxLength = 0;
      edItemData.Multiline = true;
      edItemData.Name = "edItemData";
      edItemData.ScrollBars = ScrollBars.Both;
      edItemData.Size = new Size(557, 204);
      edItemData.TabIndex = 27;
      edItemData.TextChanged += edItemName_TextChanged;
      // 
      // tpHtml
      // 
      tpHtml.Controls.Add(wvDescription);
      tpHtml.Location = new Point(4, 24);
      tpHtml.Name = "tpHtml";
      tpHtml.Padding = new Padding(3);
      tpHtml.Size = new Size(563, 208);
      tpHtml.TabIndex = 2;
      tpHtml.Text = "Html";
      tpHtml.UseVisualStyleBackColor = true;
      // 
      // wvDescription
      // 
      wvDescription.AllowExternalDrop = true;
      wvDescription.CreationProperties = null;
      wvDescription.DefaultBackgroundColor = Color.White;
      wvDescription.Dock = DockStyle.Fill;
      wvDescription.Location = new Point(3, 3);
      wvDescription.Name = "wvDescription";
      wvDescription.Size = new Size(557, 202);
      wvDescription.TabIndex = 0;
      wvDescription.ZoomFactor = 1D;
      // 
      // btnArchive
      // 
      btnArchive.Anchor = AnchorStyles.Top;
      btnArchive.Location = new Point(521, 35);
      btnArchive.Margin = new Padding(3, 2, 3, 2);
      btnArchive.Name = "btnArchive";
      btnArchive.Size = new Size(66, 21);
      btnArchive.TabIndex = 44;
      btnArchive.Text = "Archive";
      btnArchive.UseVisualStyleBackColor = true;
      btnArchive.Click += btnArchive_Click;
      // 
      // lbItemId
      // 
      lbItemId.AutoSize = true;
      lbItemId.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
      lbItemId.Location = new Point(6, 35);
      lbItemId.Name = "lbItemId";
      lbItemId.Size = new Size(68, 21);
      lbItemId.TabIndex = 34;
      lbItemId.Text = "ItemId: x";
      // 
      // btnAbortItem
      // 
      btnAbortItem.Anchor = AnchorStyles.Top;
      btnAbortItem.Location = new Point(486, 93);
      btnAbortItem.Margin = new Padding(3, 2, 3, 2);
      btnAbortItem.Name = "btnAbortItem";
      btnAbortItem.Size = new Size(66, 21);
      btnAbortItem.TabIndex = 33;
      btnAbortItem.Text = "Abort";
      btnAbortItem.UseVisualStyleBackColor = true;
      btnAbortItem.Click += btnAbortItem_Click;
      // 
      // btnUpdateItem
      // 
      btnUpdateItem.Anchor = AnchorStyles.Top;
      btnUpdateItem.Location = new Point(416, 93);
      btnUpdateItem.Margin = new Padding(3, 2, 3, 2);
      btnUpdateItem.Name = "btnUpdateItem";
      btnUpdateItem.Size = new Size(66, 21);
      btnUpdateItem.TabIndex = 32;
      btnUpdateItem.Text = "Update";
      btnUpdateItem.UseVisualStyleBackColor = true;
      btnUpdateItem.Click += btnUpdateItem_Click;
      // 
      // lbType
      // 
      lbType.AutoSize = true;
      lbType.Location = new Point(22, 94);
      lbType.Name = "lbType";
      lbType.Size = new Size(32, 15);
      lbType.TabIndex = 29;
      lbType.Text = "Type";
      // 
      // lbItemName
      // 
      lbItemName.AutoSize = true;
      lbItemName.Location = new Point(15, 69);
      lbItemName.Name = "lbItemName";
      lbItemName.Size = new Size(39, 15);
      lbItemName.TabIndex = 28;
      lbItemName.Text = "Name";
      // 
      // edItemType
      // 
      edItemType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      edItemType.DisplayMember = "Name";
      edItemType.FormattingEnabled = true;
      edItemType.Location = new Point(65, 92);
      edItemType.Margin = new Padding(3, 2, 3, 2);
      edItemType.MinimumSize = new Size(176, 0);
      edItemType.Name = "edItemType";
      edItemType.Size = new Size(328, 23);
      edItemType.TabIndex = 25;
      edItemType.ValueMember = "Id";
      edItemType.SelectedValueChanged += edItemName_TextChanged;
      // 
      // edItemName
      // 
      edItemName.Location = new Point(65, 66);
      edItemName.Margin = new Padding(3, 2, 3, 2);
      edItemName.Name = "edItemName";
      edItemName.Size = new Size(490, 23);
      edItemName.TabIndex = 24;
      edItemName.TextChanged += edItemName_TextChanged;
      // 
      // tpSearch
      // 
      tpSearch.Controls.Add(label4);
      tpSearch.Controls.Add(label3);
      tpSearch.Controls.Add(edSearchMaxResults);
      tpSearch.Controls.Add(cbSearchTypeFilter);
      tpSearch.Controls.Add(tbSearchResults);
      tpSearch.Controls.Add(btnSearchText);
      tpSearch.Controls.Add(lbSearchText);
      tpSearch.Controls.Add(tbSearchText);
      tpSearch.Location = new Point(4, 24);
      tpSearch.Name = "tpSearch";
      tpSearch.Padding = new Padding(3);
      tpSearch.Size = new Size(577, 507);
      tpSearch.TabIndex = 5;
      tpSearch.Text = "Search";
      tpSearch.UseVisualStyleBackColor = true;
      // 
      // label4
      // 
      label4.AutoSize = true;
      label4.Location = new Point(55, 70);
      label4.Name = "label4";
      label4.Size = new Size(99, 15);
      label4.TabIndex = 25;
      label4.Text = "Return Max items";
      // 
      // label3
      // 
      label3.AutoSize = true;
      label3.Location = new Point(73, 42);
      label3.Name = "label3";
      label3.Size = new Size(81, 15);
      label3.TabIndex = 24;
      label3.Text = "Filter on Type:";
      // 
      // edSearchMaxResults
      // 
      edSearchMaxResults.Location = new Point(169, 68);
      edSearchMaxResults.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
      edSearchMaxResults.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
      edSearchMaxResults.Name = "edSearchMaxResults";
      edSearchMaxResults.Size = new Size(96, 23);
      edSearchMaxResults.TabIndex = 23;
      edSearchMaxResults.Value = new decimal(new int[] { 10, 0, 0, 0 });
      // 
      // cbSearchTypeFilter
      // 
      cbSearchTypeFilter.FormattingEnabled = true;
      cbSearchTypeFilter.Location = new Point(169, 39);
      cbSearchTypeFilter.Name = "cbSearchTypeFilter";
      cbSearchTypeFilter.Size = new Size(121, 23);
      cbSearchTypeFilter.TabIndex = 22;
      // 
      // tbSearchResults
      // 
      tbSearchResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      tbSearchResults.Location = new Point(16, 113);
      tbSearchResults.Multiline = true;
      tbSearchResults.Name = "tbSearchResults";
      tbSearchResults.ScrollBars = ScrollBars.Vertical;
      tbSearchResults.Size = new Size(538, 377);
      tbSearchResults.TabIndex = 21;
      // 
      // btnSearchText
      // 
      btnSearchText.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      btnSearchText.Location = new Point(479, 62);
      btnSearchText.Name = "btnSearchText";
      btnSearchText.Size = new Size(75, 23);
      btnSearchText.TabIndex = 4;
      btnSearchText.Text = "Search";
      btnSearchText.UseVisualStyleBackColor = true;
      btnSearchText.Click += btnSearchText_Click;
      // 
      // lbSearchText
      // 
      lbSearchText.AutoSize = true;
      lbSearchText.Location = new Point(7, 9);
      lbSearchText.Name = "lbSearchText";
      lbSearchText.Size = new Size(147, 15);
      lbSearchText.TabIndex = 2;
      lbSearchText.Text = "Search Item Name by Text:";
      // 
      // tbSearchText
      // 
      tbSearchText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      tbSearchText.Location = new Point(169, 6);
      tbSearchText.Name = "tbSearchText";
      tbSearchText.Size = new Size(385, 23);
      tbSearchText.TabIndex = 0;
      // 
      // tpMain
      // 
      tpMain.Controls.Add(tcMainSchedule);
      tpMain.Location = new Point(4, 24);
      tpMain.Name = "tpMain";
      tpMain.Size = new Size(577, 507);
      tpMain.TabIndex = 7;
      tpMain.Text = "Main Schedule";
      tpMain.UseVisualStyleBackColor = true;
      // 
      // tcMainSchedule
      // 
      tcMainSchedule.Controls.Add(tpReview);
      tcMainSchedule.Controls.Add(tpSchedule);
      tcMainSchedule.Controls.Add(tpResults);
      tcMainSchedule.Dock = DockStyle.Fill;
      tcMainSchedule.Location = new Point(0, 0);
      tcMainSchedule.Name = "tcMainSchedule";
      tcMainSchedule.SelectedIndex = 0;
      tcMainSchedule.Size = new Size(577, 507);
      tcMainSchedule.TabIndex = 0;
      tcMainSchedule.SelectedIndexChanged += tcMainSchedule_SelectedIndexChanged;
      // 
      // tpReview
      // 
      tpReview.Controls.Add(cbDeleteNotReady);
      tpReview.Controls.Add(btnAbortReadUpdate);
      tpReview.Controls.Add(btnUpdateReady);
      tpReview.Controls.Add(cbSetReadyfromReview);
      tpReview.Controls.Add(edReadyRefItem);
      tpReview.Controls.Add(edReadyPrompt);
      tpReview.Controls.Add(edReadyTodoName);
      tpReview.Controls.Add(labelNotReady);
      tpReview.Controls.Add(lbNotReady);
      tpReview.Location = new Point(4, 24);
      tpReview.Name = "tpReview";
      tpReview.Size = new Size(569, 479);
      tpReview.TabIndex = 3;
      tpReview.Text = "Todo Ready Review";
      tpReview.UseVisualStyleBackColor = true;
      // 
      // cbDeleteNotReady
      // 
      cbDeleteNotReady.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbDeleteNotReady.AutoSize = true;
      cbDeleteNotReady.Location = new Point(104, 451);
      cbDeleteNotReady.Name = "cbDeleteNotReady";
      cbDeleteNotReady.Size = new Size(59, 19);
      cbDeleteNotReady.TabIndex = 43;
      cbDeleteNotReady.Text = "Delete";
      cbDeleteNotReady.UseVisualStyleBackColor = true;
      cbDeleteNotReady.CheckedChanged += cbSetReadyfromReview_CheckedChanged;
      // 
      // btnAbortReadUpdate
      // 
      btnAbortReadUpdate.Anchor = AnchorStyles.Bottom;
      btnAbortReadUpdate.Location = new Point(242, 449);
      btnAbortReadUpdate.Margin = new Padding(3, 2, 3, 2);
      btnAbortReadUpdate.Name = "btnAbortReadUpdate";
      btnAbortReadUpdate.Size = new Size(66, 21);
      btnAbortReadUpdate.TabIndex = 35;
      btnAbortReadUpdate.Text = "Abort";
      btnAbortReadUpdate.UseVisualStyleBackColor = true;
      btnAbortReadUpdate.Click += btnAbortReadUpdate_Click;
      // 
      // btnUpdateReady
      // 
      btnUpdateReady.Anchor = AnchorStyles.Bottom;
      btnUpdateReady.Location = new Point(172, 449);
      btnUpdateReady.Margin = new Padding(3, 2, 3, 2);
      btnUpdateReady.Name = "btnUpdateReady";
      btnUpdateReady.Size = new Size(66, 21);
      btnUpdateReady.TabIndex = 34;
      btnUpdateReady.Text = "Update";
      btnUpdateReady.UseVisualStyleBackColor = true;
      btnUpdateReady.Click += btnUpdateReady_Click;
      // 
      // cbSetReadyfromReview
      // 
      cbSetReadyfromReview.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbSetReadyfromReview.AutoSize = true;
      cbSetReadyfromReview.Location = new Point(21, 451);
      cbSetReadyfromReview.Name = "cbSetReadyfromReview";
      cbSetReadyfromReview.Size = new Size(77, 19);
      cbSetReadyfromReview.TabIndex = 7;
      cbSetReadyfromReview.Text = "Set Ready";
      cbSetReadyfromReview.UseVisualStyleBackColor = true;
      cbSetReadyfromReview.CheckedChanged += cbSetReadyfromReview_CheckedChanged;
      // 
      // edReadyRefItem
      // 
      edReadyRefItem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      edReadyRefItem.Location = new Point(21, 229);
      edReadyRefItem.Name = "edReadyRefItem";
      edReadyRefItem.Size = new Size(525, 23);
      edReadyRefItem.TabIndex = 6;
      // 
      // edReadyPrompt
      // 
      edReadyPrompt.AcceptsReturn = true;
      edReadyPrompt.AcceptsTab = true;
      edReadyPrompt.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      edReadyPrompt.Location = new Point(21, 261);
      edReadyPrompt.Multiline = true;
      edReadyPrompt.Name = "edReadyPrompt";
      edReadyPrompt.ScrollBars = ScrollBars.Vertical;
      edReadyPrompt.Size = new Size(525, 184);
      edReadyPrompt.TabIndex = 5;
      // 
      // edReadyTodoName
      // 
      edReadyTodoName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      edReadyTodoName.Location = new Point(21, 200);
      edReadyTodoName.Name = "edReadyTodoName";
      edReadyTodoName.Size = new Size(525, 23);
      edReadyTodoName.TabIndex = 4;
      // 
      // labelNotReady
      // 
      labelNotReady.AutoSize = true;
      labelNotReady.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
      labelNotReady.Location = new Point(9, 8);
      labelNotReady.Name = "labelNotReady";
      labelNotReady.Size = new Size(127, 21);
      labelNotReady.TabIndex = 3;
      labelNotReady.Text = "Not Ready Todos";
      // 
      // lbNotReady
      // 
      lbNotReady.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      lbNotReady.FormattingEnabled = true;
      lbNotReady.Location = new Point(21, 39);
      lbNotReady.Name = "lbNotReady";
      lbNotReady.Size = new Size(525, 139);
      lbNotReady.TabIndex = 1;
      lbNotReady.SelectedIndexChanged += lbNotReady_SelectedIndexChanged;
      // 
      // tpSchedule
      // 
      tpSchedule.Controls.Add(cbHarness);
      tpSchedule.Controls.Add(btnAbortWorking);
      tpSchedule.Controls.Add(btnUpdateWorking);
      tpSchedule.Controls.Add(cbReadyWorking);
      tpSchedule.Controls.Add(edWorkingRefItem);
      tpSchedule.Controls.Add(edWorkingPrompt);
      tpSchedule.Controls.Add(edWorkingName);
      tpSchedule.Controls.Add(lbWorkingStatus);
      tpSchedule.Controls.Add(btnStartStop);
      tpSchedule.Controls.Add(lbReady);
      tpSchedule.Location = new Point(4, 24);
      tpSchedule.Name = "tpSchedule";
      tpSchedule.Padding = new Padding(3);
      tpSchedule.Size = new Size(569, 479);
      tpSchedule.TabIndex = 2;
      tpSchedule.Text = "Main Line Schedule";
      tpSchedule.UseVisualStyleBackColor = true;
      // 
      // cbHarness
      // 
      cbHarness.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      cbHarness.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
      cbHarness.FormattingEnabled = true;
      cbHarness.Location = new Point(354, 7);
      cbHarness.Name = "cbHarness";
      cbHarness.Size = new Size(190, 27);
      cbHarness.TabIndex = 39;
      cbHarness.SelectedIndexChanged += cbHarness_SelectedIndexChanged;
      // 
      // btnAbortWorking
      // 
      btnAbortWorking.Anchor = AnchorStyles.Bottom;
      btnAbortWorking.Location = new Point(190, 447);
      btnAbortWorking.Margin = new Padding(3, 2, 3, 2);
      btnAbortWorking.Name = "btnAbortWorking";
      btnAbortWorking.Size = new Size(66, 21);
      btnAbortWorking.TabIndex = 38;
      btnAbortWorking.Text = "Abort";
      btnAbortWorking.UseVisualStyleBackColor = true;
      btnAbortWorking.Click += btnAbortWorking_Click;
      // 
      // btnUpdateWorking
      // 
      btnUpdateWorking.Anchor = AnchorStyles.Bottom;
      btnUpdateWorking.Location = new Point(120, 447);
      btnUpdateWorking.Margin = new Padding(3, 2, 3, 2);
      btnUpdateWorking.Name = "btnUpdateWorking";
      btnUpdateWorking.Size = new Size(66, 21);
      btnUpdateWorking.TabIndex = 37;
      btnUpdateWorking.Text = "Update";
      btnUpdateWorking.UseVisualStyleBackColor = true;
      btnUpdateWorking.Click += btnUpdateWorking_Click;
      // 
      // cbReadyWorking
      // 
      cbReadyWorking.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbReadyWorking.AutoSize = true;
      cbReadyWorking.Location = new Point(27, 449);
      cbReadyWorking.Name = "cbReadyWorking";
      cbReadyWorking.Size = new Size(77, 19);
      cbReadyWorking.TabIndex = 36;
      cbReadyWorking.Text = "Set Ready";
      cbReadyWorking.UseVisualStyleBackColor = true;
      cbReadyWorking.CheckedChanged += cbReadyWorking_CheckedChanged;
      // 
      // edWorkingRefItem
      // 
      edWorkingRefItem.Location = new Point(21, 229);
      edWorkingRefItem.Name = "edWorkingRefItem";
      edWorkingRefItem.Size = new Size(534, 23);
      edWorkingRefItem.TabIndex = 21;
      // 
      // edWorkingPrompt
      // 
      edWorkingPrompt.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      edWorkingPrompt.Location = new Point(21, 258);
      edWorkingPrompt.Multiline = true;
      edWorkingPrompt.Name = "edWorkingPrompt";
      edWorkingPrompt.ScrollBars = ScrollBars.Vertical;
      edWorkingPrompt.Size = new Size(523, 184);
      edWorkingPrompt.TabIndex = 20;
      // 
      // edWorkingName
      // 
      edWorkingName.Location = new Point(21, 200);
      edWorkingName.Name = "edWorkingName";
      edWorkingName.Size = new Size(534, 23);
      edWorkingName.TabIndex = 19;
      // 
      // lbWorkingStatus
      // 
      lbWorkingStatus.AutoSize = true;
      lbWorkingStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
      lbWorkingStatus.Location = new Point(75, 8);
      lbWorkingStatus.Name = "lbWorkingStatus";
      lbWorkingStatus.Size = new Size(182, 21);
      lbWorkingStatus.TabIndex = 18;
      lbWorkingStatus.Text = "Loom Operational Status";
      // 
      // btnStartStop
      // 
      btnStartStop.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
      btnStartStop.Location = new Point(5, 3);
      btnStartStop.Name = "btnStartStop";
      btnStartStop.Size = new Size(63, 31);
      btnStartStop.TabIndex = 15;
      btnStartStop.Text = "Start";
      btnStartStop.UseVisualStyleBackColor = true;
      btnStartStop.Click += btnStartStop_Click;
      // 
      // lbReady
      // 
      lbReady.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      lbReady.FormattingEnabled = true;
      lbReady.Location = new Point(21, 39);
      lbReady.Name = "lbReady";
      lbReady.Size = new Size(525, 139);
      lbReady.TabIndex = 13;
      lbReady.SelectedIndexChanged += lbReady_SelectedIndexChanged;
      // 
      // tpResults
      // 
      tpResults.Controls.Add(cbDeleteResult);
      tpResults.Controls.Add(btnCancelUpdateResultStatus);
      tpResults.Controls.Add(btnUpdateResultStatus);
      tpResults.Controls.Add(cbArchiveResult);
      tpResults.Controls.Add(edResultTodoDetails);
      tpResults.Controls.Add(cbTodoResultType);
      tpResults.Controls.Add(label1);
      tpResults.Controls.Add(lbTodoResults);
      tpResults.Location = new Point(4, 24);
      tpResults.Name = "tpResults";
      tpResults.Size = new Size(569, 479);
      tpResults.TabIndex = 4;
      tpResults.Text = "Operation Results";
      tpResults.UseVisualStyleBackColor = true;
      // 
      // cbDeleteResult
      // 
      cbDeleteResult.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbDeleteResult.AutoSize = true;
      cbDeleteResult.Location = new Point(99, 445);
      cbDeleteResult.Name = "cbDeleteResult";
      cbDeleteResult.Size = new Size(59, 19);
      cbDeleteResult.TabIndex = 42;
      cbDeleteResult.Text = "Delete";
      cbDeleteResult.UseVisualStyleBackColor = true;
      cbDeleteResult.CheckedChanged += cbDeleteResult_CheckedChanged;
      // 
      // btnCancelUpdateResultStatus
      // 
      btnCancelUpdateResultStatus.Anchor = AnchorStyles.Bottom;
      btnCancelUpdateResultStatus.Location = new Point(253, 443);
      btnCancelUpdateResultStatus.Margin = new Padding(3, 2, 3, 2);
      btnCancelUpdateResultStatus.Name = "btnCancelUpdateResultStatus";
      btnCancelUpdateResultStatus.Size = new Size(66, 21);
      btnCancelUpdateResultStatus.TabIndex = 41;
      btnCancelUpdateResultStatus.Text = "Abort";
      btnCancelUpdateResultStatus.UseVisualStyleBackColor = true;
      btnCancelUpdateResultStatus.Click += btnCancelUpdateResultStatus_Click;
      // 
      // btnUpdateResultStatus
      // 
      btnUpdateResultStatus.Anchor = AnchorStyles.Bottom;
      btnUpdateResultStatus.Location = new Point(183, 443);
      btnUpdateResultStatus.Margin = new Padding(3, 2, 3, 2);
      btnUpdateResultStatus.Name = "btnUpdateResultStatus";
      btnUpdateResultStatus.Size = new Size(66, 21);
      btnUpdateResultStatus.TabIndex = 40;
      btnUpdateResultStatus.Text = "Update";
      btnUpdateResultStatus.UseVisualStyleBackColor = true;
      btnUpdateResultStatus.Click += btnUpdateResultStatus_Click;
      // 
      // cbArchiveResult
      // 
      cbArchiveResult.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbArchiveResult.AutoSize = true;
      cbArchiveResult.Location = new Point(27, 445);
      cbArchiveResult.Name = "cbArchiveResult";
      cbArchiveResult.Size = new Size(66, 19);
      cbArchiveResult.TabIndex = 39;
      cbArchiveResult.Text = "Archive";
      cbArchiveResult.UseVisualStyleBackColor = true;
      cbArchiveResult.CheckedChanged += cbArchiveResult_CheckedChanged;
      // 
      // edResultTodoDetails
      // 
      edResultTodoDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      edResultTodoDetails.Location = new Point(23, 222);
      edResultTodoDetails.Multiline = true;
      edResultTodoDetails.Name = "edResultTodoDetails";
      edResultTodoDetails.ScrollBars = ScrollBars.Vertical;
      edResultTodoDetails.Size = new Size(523, 216);
      edResultTodoDetails.TabIndex = 21;
      // 
      // cbTodoResultType
      // 
      cbTodoResultType.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
      cbTodoResultType.FormattingEnabled = true;
      cbTodoResultType.Items.AddRange(new object[] { "Completed", "Aborted", "Failed" });
      cbTodoResultType.Location = new Point(141, 6);
      cbTodoResultType.Name = "cbTodoResultType";
      cbTodoResultType.Size = new Size(121, 27);
      cbTodoResultType.TabIndex = 6;
      cbTodoResultType.SelectedIndexChanged += cbTodoResultType_SelectedIndexChanged;
      // 
      // label1
      // 
      label1.AutoSize = true;
      label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
      label1.Location = new Point(9, 8);
      label1.Name = "label1";
      label1.Size = new Size(117, 21);
      label1.TabIndex = 5;
      label1.Text = "Results by Type";
      // 
      // lbTodoResults
      // 
      lbTodoResults.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      lbTodoResults.FormattingEnabled = true;
      lbTodoResults.Location = new Point(21, 39);
      lbTodoResults.Name = "lbTodoResults";
      lbTodoResults.Size = new Size(525, 139);
      lbTodoResults.TabIndex = 4;
      lbTodoResults.SelectedIndexChanged += lbTodoResults_SelectedIndexChanged;
      // 
      // tpComfy
      // 
      tpComfy.Controls.Add(tcComfyScheduleSwitch);
      tpComfy.Location = new Point(4, 24);
      tpComfy.Name = "tpComfy";
      tpComfy.Padding = new Padding(3);
      tpComfy.Size = new Size(577, 507);
      tpComfy.TabIndex = 6;
      tpComfy.Text = "Comfy Schedule";
      tpComfy.UseVisualStyleBackColor = true;
      // 
      // tcComfyScheduleSwitch
      // 
      tcComfyScheduleSwitch.Controls.Add(tpComfyReadyReview);
      tcComfyScheduleSwitch.Controls.Add(tpComfySchedule);
      tcComfyScheduleSwitch.Controls.Add(tpComfyResultReview);
      tcComfyScheduleSwitch.Dock = DockStyle.Fill;
      tcComfyScheduleSwitch.Location = new Point(3, 3);
      tcComfyScheduleSwitch.Name = "tcComfyScheduleSwitch";
      tcComfyScheduleSwitch.SelectedIndex = 0;
      tcComfyScheduleSwitch.Size = new Size(571, 501);
      tcComfyScheduleSwitch.TabIndex = 0;
      tcComfyScheduleSwitch.SelectedIndexChanged += tcComfyScheduleSwitch_SelectedIndexChanged;
      // 
      // tpComfyReadyReview
      // 
      tpComfyReadyReview.Controls.Add(cbComfyReadyDoDelete);
      tpComfyReadyReview.Controls.Add(btnAbortComfyReadyTodoUpdate);
      tpComfyReadyReview.Controls.Add(btnUpdateComfyReadyTodo);
      tpComfyReadyReview.Controls.Add(cbComfyReadySetReady);
      tpComfyReadyReview.Controls.Add(edComfyReadyPreview);
      tpComfyReadyReview.Controls.Add(lbComfyNotReady);
      tpComfyReadyReview.Location = new Point(4, 24);
      tpComfyReadyReview.Name = "tpComfyReadyReview";
      tpComfyReadyReview.Padding = new Padding(3);
      tpComfyReadyReview.Size = new Size(563, 473);
      tpComfyReadyReview.TabIndex = 0;
      tpComfyReadyReview.Text = "Comfy Todo Ready Review";
      tpComfyReadyReview.UseVisualStyleBackColor = true;
      // 
      // cbComfyReadyDoDelete
      // 
      cbComfyReadyDoDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbComfyReadyDoDelete.AutoSize = true;
      cbComfyReadyDoDelete.Location = new Point(97, 439);
      cbComfyReadyDoDelete.Name = "cbComfyReadyDoDelete";
      cbComfyReadyDoDelete.Size = new Size(59, 19);
      cbComfyReadyDoDelete.TabIndex = 47;
      cbComfyReadyDoDelete.Text = "Delete";
      cbComfyReadyDoDelete.UseVisualStyleBackColor = true;
      cbComfyReadyDoDelete.CheckedChanged += cbComfyReadySetReady_CheckedChanged;
      // 
      // btnAbortComfyReadyTodoUpdate
      // 
      btnAbortComfyReadyTodoUpdate.Anchor = AnchorStyles.Bottom;
      btnAbortComfyReadyTodoUpdate.Location = new Point(239, 437);
      btnAbortComfyReadyTodoUpdate.Margin = new Padding(3, 2, 3, 2);
      btnAbortComfyReadyTodoUpdate.Name = "btnAbortComfyReadyTodoUpdate";
      btnAbortComfyReadyTodoUpdate.Size = new Size(66, 21);
      btnAbortComfyReadyTodoUpdate.TabIndex = 46;
      btnAbortComfyReadyTodoUpdate.Text = "Abort";
      btnAbortComfyReadyTodoUpdate.UseVisualStyleBackColor = true;
      btnAbortComfyReadyTodoUpdate.Click += btnAbortComfyReadyTodoUpdate_Click;
      // 
      // btnUpdateComfyReadyTodo
      // 
      btnUpdateComfyReadyTodo.Anchor = AnchorStyles.Bottom;
      btnUpdateComfyReadyTodo.Location = new Point(169, 437);
      btnUpdateComfyReadyTodo.Margin = new Padding(3, 2, 3, 2);
      btnUpdateComfyReadyTodo.Name = "btnUpdateComfyReadyTodo";
      btnUpdateComfyReadyTodo.Size = new Size(66, 21);
      btnUpdateComfyReadyTodo.TabIndex = 45;
      btnUpdateComfyReadyTodo.Text = "Update";
      btnUpdateComfyReadyTodo.UseVisualStyleBackColor = true;
      btnUpdateComfyReadyTodo.Click += btnUpdateComfyReadyTodo_Click;
      // 
      // cbComfyReadySetReady
      // 
      cbComfyReadySetReady.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbComfyReadySetReady.AutoSize = true;
      cbComfyReadySetReady.Location = new Point(14, 439);
      cbComfyReadySetReady.Name = "cbComfyReadySetReady";
      cbComfyReadySetReady.Size = new Size(77, 19);
      cbComfyReadySetReady.TabIndex = 44;
      cbComfyReadySetReady.Text = "Set Ready";
      cbComfyReadySetReady.UseVisualStyleBackColor = true;
      cbComfyReadySetReady.CheckedChanged += cbComfyReadySetReady_CheckedChanged;
      // 
      // edComfyReadyPreview
      // 
      edComfyReadyPreview.AcceptsReturn = true;
      edComfyReadyPreview.AcceptsTab = true;
      edComfyReadyPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      edComfyReadyPreview.Location = new Point(10, 187);
      edComfyReadyPreview.Multiline = true;
      edComfyReadyPreview.Name = "edComfyReadyPreview";
      edComfyReadyPreview.ScrollBars = ScrollBars.Vertical;
      edComfyReadyPreview.Size = new Size(533, 245);
      edComfyReadyPreview.TabIndex = 6;
      // 
      // lbComfyNotReady
      // 
      lbComfyNotReady.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      lbComfyNotReady.FormattingEnabled = true;
      lbComfyNotReady.Location = new Point(10, 12);
      lbComfyNotReady.Name = "lbComfyNotReady";
      lbComfyNotReady.Size = new Size(541, 139);
      lbComfyNotReady.TabIndex = 2;
      lbComfyNotReady.SelectedIndexChanged += lbComfyNotReady_SelectedIndexChanged;
      // 
      // tpComfySchedule
      // 
      tpComfySchedule.Controls.Add(lbComfyWorkingStatus);
      tpComfySchedule.Controls.Add(btnAbortComfyScheduleTodoUpdate);
      tpComfySchedule.Controls.Add(btnUpdateComfyScheduleTodo);
      tpComfySchedule.Controls.Add(cbComfyScheduleSetReady);
      tpComfySchedule.Controls.Add(edComfySchedulePreview);
      tpComfySchedule.Controls.Add(btnAttemptComfyTodo);
      tpComfySchedule.Controls.Add(lbComfySchedule);
      tpComfySchedule.Location = new Point(4, 24);
      tpComfySchedule.Name = "tpComfySchedule";
      tpComfySchedule.Padding = new Padding(3);
      tpComfySchedule.Size = new Size(563, 473);
      tpComfySchedule.TabIndex = 1;
      tpComfySchedule.Text = "Todo Schedule";
      tpComfySchedule.UseVisualStyleBackColor = true;
      // 
      // lbComfyWorkingStatus
      // 
      lbComfyWorkingStatus.AutoSize = true;
      lbComfyWorkingStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
      lbComfyWorkingStatus.Location = new Point(102, 138);
      lbComfyWorkingStatus.Name = "lbComfyWorkingStatus";
      lbComfyWorkingStatus.Size = new Size(182, 21);
      lbComfyWorkingStatus.TabIndex = 52;
      lbComfyWorkingStatus.Text = "Loom Operational Status";
      // 
      // btnAbortComfyScheduleTodoUpdate
      // 
      btnAbortComfyScheduleTodoUpdate.Anchor = AnchorStyles.Bottom;
      btnAbortComfyScheduleTodoUpdate.Location = new Point(244, 447);
      btnAbortComfyScheduleTodoUpdate.Margin = new Padding(3, 2, 3, 2);
      btnAbortComfyScheduleTodoUpdate.Name = "btnAbortComfyScheduleTodoUpdate";
      btnAbortComfyScheduleTodoUpdate.Size = new Size(66, 21);
      btnAbortComfyScheduleTodoUpdate.TabIndex = 51;
      btnAbortComfyScheduleTodoUpdate.Text = "Abort";
      btnAbortComfyScheduleTodoUpdate.UseVisualStyleBackColor = true;
      btnAbortComfyScheduleTodoUpdate.Click += btnAbortComfyScheduleTodoUpdate_Click;
      // 
      // btnUpdateComfyScheduleTodo
      // 
      btnUpdateComfyScheduleTodo.Anchor = AnchorStyles.Bottom;
      btnUpdateComfyScheduleTodo.Location = new Point(174, 447);
      btnUpdateComfyScheduleTodo.Margin = new Padding(3, 2, 3, 2);
      btnUpdateComfyScheduleTodo.Name = "btnUpdateComfyScheduleTodo";
      btnUpdateComfyScheduleTodo.Size = new Size(66, 21);
      btnUpdateComfyScheduleTodo.TabIndex = 50;
      btnUpdateComfyScheduleTodo.Text = "Update";
      btnUpdateComfyScheduleTodo.UseVisualStyleBackColor = true;
      btnUpdateComfyScheduleTodo.Click += btnUpdateComfyScheduleTodo_Click;
      // 
      // cbComfyScheduleSetReady
      // 
      cbComfyScheduleSetReady.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbComfyScheduleSetReady.AutoSize = true;
      cbComfyScheduleSetReady.Location = new Point(19, 449);
      cbComfyScheduleSetReady.Name = "cbComfyScheduleSetReady";
      cbComfyScheduleSetReady.Size = new Size(77, 19);
      cbComfyScheduleSetReady.TabIndex = 49;
      cbComfyScheduleSetReady.Text = "Set Ready";
      cbComfyScheduleSetReady.UseVisualStyleBackColor = true;
      cbComfyScheduleSetReady.CheckedChanged += cbComfyScheduleSetReady_CheckedChanged;
      // 
      // edComfySchedulePreview
      // 
      edComfySchedulePreview.AcceptsReturn = true;
      edComfySchedulePreview.AcceptsTab = true;
      edComfySchedulePreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      edComfySchedulePreview.Location = new Point(6, 165);
      edComfySchedulePreview.Multiline = true;
      edComfySchedulePreview.Name = "edComfySchedulePreview";
      edComfySchedulePreview.ScrollBars = ScrollBars.Vertical;
      edComfySchedulePreview.Size = new Size(547, 277);
      edComfySchedulePreview.TabIndex = 48;
      // 
      // btnAttemptComfyTodo
      // 
      btnAttemptComfyTodo.Location = new Point(6, 136);
      btnAttemptComfyTodo.Name = "btnAttemptComfyTodo";
      btnAttemptComfyTodo.Size = new Size(90, 23);
      btnAttemptComfyTodo.TabIndex = 4;
      btnAttemptComfyTodo.Text = "Start";
      btnAttemptComfyTodo.UseVisualStyleBackColor = true;
      btnAttemptComfyTodo.Click += btnAttemptComfyTodo_Click;
      // 
      // lbComfySchedule
      // 
      lbComfySchedule.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      lbComfySchedule.FormattingEnabled = true;
      lbComfySchedule.Location = new Point(6, 6);
      lbComfySchedule.Name = "lbComfySchedule";
      lbComfySchedule.Size = new Size(551, 124);
      lbComfySchedule.TabIndex = 3;
      lbComfySchedule.SelectedIndexChanged += lbComfySchedule_SelectedIndexChanged;
      // 
      // tpComfyResultReview
      // 
      tpComfyResultReview.Controls.Add(cbComfyResultDoDelete);
      tpComfyResultReview.Controls.Add(btnAbortComfyResultTodoUpdate);
      tpComfyResultReview.Controls.Add(btnUpdateComfyResultTodo);
      tpComfyResultReview.Controls.Add(cbComfyResultSetReady);
      tpComfyResultReview.Controls.Add(edComfyResultPreview);
      tpComfyResultReview.Controls.Add(lbComfyResult);
      tpComfyResultReview.Location = new Point(4, 24);
      tpComfyResultReview.Name = "tpComfyResultReview";
      tpComfyResultReview.Size = new Size(563, 473);
      tpComfyResultReview.TabIndex = 2;
      tpComfyResultReview.Text = "Operation Results";
      tpComfyResultReview.UseVisualStyleBackColor = true;
      // 
      // cbComfyResultDoDelete
      // 
      cbComfyResultDoDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbComfyResultDoDelete.AutoSize = true;
      cbComfyResultDoDelete.Location = new Point(100, 449);
      cbComfyResultDoDelete.Name = "cbComfyResultDoDelete";
      cbComfyResultDoDelete.Size = new Size(59, 19);
      cbComfyResultDoDelete.TabIndex = 52;
      cbComfyResultDoDelete.Text = "Delete";
      cbComfyResultDoDelete.UseVisualStyleBackColor = true;
      cbComfyResultDoDelete.CheckedChanged += cbComfyResultSetReady_CheckedChanged;
      // 
      // btnAbortComfyResultTodoUpdate
      // 
      btnAbortComfyResultTodoUpdate.Anchor = AnchorStyles.Bottom;
      btnAbortComfyResultTodoUpdate.Location = new Point(242, 447);
      btnAbortComfyResultTodoUpdate.Margin = new Padding(3, 2, 3, 2);
      btnAbortComfyResultTodoUpdate.Name = "btnAbortComfyResultTodoUpdate";
      btnAbortComfyResultTodoUpdate.Size = new Size(66, 21);
      btnAbortComfyResultTodoUpdate.TabIndex = 51;
      btnAbortComfyResultTodoUpdate.Text = "Abort";
      btnAbortComfyResultTodoUpdate.UseVisualStyleBackColor = true;
      btnAbortComfyResultTodoUpdate.Click += btnAbortComfyResultTodoUpdate_Click;
      // 
      // btnUpdateComfyResultTodo
      // 
      btnUpdateComfyResultTodo.Anchor = AnchorStyles.Bottom;
      btnUpdateComfyResultTodo.Location = new Point(172, 447);
      btnUpdateComfyResultTodo.Margin = new Padding(3, 2, 3, 2);
      btnUpdateComfyResultTodo.Name = "btnUpdateComfyResultTodo";
      btnUpdateComfyResultTodo.Size = new Size(66, 21);
      btnUpdateComfyResultTodo.TabIndex = 50;
      btnUpdateComfyResultTodo.Text = "Update";
      btnUpdateComfyResultTodo.UseVisualStyleBackColor = true;
      btnUpdateComfyResultTodo.Click += btnUpdateComfyResultTodo_Click;
      // 
      // cbComfyResultSetReady
      // 
      cbComfyResultSetReady.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbComfyResultSetReady.AutoSize = true;
      cbComfyResultSetReady.Location = new Point(17, 449);
      cbComfyResultSetReady.Name = "cbComfyResultSetReady";
      cbComfyResultSetReady.Size = new Size(77, 19);
      cbComfyResultSetReady.TabIndex = 49;
      cbComfyResultSetReady.Text = "Set Ready";
      cbComfyResultSetReady.UseVisualStyleBackColor = true;
      cbComfyResultSetReady.CheckedChanged += cbComfyResultSetReady_CheckedChanged;
      // 
      // edComfyResultPreview
      // 
      edComfyResultPreview.AcceptsReturn = true;
      edComfyResultPreview.AcceptsTab = true;
      edComfyResultPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      edComfyResultPreview.Location = new Point(13, 197);
      edComfyResultPreview.Multiline = true;
      edComfyResultPreview.Name = "edComfyResultPreview";
      edComfyResultPreview.ScrollBars = ScrollBars.Vertical;
      edComfyResultPreview.Size = new Size(533, 245);
      edComfyResultPreview.TabIndex = 48;
      // 
      // lbComfyResult
      // 
      lbComfyResult.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      lbComfyResult.FormattingEnabled = true;
      lbComfyResult.Location = new Point(13, 12);
      lbComfyResult.Name = "lbComfyResult";
      lbComfyResult.Size = new Size(533, 139);
      lbComfyResult.TabIndex = 3;
      lbComfyResult.SelectedIndexChanged += lbComfyResult_SelectedIndexChanged;
      // 
      // tpArchiveOps
      // 
      tpArchiveOps.Controls.Add(tcArchiveOps);
      tpArchiveOps.Location = new Point(4, 24);
      tpArchiveOps.Name = "tpArchiveOps";
      tpArchiveOps.Size = new Size(577, 507);
      tpArchiveOps.TabIndex = 8;
      tpArchiveOps.Text = "Archive Ops";
      tpArchiveOps.UseVisualStyleBackColor = true;
      // 
      // tcArchiveOps
      // 
      tcArchiveOps.Controls.Add(tpArchiveReview);
      tcArchiveOps.Controls.Add(tpArchiveCommands);
      tcArchiveOps.Controls.Add(tpArchiveCompletes);
      tcArchiveOps.Dock = DockStyle.Fill;
      tcArchiveOps.Location = new Point(0, 0);
      tcArchiveOps.Name = "tcArchiveOps";
      tcArchiveOps.SelectedIndex = 0;
      tcArchiveOps.Size = new Size(577, 507);
      tcArchiveOps.TabIndex = 0;
      tcArchiveOps.SelectedIndexChanged += tcArchiveOps_SelectedIndexChanged;
      // 
      // tpArchiveReview
      // 
      tpArchiveReview.Controls.Add(cbArcReviewDeletePlan);
      tpArchiveReview.Controls.Add(btnCancelArcReview);
      tpArchiveReview.Controls.Add(btnUpdateArcReview);
      tpArchiveReview.Controls.Add(cbArcReviewSetReady);
      tpArchiveReview.Controls.Add(lbArcReviewMain);
      tpArchiveReview.Controls.Add(tbReviewSummary);
      tpArchiveReview.Controls.Add(lvArchiveReview);
      tpArchiveReview.Location = new Point(4, 24);
      tpArchiveReview.Name = "tpArchiveReview";
      tpArchiveReview.Padding = new Padding(3);
      tpArchiveReview.Size = new Size(569, 479);
      tpArchiveReview.TabIndex = 0;
      tpArchiveReview.Text = "Archive Review Plans";
      tpArchiveReview.UseVisualStyleBackColor = true;
      // 
      // cbArcReviewDeletePlan
      // 
      cbArcReviewDeletePlan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbArcReviewDeletePlan.AutoSize = true;
      cbArcReviewDeletePlan.Location = new Point(138, 453);
      cbArcReviewDeletePlan.Name = "cbArcReviewDeletePlan";
      cbArcReviewDeletePlan.Size = new Size(85, 19);
      cbArcReviewDeletePlan.TabIndex = 51;
      cbArcReviewDeletePlan.Text = "Delete Plan";
      cbArcReviewDeletePlan.UseVisualStyleBackColor = true;
      cbArcReviewDeletePlan.CheckedChanged += cbArcReviewSetReady_CheckedChanged;
      // 
      // btnCancelArcReview
      // 
      btnCancelArcReview.Anchor = AnchorStyles.Bottom;
      btnCancelArcReview.Location = new Point(354, 451);
      btnCancelArcReview.Margin = new Padding(3, 2, 3, 2);
      btnCancelArcReview.Name = "btnCancelArcReview";
      btnCancelArcReview.Size = new Size(66, 21);
      btnCancelArcReview.TabIndex = 50;
      btnCancelArcReview.Text = "Abort";
      btnCancelArcReview.UseVisualStyleBackColor = true;
      btnCancelArcReview.Click += btnCancelArcReview_Click;
      // 
      // btnUpdateArcReview
      // 
      btnUpdateArcReview.Anchor = AnchorStyles.Bottom;
      btnUpdateArcReview.Location = new Point(284, 451);
      btnUpdateArcReview.Margin = new Padding(3, 2, 3, 2);
      btnUpdateArcReview.Name = "btnUpdateArcReview";
      btnUpdateArcReview.Size = new Size(66, 21);
      btnUpdateArcReview.TabIndex = 49;
      btnUpdateArcReview.Text = "Update";
      btnUpdateArcReview.UseVisualStyleBackColor = true;
      btnUpdateArcReview.Click += btnUpdateArcReview_Click;
      // 
      // cbArcReviewSetReady
      // 
      cbArcReviewSetReady.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbArcReviewSetReady.AutoSize = true;
      cbArcReviewSetReady.Location = new Point(17, 453);
      cbArcReviewSetReady.Name = "cbArcReviewSetReady";
      cbArcReviewSetReady.Size = new Size(103, 19);
      cbArcReviewSetReady.TabIndex = 48;
      cbArcReviewSetReady.Text = "Set Plan Ready";
      cbArcReviewSetReady.UseVisualStyleBackColor = true;
      cbArcReviewSetReady.CheckedChanged += cbArcReviewSetReady_CheckedChanged;
      // 
      // lbArcReviewMain
      // 
      lbArcReviewMain.AutoSize = true;
      lbArcReviewMain.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
      lbArcReviewMain.Location = new Point(14, 10);
      lbArcReviewMain.Name = "lbArcReviewMain";
      lbArcReviewMain.Size = new Size(52, 21);
      lbArcReviewMain.TabIndex = 11;
      lbArcReviewMain.Text = "label9";
      // 
      // tbReviewSummary
      // 
      tbReviewSummary.AcceptsReturn = true;
      tbReviewSummary.AcceptsTab = true;
      tbReviewSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      tbReviewSummary.BorderStyle = BorderStyle.FixedSingle;
      tbReviewSummary.Location = new Point(15, 43);
      tbReviewSummary.Multiline = true;
      tbReviewSummary.Name = "tbReviewSummary";
      tbReviewSummary.ScrollBars = ScrollBars.Vertical;
      tbReviewSummary.Size = new Size(541, 142);
      tbReviewSummary.TabIndex = 7;
      // 
      // lvArchiveReview
      // 
      lvArchiveReview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      lvArchiveReview.Columns.AddRange(new ColumnHeader[] { lvcArcReviewSelect, lvcArcReviewSize, lvcArcReviewSource, lvcArcReviewTarget, lvcArcReviewInfo });
      lvArchiveReview.FullRowSelect = true;
      lvArchiveReview.GridLines = true;
      lvArchiveReview.Location = new Point(15, 202);
      lvArchiveReview.MultiSelect = false;
      lvArchiveReview.Name = "lvArchiveReview";
      lvArchiveReview.Size = new Size(541, 239);
      lvArchiveReview.TabIndex = 0;
      lvArchiveReview.UseCompatibleStateImageBehavior = false;
      lvArchiveReview.View = View.Details;
      lvArchiveReview.SelectedIndexChanged += lvArchiveReview_SelectedIndexChanged;
      // 
      // lvcArcReviewSelect
      // 
      lvcArcReviewSelect.Text = "";
      lvcArcReviewSelect.Width = 28;
      // 
      // lvcArcReviewSize
      // 
      lvcArcReviewSize.Text = "Size";
      lvcArcReviewSize.TextAlign = HorizontalAlignment.Right;
      lvcArcReviewSize.Width = 80;
      // 
      // lvcArcReviewSource
      // 
      lvcArcReviewSource.Text = "Source";
      lvcArcReviewSource.Width = 320;
      // 
      // lvcArcReviewTarget
      // 
      lvcArcReviewTarget.Text = "Target";
      // 
      // lvcArcReviewInfo
      // 
      lvcArcReviewInfo.Text = "Info";
      lvcArcReviewInfo.Width = 260;
      // 
      // tpArchiveCommands
      // 
      tpArchiveCommands.Controls.Add(btnAbortArcOps);
      tpArchiveCommands.Controls.Add(btnUpdateArcOps);
      tpArchiveCommands.Controls.Add(cbArcOpsCancelPlan);
      tpArchiveCommands.Controls.Add(lbArcOpsCurrent);
      tpArchiveCommands.Controls.Add(btnArchiveOpsStartStop);
      tpArchiveCommands.Controls.Add(tbArchiveOpSummary);
      tpArchiveCommands.Controls.Add(lvArchiveCommands);
      tpArchiveCommands.Location = new Point(4, 24);
      tpArchiveCommands.Name = "tpArchiveCommands";
      tpArchiveCommands.Padding = new Padding(3);
      tpArchiveCommands.Size = new Size(569, 479);
      tpArchiveCommands.TabIndex = 1;
      tpArchiveCommands.Text = "Archive Plans and Commands";
      tpArchiveCommands.UseVisualStyleBackColor = true;
      // 
      // btnAbortArcOps
      // 
      btnAbortArcOps.Anchor = AnchorStyles.Bottom;
      btnAbortArcOps.Location = new Point(355, 448);
      btnAbortArcOps.Margin = new Padding(3, 2, 3, 2);
      btnAbortArcOps.Name = "btnAbortArcOps";
      btnAbortArcOps.Size = new Size(66, 21);
      btnAbortArcOps.TabIndex = 54;
      btnAbortArcOps.Text = "Abort";
      btnAbortArcOps.UseVisualStyleBackColor = true;
      btnAbortArcOps.Click += btnAbortArcOps_Click;
      // 
      // btnUpdateArcOps
      // 
      btnUpdateArcOps.Anchor = AnchorStyles.Bottom;
      btnUpdateArcOps.Location = new Point(285, 448);
      btnUpdateArcOps.Margin = new Padding(3, 2, 3, 2);
      btnUpdateArcOps.Name = "btnUpdateArcOps";
      btnUpdateArcOps.Size = new Size(66, 21);
      btnUpdateArcOps.TabIndex = 53;
      btnUpdateArcOps.Text = "Update";
      btnUpdateArcOps.UseVisualStyleBackColor = true;
      btnUpdateArcOps.Click += btnUpdateArcOps_Click;
      // 
      // cbArcOpsCancelPlan
      // 
      cbArcOpsCancelPlan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbArcOpsCancelPlan.AutoSize = true;
      cbArcOpsCancelPlan.Location = new Point(18, 450);
      cbArcOpsCancelPlan.Name = "cbArcOpsCancelPlan";
      cbArcOpsCancelPlan.Size = new Size(88, 19);
      cbArcOpsCancelPlan.TabIndex = 52;
      cbArcOpsCancelPlan.Text = "Cancel Plan";
      cbArcOpsCancelPlan.UseVisualStyleBackColor = true;
      cbArcOpsCancelPlan.CheckedChanged += cbArcOpsCancelPlan_CheckedChanged;
      // 
      // lbArcOpsCurrent
      // 
      lbArcOpsCurrent.AutoSize = true;
      lbArcOpsCurrent.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
      lbArcOpsCurrent.Location = new Point(108, 171);
      lbArcOpsCurrent.Name = "lbArcOpsCurrent";
      lbArcOpsCurrent.Size = new Size(19, 21);
      lbArcOpsCurrent.TabIndex = 12;
      lbArcOpsCurrent.Text = "...";
      // 
      // btnArchiveOpsStartStop
      // 
      btnArchiveOpsStartStop.Font = new Font("Segoe UI", 12F);
      btnArchiveOpsStartStop.Location = new Point(18, 165);
      btnArchiveOpsStartStop.Name = "btnArchiveOpsStartStop";
      btnArchiveOpsStartStop.Size = new Size(75, 33);
      btnArchiveOpsStartStop.TabIndex = 9;
      btnArchiveOpsStartStop.Text = "Start";
      btnArchiveOpsStartStop.UseVisualStyleBackColor = true;
      btnArchiveOpsStartStop.Click += btnArchiveOpsStartStop_Click;
      // 
      // tbArchiveOpSummary
      // 
      tbArchiveOpSummary.AcceptsReturn = true;
      tbArchiveOpSummary.AcceptsTab = true;
      tbArchiveOpSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      tbArchiveOpSummary.Location = new Point(15, 15);
      tbArchiveOpSummary.Multiline = true;
      tbArchiveOpSummary.Name = "tbArchiveOpSummary";
      tbArchiveOpSummary.ScrollBars = ScrollBars.Vertical;
      tbArchiveOpSummary.Size = new Size(541, 142);
      tbArchiveOpSummary.TabIndex = 8;
      // 
      // lvArchiveCommands
      // 
      lvArchiveCommands.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      lvArchiveCommands.Columns.AddRange(new ColumnHeader[] { lvcArcCmdSelect, lvcArcCmdSize, lvcArcCmdSource, lvcArcCmdTarget, lvcArcCmdInfo });
      lvArchiveCommands.FullRowSelect = true;
      lvArchiveCommands.GridLines = true;
      lvArchiveCommands.Location = new Point(15, 204);
      lvArchiveCommands.MultiSelect = false;
      lvArchiveCommands.Name = "lvArchiveCommands";
      lvArchiveCommands.Size = new Size(548, 239);
      lvArchiveCommands.TabIndex = 1;
      lvArchiveCommands.UseCompatibleStateImageBehavior = false;
      lvArchiveCommands.View = View.Details;
      lvArchiveCommands.SelectedIndexChanged += lvArchiveCommands_SelectedIndexChanged;
      // 
      // lvcArcCmdSelect
      // 
      lvcArcCmdSelect.Text = "";
      lvcArcCmdSelect.Width = 28;
      // 
      // lvcArcCmdSize
      // 
      lvcArcCmdSize.Text = "Size";
      lvcArcCmdSize.TextAlign = HorizontalAlignment.Right;
      lvcArcCmdSize.Width = 80;
      // 
      // lvcArcCmdSource
      // 
      lvcArcCmdSource.Text = "Source";
      lvcArcCmdSource.Width = 320;
      // 
      // lvcArcCmdTarget
      // 
      lvcArcCmdTarget.Text = "Target";
      lvcArcCmdTarget.Width = 320;
      // 
      // lvcArcCmdInfo
      // 
      lvcArcCmdInfo.Text = "Info";
      lvcArcCmdInfo.Width = 260;
      // 
      // tpArchiveCompletes
      // 
      tpArchiveCompletes.Controls.Add(cbArcResultDeletePlan);
      tpArchiveCompletes.Controls.Add(btnAbortArcResult);
      tpArchiveCompletes.Controls.Add(btnUpdateArcResult);
      tpArchiveCompletes.Controls.Add(cbArcResultRestore);
      tpArchiveCompletes.Controls.Add(lbArcResultPlan);
      tpArchiveCompletes.Controls.Add(tbArchiveResultsSummary);
      tpArchiveCompletes.Controls.Add(lvArchiveResults);
      tpArchiveCompletes.Location = new Point(4, 24);
      tpArchiveCompletes.Name = "tpArchiveCompletes";
      tpArchiveCompletes.Size = new Size(569, 479);
      tpArchiveCompletes.TabIndex = 2;
      tpArchiveCompletes.Text = "Operation Results";
      tpArchiveCompletes.UseVisualStyleBackColor = true;
      // 
      // cbArcResultDeletePlan
      // 
      cbArcResultDeletePlan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbArcResultDeletePlan.AutoSize = true;
      cbArcResultDeletePlan.Location = new Point(151, 447);
      cbArcResultDeletePlan.Name = "cbArcResultDeletePlan";
      cbArcResultDeletePlan.Size = new Size(85, 19);
      cbArcResultDeletePlan.TabIndex = 55;
      cbArcResultDeletePlan.Text = "Delete Plan";
      cbArcResultDeletePlan.UseVisualStyleBackColor = true;
      cbArcResultDeletePlan.CheckedChanged += cbArcResultRestore_CheckedChanged;
      // 
      // btnAbortArcResult
      // 
      btnAbortArcResult.Anchor = AnchorStyles.Bottom;
      btnAbortArcResult.Location = new Point(367, 445);
      btnAbortArcResult.Margin = new Padding(3, 2, 3, 2);
      btnAbortArcResult.Name = "btnAbortArcResult";
      btnAbortArcResult.Size = new Size(66, 21);
      btnAbortArcResult.TabIndex = 54;
      btnAbortArcResult.Text = "Abort";
      btnAbortArcResult.UseVisualStyleBackColor = true;
      btnAbortArcResult.Click += btnAbortArcResult_Click;
      // 
      // btnUpdateArcResult
      // 
      btnUpdateArcResult.Anchor = AnchorStyles.Bottom;
      btnUpdateArcResult.Location = new Point(297, 445);
      btnUpdateArcResult.Margin = new Padding(3, 2, 3, 2);
      btnUpdateArcResult.Name = "btnUpdateArcResult";
      btnUpdateArcResult.Size = new Size(66, 21);
      btnUpdateArcResult.TabIndex = 53;
      btnUpdateArcResult.Text = "Update";
      btnUpdateArcResult.UseVisualStyleBackColor = true;
      btnUpdateArcResult.Click += btnUpdateArcResult_Click;
      // 
      // cbArcResultRestore
      // 
      cbArcResultRestore.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      cbArcResultRestore.AutoSize = true;
      cbArcResultRestore.Location = new Point(30, 447);
      cbArcResultRestore.Name = "cbArcResultRestore";
      cbArcResultRestore.Size = new Size(103, 19);
      cbArcResultRestore.TabIndex = 52;
      cbArcResultRestore.Text = "Set Plan Ready";
      cbArcResultRestore.UseVisualStyleBackColor = true;
      cbArcResultRestore.CheckedChanged += cbArcResultRestore_CheckedChanged;
      // 
      // lbArcResultPlan
      // 
      lbArcResultPlan.AutoSize = true;
      lbArcResultPlan.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
      lbArcResultPlan.Location = new Point(17, 18);
      lbArcResultPlan.Name = "lbArcResultPlan";
      lbArcResultPlan.Size = new Size(119, 21);
      lbArcResultPlan.TabIndex = 10;
      lbArcResultPlan.Text = "lbArcResultPlan";
      // 
      // tbArchiveResultsSummary
      // 
      tbArchiveResultsSummary.AcceptsReturn = true;
      tbArchiveResultsSummary.AcceptsTab = true;
      tbArchiveResultsSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      tbArchiveResultsSummary.BorderStyle = BorderStyle.FixedSingle;
      tbArchiveResultsSummary.Location = new Point(15, 51);
      tbArchiveResultsSummary.Multiline = true;
      tbArchiveResultsSummary.Name = "tbArchiveResultsSummary";
      tbArchiveResultsSummary.ScrollBars = ScrollBars.Vertical;
      tbArchiveResultsSummary.Size = new Size(541, 142);
      tbArchiveResultsSummary.TabIndex = 8;
      // 
      // lvArchiveResults
      // 
      lvArchiveResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
      lvArchiveResults.AutoArrange = false;
      lvArchiveResults.Columns.AddRange(new ColumnHeader[] { lvcArcResultSelect, lvcArcResultSize, lvcArcResultSource, lvcArcResultTarget, lvcArcResultInfo });
      lvArchiveResults.FullRowSelect = true;
      lvArchiveResults.GridLines = true;
      lvArchiveResults.Location = new Point(17, 199);
      lvArchiveResults.MultiSelect = false;
      lvArchiveResults.Name = "lvArchiveResults";
      lvArchiveResults.Size = new Size(541, 237);
      lvArchiveResults.TabIndex = 1;
      lvArchiveResults.UseCompatibleStateImageBehavior = false;
      lvArchiveResults.View = View.Details;
      lvArchiveResults.SelectedIndexChanged += lvArchiveResults_SelectedIndexChanged;
      // 
      // lvcArcResultSelect
      // 
      lvcArcResultSelect.Text = "";
      lvcArcResultSelect.Width = 28;
      // 
      // lvcArcResultSize
      // 
      lvcArcResultSize.Text = "Size";
      lvcArcResultSize.TextAlign = HorizontalAlignment.Right;
      lvcArcResultSize.Width = 80;
      // 
      // lvcArcResultSource
      // 
      lvcArcResultSource.Text = "Source";
      lvcArcResultSource.Width = 320;
      // 
      // lvcArcResultTarget
      // 
      lvcArcResultTarget.Text = "Target";
      lvcArcResultTarget.Width = 320;
      // 
      // lvcArcResultInfo
      // 
      lvcArcResultInfo.Text = "Info";
      lvcArcResultInfo.Width = 260;
      // 
      // tpLogViewer
      // 
      tpLogViewer.Controls.Add(scLogViewerRoot);
      tpLogViewer.Location = new Point(4, 24);
      tpLogViewer.Name = "tpLogViewer";
      tpLogViewer.Padding = new Padding(3);
      tpLogViewer.Size = new Size(577, 507);
      tpLogViewer.TabIndex = 9;
      tpLogViewer.Text = "Log Viewer";
      tpLogViewer.UseVisualStyleBackColor = true;
      tpLogViewer.Enter += tpLogViewer_Enter;
      tpLogViewer.Leave += tpLogViewer_Leave;
      // 
      // scLogViewerRoot
      // 
      scLogViewerRoot.BackColor = SystemColors.ActiveCaption;
      scLogViewerRoot.Dock = DockStyle.Fill;
      scLogViewerRoot.Location = new Point(3, 3);
      scLogViewerRoot.Name = "scLogViewerRoot";
      scLogViewerRoot.Orientation = Orientation.Horizontal;
      // 
      // scLogViewerRoot.Panel1
      // 
      scLogViewerRoot.Panel1.BackColor = SystemColors.Control;
      scLogViewerRoot.Panel1.Controls.Add(btnLogRefresh);
      scLogViewerRoot.Panel1.Controls.Add(lvLog);
      scLogViewerRoot.Panel1.Resize += splitContainer4_Panel1_Resize;
      // 
      // scLogViewerRoot.Panel2
      // 
      scLogViewerRoot.Panel2.Controls.Add(scLogViewerBottom);
      scLogViewerRoot.Size = new Size(571, 501);
      scLogViewerRoot.SplitterDistance = 215;
      scLogViewerRoot.TabIndex = 0;
      // 
      // btnLogRefresh
      // 
      btnLogRefresh.Location = new Point(491, 5);
      btnLogRefresh.Name = "btnLogRefresh";
      btnLogRefresh.Size = new Size(75, 23);
      btnLogRefresh.TabIndex = 22;
      btnLogRefresh.Text = "Refresh";
      btnLogRefresh.UseVisualStyleBackColor = true;
      // 
      // lvLog
      // 
      lvLog.Dock = DockStyle.Bottom;
      lvLog.FullRowSelect = true;
      lvLog.Location = new Point(0, 39);
      lvLog.Name = "lvLog";
      lvLog.Size = new Size(571, 176);
      lvLog.TabIndex = 21;
      lvLog.UseCompatibleStateImageBehavior = false;
      lvLog.View = View.Details;
      lvLog.SelectedIndexChanged += LvLog_SelectedIndexChanged;
      // 
      // scLogViewerBottom
      // 
      scLogViewerBottom.BackColor = SystemColors.ActiveCaption;
      scLogViewerBottom.Dock = DockStyle.Fill;
      scLogViewerBottom.ForeColor = SystemColors.Control;
      scLogViewerBottom.Location = new Point(0, 0);
      scLogViewerBottom.Name = "scLogViewerBottom";
      // 
      // scLogViewerBottom.Panel1
      // 
      scLogViewerBottom.Panel1.Controls.Add(tbLogInput);
      // 
      // scLogViewerBottom.Panel2
      // 
      scLogViewerBottom.Panel2.Controls.Add(tbLogOutput);
      scLogViewerBottom.Size = new Size(571, 282);
      scLogViewerBottom.SplitterDistance = 268;
      scLogViewerBottom.TabIndex = 0;
      // 
      // tbLogInput
      // 
      tbLogInput.AutoCompleteBracketsList = new char[]
  {
    '(',
    ')',
    '{',
    '}',
    '[',
    ']',
    '"',
    '"',
    '\'',
    '\''
  };
      tbLogInput.AutoIndentCharsPatterns = "^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;=]+);\r\n^\\s*(case|default)\\s*[^:]*(?<range>:)\\s*(?<range>[^;]+);";
      tbLogInput.AutoScrollMinSize = new Size(0, 14);
      tbLogInput.BackBrush = null;
      tbLogInput.BorderStyle = BorderStyle.FixedSingle;
      tbLogInput.CharHeight = 14;
      tbLogInput.CharWidth = 8;
      tbLogInput.ContextMenuStrip = cmsEditor;
      tbLogInput.DefaultMarkerSize = 8;
      tbLogInput.DisabledColor = Color.FromArgb(100, 180, 180, 180);
      tbLogInput.Dock = DockStyle.Fill;
      tbLogInput.FindForm = null;
      tbLogInput.Font = new Font("Courier New", 9.75F);
      tbLogInput.ForeColor = SystemColors.ActiveCaptionText;
      tbLogInput.GoToForm = null;
      tbLogInput.Hotkeys = resources.GetString("tbLogInput.Hotkeys");
      tbLogInput.IsReplaceMode = false;
      tbLogInput.Location = new Point(0, 0);
      tbLogInput.Name = "tbLogInput";
      tbLogInput.Paddings = new Padding(0);
      tbLogInput.ReplaceForm = null;
      tbLogInput.SelectionColor = Color.FromArgb(60, 0, 0, 255);
      tbLogInput.ServiceColors = (FastColoredTextBoxNS.ServiceColors)resources.GetObject("tbLogInput.ServiceColors");
      tbLogInput.Size = new Size(268, 282);
      tbLogInput.TabIndex = 1;
      tbLogInput.Text = "Future Inputs";
      tbLogInput.WordWrap = true;
      tbLogInput.WordWrapAutoIndent = false;
      tbLogInput.WordWrapMode = FastColoredTextBoxNS.WordWrapMode.CharWrapControlWidth;
      tbLogInput.Zoom = 100;
      // 
      // tbLogOutput
      // 
      tbLogOutput.AutoCompleteBracketsList = new char[]
  {
    '(',
    ')',
    '{',
    '}',
    '[',
    ']',
    '"',
    '"',
    '\'',
    '\''
  };
      tbLogOutput.AutoIndentCharsPatterns = "^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;=]+);\r\n^\\s*(case|default)\\s*[^:]*(?<range>:)\\s*(?<range>[^;]+);";
      tbLogOutput.AutoScrollMinSize = new Size(0, 14);
      tbLogOutput.BackBrush = null;
      tbLogOutput.BorderStyle = BorderStyle.FixedSingle;
      tbLogOutput.CharHeight = 14;
      tbLogOutput.CharWidth = 8;
      tbLogOutput.ContextMenuStrip = cmsEditor;
      tbLogOutput.DefaultMarkerSize = 8;
      tbLogOutput.DisabledColor = Color.FromArgb(100, 180, 180, 180);
      tbLogOutput.Dock = DockStyle.Fill;
      tbLogOutput.FindForm = null;
      tbLogOutput.Font = new Font("Courier New", 9.75F);
      tbLogOutput.ForeColor = SystemColors.ActiveCaptionText;
      tbLogOutput.GoToForm = null;
      tbLogOutput.Hotkeys = resources.GetString("tbLogOutput.Hotkeys");
      tbLogOutput.IsReplaceMode = false;
      tbLogOutput.Location = new Point(0, 0);
      tbLogOutput.Name = "tbLogOutput";
      tbLogOutput.Paddings = new Padding(0);
      tbLogOutput.ReplaceForm = null;
      tbLogOutput.SelectionColor = Color.FromArgb(60, 0, 0, 255);
      tbLogOutput.ServiceColors = (FastColoredTextBoxNS.ServiceColors)resources.GetObject("tbLogOutput.ServiceColors");
      tbLogOutput.Size = new Size(299, 282);
      tbLogOutput.TabIndex = 1;
      tbLogOutput.Text = "Future output area";
      tbLogOutput.WordWrap = true;
      tbLogOutput.WordWrapAutoIndent = false;
      tbLogOutput.WordWrapMode = FastColoredTextBoxNS.WordWrapMode.CharWrapControlWidth;
      tbLogOutput.Zoom = 100;
      // 
      // tbErrorOut
      // 
      tbErrorOut.Dock = DockStyle.Fill;
      tbErrorOut.Location = new Point(0, 25);
      tbErrorOut.Margin = new Padding(3, 2, 3, 2);
      tbErrorOut.Multiline = true;
      tbErrorOut.Name = "tbErrorOut";
      tbErrorOut.ScrollBars = ScrollBars.Both;
      tbErrorOut.Size = new Size(585, 98);
      tbErrorOut.TabIndex = 1;
      // 
      // tsErrorPopup
      // 
      tsErrorPopup.ImageScalingSize = new Size(20, 20);
      tsErrorPopup.Items.AddRange(new ToolStripItem[] { toolStripLabel1, tsBtnDismiss });
      tsErrorPopup.Location = new Point(0, 0);
      tsErrorPopup.Name = "tsErrorPopup";
      tsErrorPopup.Size = new Size(585, 25);
      tsErrorPopup.TabIndex = 0;
      tsErrorPopup.Text = "Hide";
      // 
      // toolStripLabel1
      // 
      toolStripLabel1.Name = "toolStripLabel1";
      toolStripLabel1.Size = new Size(75, 22);
      toolStripLabel1.Text = "Notifications";
      // 
      // tsBtnDismiss
      // 
      tsBtnDismiss.DisplayStyle = ToolStripItemDisplayStyle.Text;
      tsBtnDismiss.ImageTransparentColor = Color.Magenta;
      tsBtnDismiss.Name = "tsBtnDismiss";
      tsBtnDismiss.Size = new Size(23, 22);
      tsBtnDismiss.Text = "✕";
      tsBtnDismiss.TextImageRelation = TextImageRelation.Overlay;
      tsBtnDismiss.Click += tsBtnDismiss_Click;
      // 
      // splitter1
      // 
      splitter1.Location = new Point(0, 0);
      splitter1.Margin = new Padding(3, 2, 3, 2);
      splitter1.Name = "splitter1";
      splitter1.Size = new Size(4, 661);
      splitter1.TabIndex = 0;
      splitter1.TabStop = false;
      // 
      // tRun
      // 
      tRun.Interval = 250;
      tRun.Tick += tRun_Tick;
      // 
      // tRunComfy
      // 
      tRunComfy.Interval = 250;
      tRunComfy.Tick += tRunComfy_Tick;
      // 
      // tSwarm
      // 
      tSwarm.Interval = 1000;
      tSwarm.Tick += tSwarm_Tick;
      // 
      // tLog
      // 
      tLog.Interval = 500;
      tLog.Tick += tLog_Tick;
      // 
      // tRunArchiveLine
      // 
      tRunArchiveLine.Tick += tRunArchiveLine_Tick;
      // 
      // tRefreshLogViewer
      // 
      tRefreshLogViewer.Interval = 2000;
      tRefreshLogViewer.Tick += tRefreshLogViewer_Tick;
      // 
      // Form1
      // 
      AutoScaleDimensions = new SizeF(7F, 15F);
      AutoScaleMode = AutoScaleMode.Font;
      ClientSize = new Size(840, 661);
      Controls.Add(splitContainer1);
      Icon = (Icon)resources.GetObject("$this.Icon");
      Margin = new Padding(3, 2, 3, 2);
      Name = "Form1";
      Text = "TheLoom on WeaversGuild";
      FormClosing += Form1_FormClosing;
      Shown += Form1_Shown;
      Resize += Form1_Resize;
      splitContainer1.Panel1.ResumeLayout(false);
      splitContainer1.Panel2.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
      splitContainer1.ResumeLayout(false);
      splitContainer2.Panel1.ResumeLayout(false);
      splitContainer2.Panel2.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
      splitContainer2.ResumeLayout(false);
      cmsTreeMenus.ResumeLayout(false);
      splitContainer3.Panel1.ResumeLayout(false);
      splitContainer3.Panel2.ResumeLayout(false);
      splitContainer3.Panel2.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)splitContainer3).EndInit();
      splitContainer3.ResumeLayout(false);
      tabControl1.ResumeLayout(false);
      tpSettings.ResumeLayout(false);
      tpSettings.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)edCoolDownMs).EndInit();
      tpItem.ResumeLayout(false);
      tpItem.PerformLayout();
      tabControl2.ResumeLayout(false);
      tpItemDesc.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)edItemDesc).EndInit();
      cmsEditor.ResumeLayout(false);
      tpData.ResumeLayout(false);
      tpData.PerformLayout();
      tpHtml.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)wvDescription).EndInit();
      tpSearch.ResumeLayout(false);
      tpSearch.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)edSearchMaxResults).EndInit();
      tpMain.ResumeLayout(false);
      tcMainSchedule.ResumeLayout(false);
      tpReview.ResumeLayout(false);
      tpReview.PerformLayout();
      tpSchedule.ResumeLayout(false);
      tpSchedule.PerformLayout();
      tpResults.ResumeLayout(false);
      tpResults.PerformLayout();
      tpComfy.ResumeLayout(false);
      tcComfyScheduleSwitch.ResumeLayout(false);
      tpComfyReadyReview.ResumeLayout(false);
      tpComfyReadyReview.PerformLayout();
      tpComfySchedule.ResumeLayout(false);
      tpComfySchedule.PerformLayout();
      tpComfyResultReview.ResumeLayout(false);
      tpComfyResultReview.PerformLayout();
      tpArchiveOps.ResumeLayout(false);
      tcArchiveOps.ResumeLayout(false);
      tpArchiveReview.ResumeLayout(false);
      tpArchiveReview.PerformLayout();
      tpArchiveCommands.ResumeLayout(false);
      tpArchiveCommands.PerformLayout();
      tpArchiveCompletes.ResumeLayout(false);
      tpArchiveCompletes.PerformLayout();
      tpLogViewer.ResumeLayout(false);
      scLogViewerRoot.Panel1.ResumeLayout(false);
      scLogViewerRoot.Panel2.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)scLogViewerRoot).EndInit();
      scLogViewerRoot.ResumeLayout(false);
      scLogViewerBottom.Panel1.ResumeLayout(false);
      scLogViewerBottom.Panel2.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)scLogViewerBottom).EndInit();
      scLogViewerBottom.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)tbLogInput).EndInit();
      ((System.ComponentModel.ISupportInitialize)tbLogOutput).EndInit();
      tsErrorPopup.ResumeLayout(false);
      tsErrorPopup.PerformLayout();
      ResumeLayout(false);
    }

    #endregion

    private SplitContainer splitContainer1;
    private SplitContainer splitContainer2;
    private TreeView tvKb;
    private SplitContainer splitContainer3;
    private TabControl tabControl1;
    private TabPage tpSettings;
    private TabPage tpItem;
    private Splitter splitter1;
    private ContextMenuStrip cmsTreeMenus;
    private ToolStripMenuItem miReloadTree;
    private ToolStripMenuItem miAddProjectRoot;
    private ImageList ilTreeImages;
    private ToolStripMenuItem miAddSubProject;
    private ToolStripSeparator miSepRefreshBottom;
    private ToolStrip tsErrorPopup;
    private ToolStripLabel toolStripLabel1;
    private ToolStripButton tsBtnDismiss;
    private TextBox tbErrorOut;
    private Button btnArchive;
    private Label lbItemId;
    private Button btnAbortItem;
    private Button btnUpdateItem;
    private Label lbType;
    private Label lbItemName;
    private ComboBox edItemType;
    private TextBox edItemName;
    private TabControl tabControl2;
    private TabPage tpItemDesc;
    private TabPage tpData;    
    private TextBox edItemData;
    private Label label2;
    private TextBox edAppDefaultFolder;
    private ToolStripSeparator miSepGenBottom;
    private ToolStripMenuItem miDeleteItem;
    private Button btnAppDefaultFolderBrowse;
    private Button btnCancelAppDefaultF;
    private Button btnSaveDefaultFolder;
    private Button btnShowErrors;
    private ToolStripMenuItem miAddFile;
    private ToolStripSeparator miSepAddBottom;
    private ToolStripMenuItem miGenerate;
    private ToolStripMenuItem miAddLibrary;
    private ToolStripMenuItem miAddDiModel;
    private ToolStripMenuItem miAddNamespace;
    private ToolStripMenuItem miAddClass;
    private ToolStripMenuItem miAddSolution;
    private ToolStripMenuItem miAddSolutionImport;
    private ToolStripMenuItem miAddClassImport;
    private ToolStripMenuItem miAddClassProp;
    private ToolStripMenuItem miAddClassMethod;
    private Button btnGenerateDesc;
    private ToolStripMenuItem miAddClassMethodParam;
    private FastColoredTextBoxNS.FastColoredTextBox edItemDesc;
    private ToolStripMenuItem miAddEntity;
    private ToolStripMenuItem miAddEntityProperty;
    private CheckBox cbShowPkgInLib;
    private Button btnWriteFile;
    private TabPage tpHtml;
    private Microsoft.Web.WebView2.WinForms.WebView2 wvDescription;
    private CheckBox cbShowSessions;
    private ToolStripMenuItem miAddDigitalOperator;
    private ToolStripMenuItem miAddOrgFolder;
    private ToolStripMenuItem miAddOrgFile;
    private Button btnImportOrgDocs;
    private ToolStripMenuItem miAddOrgDesk;
    private ToolStripMenuItem miAddDeskTodo;
    private Button btnAttemptTodo;
    private ToolStripMenuItem miAddForeachTodo;
    private TabPage tpSchedule;
    private TabPage tpReview;
    private Label labelNotReady;
    private ListBox lbNotReady;
    private Button btnStartStop;
    private ListBox lbReady;
    private TextBox edReadyRefItem;
    private TextBox edReadyPrompt;
    private TextBox edReadyTodoName;
    private Button btnAbortReadUpdate;
    private Button btnUpdateReady;
    private CheckBox cbSetReadyfromReview;
    private System.Windows.Forms.Timer tRun;
    private Label lbWorkingStatus;
    private TextBox edWorkingRefItem;
    private TextBox edWorkingPrompt;
    private TextBox edWorkingName;
    private Button btnAbortWorking;
    private Button btnUpdateWorking;
    private CheckBox cbReadyWorking;
    private TabPage tpResults;
    private Label label1;
    private ListBox lbTodoResults;
    private ComboBox cbTodoResultType;
    private CheckBox cbDeleteResult;
    private Button btnCancelUpdateResultStatus;
    private Button btnUpdateResultStatus;
    private CheckBox cbArchiveResult;
    private TextBox edResultTodoDetails;
    private CheckBox cbDeleteNotReady;
    private ToolStripMenuItem miAddOrgRole;
    private ComboBox cbHarness;
    private LinkLabel lbClaudeLaunch;
    private ToolStripMenuItem miAddWorkGroup;
    private ToolStripMenuItem miAddOrgRssFolder;
    private ToolStripMenuItem miAddRssChannel;
    private ToolStripMenuItem miResyncChannel;
    private ToolStripMenuItem miResolveLink;
    private ToolStripMenuItem miExtractLinks;
    private ToolStripMenuItem miAddGithubToken;
    private ToolStripMenuItem miAddGitHubRepo;
    private ToolStripMenuItem miDoGitClone;
    private ToolStripMenuItem miDoGitRefStatus;
    private ToolStripMenuItem miDoCheckout;
    private TabPage tpSearch;
    private Label lbSearchText;
    private TextBox tbSearchText;
    private TextBox tbSearchResults;
    private Button btnSearchText;
    private Label label4;
    private Label label3;
    private NumericUpDown edSearchMaxResults;
    private ComboBox cbSearchTypeFilter;
    private ToolStripMenuItem miAddRealm;
    private ToolStripMenuItem miAddStory;
    private ToolStripMenuItem miAddScene;
    private ToolStripMenuItem miAddBeat;
    private ToolStripMenuItem miAddCallSheet;
    private ToolStripMenuItem miAddCharacter;
    private ToolStripMenuItem miAddPerformance;
    private ToolStripMenuItem miAddObserved;
    private ToolStripMenuItem miMoveItemUp;
    private ToolStripMenuItem miRemoveCompletedTodo;
    private NumericUpDown edCoolDownMs;
    private CheckBox cbCoolDown;
    private ToolStripMenuItem miEmptyDesk;
    private ToolStripMenuItem miAddRssLinkedHtml;
    private ToolStripMenuItem miDuplicateItem;
    private ToolStripMenuItem miAddGameRoom;
    private ToolStripMenuItem miAddChessGame;
    private ToolStripMenuItem miAddPattern;
    private ToolStripMenuItem miAddPatDimension;
    private ToolStripMenuItem miAddPatDimOption;
    private ToolStripMenuItem miGetNextDraw;
    private ToolStripMenuItem miAddComfyWorkflow;
    private ToolStripMenuItem miAddComfyWfParam;
    private ToolStripMenuItem miAddComfyTodo;
    private TabPage tpComfy;
    private TabControl tcComfyScheduleSwitch;
    private TabPage tpComfyReadyReview;
    private TabPage tpComfySchedule;
    private TabPage tpComfyResultReview;
    private ListBox lbComfyNotReady;
    private ListBox lbComfySchedule;
    private ListBox lbComfyResult;
    private Button btnAttemptComfyTodo;
    private TextBox edComfyReadyPreview;
    private CheckBox cbComfyReadyDoDelete;
    private Button btnAbortComfyReadyTodoUpdate;
    private Button btnUpdateComfyReadyTodo;
    private CheckBox cbComfyReadySetReady;
    private Button btnAbortComfyScheduleTodoUpdate;
    private Button btnUpdateComfyScheduleTodo;
    private CheckBox cbComfyScheduleSetReady;
    private TextBox edComfySchedulePreview;
    private CheckBox cbComfyResultDoDelete;
    private Button btnAbortComfyResultTodoUpdate;
    private Button btnUpdateComfyResultTodo;
    private CheckBox cbComfyResultSetReady;
    private TextBox edComfyResultPreview;
    private Label lbComfyWorkingStatus;
    private System.Windows.Forms.Timer tRunComfy;
    private ToolStripMenuItem miAddComfyOpFolder;
    private ToolStripMenuItem miAddMusicAlbum;
    private ToolStripMenuItem miAddMusicTrack;
    private ToolStripMenuItem miAddLinkedOn;
    private Label label5;
    private Label label6;
    private CheckBox cbJoinSwarm;
    private CheckBox cbSwarmOnStartup;
    private Label lbSwarmConStatus;
    private Button btnTestLine;
    private ContextMenuStrip cmsEditor;
    private ToolStripMenuItem miDescSelectAll;
    private ToolStripMenuItem miDescCopy;
    private ToolStripMenuItem miDescPaste;
    private TabPage tpMain;
    private TabControl tcMainSchedule;
    private ListView lvActiveSwarm;
    private System.Windows.Forms.Timer tSwarm;
    private Label label7;
    private ColumnHeader columnHeader1;
    private ColumnHeader columnHeader2;
    private ColumnHeader columnHeader3;
    private ColumnHeader columnHeader4;
    private Button btnChangeDetected;
    private System.Windows.Forms.Timer tLog;
    private ToolStripMenuItem miRelocateMedia;
    private ToolStripMenuItem miAddArchive;
    private ToolStripMenuItem miReSyncArchive;
    private ToolStripMenuItem miAddReplicaPolicy;
    private ToolStripMenuItem miAddOffloadPolicy;
    private ToolStripMenuItem miBuildPlan;
    private TabPage tpArchiveOps;
    private TabControl tcArchiveOps;
    private TabPage tpArchiveReview;
    private TabPage tpArchiveCommands;
    private TabPage tpArchiveCompletes;
    private ListView lvArchiveReview;
    private ListView lvArchiveCommands;
    private ListView lvArchiveResults;
    private TextBox tbReviewSummary;
    private TextBox tbArchiveOpSummary;
    private TextBox tbArchiveResultsSummary;
    private ColumnHeader lvcArcReviewSelect;
    private ColumnHeader lvcArcReviewSize;
    private ColumnHeader lvcArcReviewSource;
    private ColumnHeader lvcArcReviewTarget;
    private ColumnHeader lvcArcReviewInfo;
    private ColumnHeader lvcArcCmdSelect;
    private ColumnHeader lvcArcCmdSize;
    private ColumnHeader lvcArcCmdSource;
    private ColumnHeader lvcArcCmdTarget;
    private ColumnHeader lvcArcCmdInfo;
    private ColumnHeader lvcArcResultSelect;
    private ColumnHeader lvcArcResultSize;
    private ColumnHeader lvcArcResultSource;
    private ColumnHeader lvcArcResultTarget;
    private ColumnHeader lvcArcResultInfo;
    private Label lbArcReviewMain;
    private Label lbArcResultPlan;
    private CheckBox cbArcReviewDeletePlan;
    private Button btnCancelArcReview;
    private Button btnUpdateArcReview;
    private CheckBox cbArcReviewSetReady;
    private Label lbArcOpsCurrent;
    private Button btnArchiveOpsStartStop;
    private Button btnAbortArcOps;
    private Button btnUpdateArcOps;
    private CheckBox cbArcOpsCancelPlan;
    private CheckBox cbArcResultDeletePlan;
    private Button btnAbortArcResult;
    private Button btnUpdateArcResult;
    private CheckBox cbArcResultRestore;
    private System.Windows.Forms.Timer tRunArchiveLine;
    private ToolStripMenuItem miAddSurvey;
    private ToolStripMenuItem miAddQuestion;
    private ToolStripMenuItem miAddOption;
    private TextBox lbRelationId;
    private Label label8;
    private LinkLabel lbGrokLaunch;
    private TabPage tpLogViewer;
    private SplitContainer scLogViewerRoot;
    private SplitContainer scLogViewerBottom;
    private FastColoredTextBoxNS.FastColoredTextBox tbLogInput;
    private FastColoredTextBoxNS.FastColoredTextBox tbLogOutput;
    private ListView lvLog;
    private Button btnLogRefresh;
    private ToolStripMenuItem miAddTestSuite;
    private ToolStripMenuItem miRunTestSuite;
    private System.Windows.Forms.Timer tRefreshLogViewer;
  }
}
