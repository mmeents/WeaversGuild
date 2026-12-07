using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheLoomApp.Models;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Survey;

namespace TheLoomApp.Extensions {
  public static class TvSurveyExts {

    public static async Task AddSurvey(this TreeView _tv, IMediator _mediator, string name, string version, int refItemId) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item; 
      if (_selectedNode == null || item == null
          || ((item.ItemTypeId != (int)WeItemType.OrganizationModel)
          && (item.ItemTypeId != (int)WeItemType.ProjectFolderModel)
          && (item.ItemTypeId != (int)WeItemType.OrgFolderModel)
          && (item.ItemTypeId != (int)WeItemType.RelativeFolderModel))
      ) {
        throw new InvalidOperationException("Invalid node selected for adding Survey.  Needs OrganizationModel, ProjectFolderModel, OrgFolderModel, or RelativeFolderModel typed item.");
      }

      var result = await _mediator.Send(new AddSurveyCommand(item.Id, name, version, refItemId));
      if (result == null) { throw new Exception($"Failed to add survey {name}"); }
      await _tv.AddNewItem(result);
    }

    public static async Task AddQuestion(this TreeView _tv, IMediator _mediator, string questionNum, int questionTypeId, string questionText, bool questionRequired) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null
          || (item.ItemTypeId != (int)WeItemType.SurveyModel)
      ) {
        throw new InvalidOperationException("Invalid node selected for adding Question.  Needs SurveyModel typed item.");
      }
      var result = await _mediator.Send(new AddQuestionCommand(item.Id, questionNum, questionTypeId, questionText, questionRequired));
      if (result == null) { throw new Exception($"Failed to add question {questionNum}"); }
      await _tv.AddNewItem(result);
    }

    public static async Task AddOption(this TreeView _tv, IMediator _mediator, string optionCode, string optionText, int score, int nextQuestionId, bool endsSurvey) {
      ItemNode? _selectedNode = _tv.SelectedNode as ItemNode;
      var item = _selectedNode?.Item;
      if (_selectedNode == null || item == null
          || (item.ItemTypeId != (int)WeItemType.QuestionModel)
      ) {
        throw new InvalidOperationException("Invalid node selected for adding Question Option.  Needs QuestionModel typed item.");
      }
      var result = await _mediator.Send(new AddQuestionOptionCommand(item.Id, optionCode, optionText, score, nextQuestionId, endsSurvey));
      if (result == null) { throw new Exception($"Failed to add question option {optionCode}"); }
      await _tv.AddNewItem(result);
    }


  }
}
