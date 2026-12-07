using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;  
using Weavers.Core.Handlers.ItemTypes;
using Weavers.Core.Models;

namespace TheLoomApp {
  public partial class GetNewSurveyItemDetailsDialog : Form {

    private readonly IServiceScopeFactory _serviceScopeFactory;
    private WeItemType _targetTypeToCreate;
    private ConcurrentDictionary<int, int> _lookupMapType = new ConcurrentDictionary<int, int>();
    private ConcurrentDictionary<int, int> _lookupMapValue = new ConcurrentDictionary<int, int>();

    public GetNewSurveyItemDetailsDialog(IServiceScopeFactory serviceScopeFactory, WeItemType targetTypeToCreate) {
      _serviceScopeFactory = serviceScopeFactory;
      _targetTypeToCreate = targetTypeToCreate;
      InitializeComponent();
    }

    private void GetNewArchiveItemDetailsDeialog_Shown(object sender, EventArgs e) {
      lbWhichId.Text = "";

      if (_targetTypeToCreate == WeItemType.SurveyModel) {        
        edQuestion.Visible = false;
        cbQuestionRequired.Visible = false;
        LoadCbData();
      } else if (_targetTypeToCreate == WeItemType.QuestionModel) {
        edVersion.Visible = false;
        lbNewItemName.Text = "Number:";
        lbNewItemName.Left = edName.Left - lbNewItemName.Width - 5;
        label1.Text = "Question:";
        label1.Left = edName.Left - label1.Width - 5;
        edQuestion.Visible = true;
        cbQuestionRequired.Visible = true;
        label2.Visible = false;
        cbDataType.Visible = false;
        cbItemLookup.Visible = true;
        lbItemType.Visible = false;
        lbWhichId.Visible = true;
        lbWhichId.Text = "Type:";
        lbWhich.Visible = true;
        LoadCbItemLookup((int)WeItemType.QuestionTypes);

      } else if (_targetTypeToCreate == WeItemType.OptionModel) {
        
        lbNewItemName.Text = "Option Code:";
        lbNewItemName.Left = edName.Left - lbNewItemName.Width - 5;
        label1.Text = "Option:";
        label1.Left = edName.Left - label1.Width - 5;
        edQuestion.Visible = true;
        cbQuestionRequired.Visible = true;
        cbQuestionRequired.Text = "Ends Survey";
        edVersion.Top = cbQuestionRequired.Top + cbQuestionRequired.Height + 5;
        edVersion.Visible = true;
        lbWhich.Top = edVersion.Top;
        lbWhich.Text = "Scores(int):";
        lbWhich.Left = edVersion.Left - lbWhich.Width - 5;
        lbWhich.Visible = true;

        cbDataType.Visible = false;
        cbItemLookup.Visible = false;
        lbItemType.Visible = false;
        lbWhichId.Visible = false;
        lbWhich.Visible = false;
        label2.Visible = false;
      }
    }

    public string ItemName => edName.Text;
    public string Version => edVersion.Text;
    public int? LookupItemId {
      get {
        var selectedIndex = cbItemLookup.SelectedIndex;
        if (_lookupMapValue.TryGetValue(selectedIndex, out var itemId)) {
          return itemId;
        }
        return null;
      }
    }


    public string QuestionNumber => edName.Text;
    public int QuestionTypeId => LookupItemId ?? (int)WeItemType.QuestionSingleChoice;
    public string QuestionText => edQuestion.Text;
    public bool QuestionRequired => cbQuestionRequired.Checked;

    public string Score => edVersion.Text;
    public bool EndsSurvey => cbQuestionRequired.Checked;


    private bool _isLoading = false;
    private async Task LoadCbData() {
      using var scope = _serviceScopeFactory.CreateScope();
      var _mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var itemTypeId = (int)_targetTypeToCreate;      
      var _typesCache = await _mediator.Send(new GetItemsByItemTypeQuery((int)WeItemType.ActiveItemTypes), CancellationToken.None);
      
      _isLoading = true;
      cbDataType.Items.Clear();
      _lookupMapType.Clear();
      foreach (var item in _typesCache) {
        if (item != null && item.Description != null) {
          var index = cbDataType.Items.Add(item.DisplayText);
          _lookupMapType[index] = item.Value.AsInt();
        }
      }
      _isLoading = false;
      if (cbDataType.Items.Count > 0) {
        cbDataType.SelectedIndex = 0;
      }
    }

    private async void cbDataType_SelectedIndexChanged(object sender, EventArgs e) {
      if (_isLoading) return;
      var index = cbDataType.SelectedIndex;
      var typeId = _lookupMapType[index];
      await LoadCbItemLookup(typeId);
    }

    private async Task LoadCbItemLookup(int selectedDataType) {
      using var scope = _serviceScopeFactory.CreateScope();
      var _mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
      var items = await _mediator.Send(new GetItemsByItemTypeQuery(selectedDataType), CancellationToken.None);
      _isLoading = true;
      cbItemLookup.Items.Clear();
      _lookupMapValue.Clear();
      foreach (var item in items) {
        if (item != null && item.Description != null) {
          var index = cbItemLookup.Items.Add(item.DisplayText);
          _lookupMapValue[index] = item.Value.AsInt();
        }
      }
      if (cbItemLookup.Items.Count > 0) {
        cbItemLookup.SelectedIndex = 0;
      }
      _isLoading = false;
    }

    private void cbItemLookup_SelectedIndexChanged(object sender, EventArgs e) {
      lbWhichId.Text = $"Selected Item Id: {LookupItemId}";
    }

    private void btnOk_Click(object sender, EventArgs e) {

    }
  }
}
