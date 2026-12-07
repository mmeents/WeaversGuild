namespace TheLoomApp {
  partial class GetNewSurveyItemDetailsDialog {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      lbNewItemName = new Label();
      edName = new TextBox();
      label1 = new Label();
      edVersion = new TextBox();
      lbWhich = new Label();
      cbItemLookup = new ComboBox();
      cbDataType = new ComboBox();
      lbItemType = new Label();
      label2 = new Label();
      lbWhichId = new Label();
      btnOk = new Button();
      btnCancel = new Button();
      edQuestion = new TextBox();
      cbQuestionRequired = new CheckBox();
      SuspendLayout();
      // 
      // lbNewItemName
      // 
      lbNewItemName.AutoSize = true;
      lbNewItemName.Font = new Font("Segoe UI", 10.2F);
      lbNewItemName.Location = new Point(60, 45);
      lbNewItemName.Name = "lbNewItemName";
      lbNewItemName.Size = new Size(48, 19);
      lbNewItemName.TabIndex = 7;
      lbNewItemName.Text = "Name:";
      // 
      // edName
      // 
      edName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      edName.BorderStyle = BorderStyle.FixedSingle;
      edName.Font = new Font("Segoe UI", 10.2F);
      edName.Location = new Point(116, 43);
      edName.Margin = new Padding(3, 4, 3, 4);
      edName.Name = "edName";
      edName.Size = new Size(466, 26);
      edName.TabIndex = 6;
      // 
      // label1
      // 
      label1.AutoSize = true;
      label1.Font = new Font("Segoe UI", 10.2F);
      label1.Location = new Point(56, 79);
      label1.Name = "label1";
      label1.Size = new Size(54, 19);
      label1.TabIndex = 9;
      label1.Text = "Version";
      // 
      // edVersion
      // 
      edVersion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      edVersion.BorderStyle = BorderStyle.FixedSingle;
      edVersion.Font = new Font("Segoe UI", 10.2F);
      edVersion.Location = new Point(116, 77);
      edVersion.Margin = new Padding(3, 4, 3, 4);
      edVersion.Name = "edVersion";
      edVersion.Size = new Size(466, 26);
      edVersion.TabIndex = 8;
      // 
      // lbWhich
      // 
      lbWhich.AutoSize = true;
      lbWhich.Location = new Point(58, 180);
      lbWhich.Name = "lbWhich";
      lbWhich.Size = new Size(41, 15);
      lbWhich.TabIndex = 13;
      lbWhich.Text = "Which";
      // 
      // cbItemLookup
      // 
      cbItemLookup.FormattingEnabled = true;
      cbItemLookup.Location = new Point(120, 177);
      cbItemLookup.Name = "cbItemLookup";
      cbItemLookup.Size = new Size(238, 23);
      cbItemLookup.TabIndex = 12;
      cbItemLookup.SelectedIndexChanged += cbItemLookup_SelectedIndexChanged;
      // 
      // cbDataType
      // 
      cbDataType.FormattingEnabled = true;
      cbDataType.Location = new Point(120, 144);
      cbDataType.Name = "cbDataType";
      cbDataType.Size = new Size(238, 23);
      cbDataType.TabIndex = 11;
      cbDataType.SelectedIndexChanged += cbDataType_SelectedIndexChanged;
      // 
      // lbItemType
      // 
      lbItemType.AutoSize = true;
      lbItemType.Location = new Point(61, 147);
      lbItemType.Name = "lbItemType";
      lbItemType.Size = new Size(35, 15);
      lbItemType.TabIndex = 10;
      lbItemType.Text = "Type:";
      // 
      // label2
      // 
      label2.AutoSize = true;
      label2.Location = new Point(58, 117);
      label2.Name = "label2";
      label2.Size = new Size(86, 15);
      label2.TabIndex = 14;
      label2.Text = "Reference Item";
      // 
      // lbWhichId
      // 
      lbWhichId.AutoSize = true;
      lbWhichId.Location = new Point(391, 177);
      lbWhichId.Name = "lbWhichId";
      lbWhichId.Size = new Size(41, 15);
      lbWhichId.TabIndex = 15;
      lbWhichId.Text = "Which";
      // 
      // btnOk
      // 
      btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      btnOk.DialogResult = DialogResult.OK;
      btnOk.Location = new Point(272, 276);
      btnOk.Margin = new Padding(3, 4, 3, 4);
      btnOk.Name = "btnOk";
      btnOk.Size = new Size(86, 29);
      btnOk.TabIndex = 17;
      btnOk.Text = "Create";
      btnOk.UseVisualStyleBackColor = true;
      btnOk.Click += btnOk_Click;
      // 
      // btnCancel
      // 
      btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
      btnCancel.DialogResult = DialogResult.Cancel;
      btnCancel.Location = new Point(391, 276);
      btnCancel.Margin = new Padding(3, 4, 3, 4);
      btnCancel.Name = "btnCancel";
      btnCancel.Size = new Size(86, 29);
      btnCancel.TabIndex = 16;
      btnCancel.Text = "Cancel";
      btnCancel.UseVisualStyleBackColor = true;
      // 
      // edQuestion
      // 
      edQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      edQuestion.BorderStyle = BorderStyle.FixedSingle;
      edQuestion.Location = new Point(119, 79);
      edQuestion.Multiline = true;
      edQuestion.Name = "edQuestion";
      edQuestion.Size = new Size(464, 89);
      edQuestion.TabIndex = 18;
      // 
      // cbQuestionRequired
      // 
      cbQuestionRequired.AutoSize = true;
      cbQuestionRequired.Location = new Point(120, 206);
      cbQuestionRequired.Name = "cbQuestionRequired";
      cbQuestionRequired.Size = new Size(129, 19);
      cbQuestionRequired.TabIndex = 19;
      cbQuestionRequired.Text = "Question Required?";
      cbQuestionRequired.UseVisualStyleBackColor = true;
      // 
      // GetNewSurveyItemDetailsDialog
      // 
      AutoScaleDimensions = new SizeF(7F, 15F);
      AutoScaleMode = AutoScaleMode.Font;
      ClientSize = new Size(609, 328);
      Controls.Add(cbQuestionRequired);
      Controls.Add(btnOk);
      Controls.Add(btnCancel);
      Controls.Add(lbWhichId);
      Controls.Add(label2);
      Controls.Add(lbWhich);
      Controls.Add(cbItemLookup);
      Controls.Add(cbDataType);
      Controls.Add(lbItemType);
      Controls.Add(label1);
      Controls.Add(edVersion);
      Controls.Add(lbNewItemName);
      Controls.Add(edName);
      Controls.Add(edQuestion);
      Name = "GetNewSurveyItemDetailsDialog";
      StartPosition = FormStartPosition.CenterParent;
      Text = "GetNewArchiveItemDetailsDeialog";
      Shown += GetNewArchiveItemDetailsDeialog_Shown;
      ResumeLayout(false);
      PerformLayout();
    }

    #endregion

    private Label lbNewItemName;
    private TextBox edName;
    private Label label1;
    private TextBox edVersion;
    private Label lbWhich;
    private ComboBox cbItemLookup;
    private ComboBox cbDataType;
    private Label lbItemType;
    private Label label2;
    private Label lbWhichId;
    private Button btnOk;
    private Button btnCancel;
    private TextBox edQuestion;
    private CheckBox cbQuestionRequired;
  }
}