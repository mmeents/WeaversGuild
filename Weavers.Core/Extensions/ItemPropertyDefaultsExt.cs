using Weavers.Core.Entities;
using Weavers.Core.Enums;
using Weavers.Core.Constants;

namespace Weavers.Core.Extensions {
  public static class ItemPropertyDefaultsExt {

    public static Dictionary<WeItemType, List<ItemPropertyDefault>> DefaultProps = new() {

      #region Org Defaults       
      {
        WeItemType.OrganizationModel, new List<ItemPropertyDefault>(){
          new() {Rank = 3, Key = Cx.ItCharter, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 2, Key = Cx.ItRootFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Folder },
          new() {Rank = 1, Key = Cx.ItRetentionDays, DefaultValue = "3", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer }

        }
      },
      #region Harness defaults.
      {
        WeItemType.HarnessAppModel, new List<ItemPropertyDefault>(){
          new() {Rank = 3, Key = Cx.ItMachineName, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
      { WeItemType.HarnessAppSessionModel, new List<ItemPropertyDefault>(){
          new() {Rank = 1, Key = Cx.ItProcessId, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
          new() {Rank = 2, Key = Cx.ItProviderType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 3, Key = Cx.ItMachineName, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 4, Key = Cx.ItUserName, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
      { WeItemType.HarnessGatewaysModel, new List<ItemPropertyDefault>(){
          new() {Rank = 3, Key = Cx.ItHasLmStudioPresence, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 2, Key = Cx.ItHasClaudePresence, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 1, Key = Cx.ItHasComfyPresence, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 4, Key = Cx.ItHasGrokPresence, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean }
        }
      },      
      {
        WeItemType.PresenceLmStudioGatewayModel, new List<ItemPropertyDefault>(){
          new() {Rank = 4, Key = Cx.ItReSync, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 3, Key = Cx.ItUrlBase, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 2, Key = Cx.ItApiToken, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Password },
        }
      },
      {
        WeItemType.PresModelLmStudioModel, new List<ItemPropertyDefault>(){
          new() {Rank = 10, Key = Cx.ItModelKey, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 9, Key = Cx.ItModelName, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 8, Key = Cx.ItContextLength, DefaultValue = "100000", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
          new() {Rank = 7, Key = Cx.ItModelDetails, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
        }
      },
  //    {  // no properties yet.
  //      WeItemType.PresenceClaudeGatewayModel, new List<ItemPropertyDefault>(){}
  //    },
      {
        WeItemType.PresModelClaudeModel, new List<ItemPropertyDefault>(){
          new() {Rank = 1, Key = Cx.ItModelKey, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 2, Key = Cx.ItSkipPermissions, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
        }
      },
      {  // no properties yet.
        WeItemType.PresenceGrokGatewayModel, new List<ItemPropertyDefault>(){
          new() {Rank = 4, Key = Cx.ItReSync, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
        }
      },
      {
        WeItemType.PresModelGrokModel, new List<ItemPropertyDefault>(){
          new() {Rank = 1, Key = Cx.ItModelKey, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },          
        }
      },

      #endregion
      #region Credentials Vault
      { WeItemType.GitHubCredentialModel, new List<ItemPropertyDefault>(){
          new() {Rank = 10, Key = Cx.ItGithubUser, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 9, Key = Cx.ItGithubPAT, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Password },
          new() {Rank = 8, Key = Cx.ItExpires, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Date, EditorTypeId=(int)WeEditorType.Date},
          new() {Rank = 7, Key = Cx.ItGuildNotes, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
        }
      },
      #endregion
      #region Workgroups start
      { WeItemType.DigitalOperatorPoolModel, new List<ItemPropertyDefault>(){
          new() {Rank = 1, Key = Cx.ItRelativeFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.RelativeFolder }
        }
      },
      {
        WeItemType.DigitalOperatorModel,  // roll named taskable digital worker. could be a LM or a agent with tools.
        new List<ItemPropertyDefault>(){
          new() {Rank = 8, Key = Cx.ItPresence, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.PresModelLmStudioModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 7, Key = Cx.ItSystemPrompt, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 1, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName }
        }
      },
      { WeItemType.OrgDeskRolesModel, new List<ItemPropertyDefault>(){
          new() {Rank = 1, Key = Cx.ItRelativeFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.RelativeFolder }
        }
      },
      {
        WeItemType.DeskRoleModel,  // roll named models that serve as model for templates moving here from static role model to dynamic. 
        new List<ItemPropertyDefault>(){
          new() {Rank = 10, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName },
          new() {Rank = 8, Key = Cx.ItRoleCommands, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, ReferenceItemTypeId=(int)WeItemType.LoomMcpCommands, EditorTypeId=(int)WeEditorType.CmdPickerEditor },
          new() {Rank = 7, Key = Cx.ItDeskPreAsserts, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, ReferenceItemTypeId=(int)WeItemType.DeskPreAssertCheckTypes, EditorTypeId=(int)WeEditorType.CmdPickerEditor },
        }
      },
      {
        WeItemType.WorkGroupModel,  new List<ItemPropertyDefault>(){
          new() {Rank = 9, Key = Cx.ItFloorStatus, DefaultValue = WeItemType.FloorDisabled.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.FloorStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 7, Key = Cx.ItRelativeFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.RelativeFolder },
          new() {Rank = 5, Key = Cx.ItNotes, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
        }
      },
       {
        WeItemType.DeskLogModel,  new List<ItemPropertyDefault>(){
          new() {Rank = 11, Key = Cx.ItEnabled, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 9, Key = Cx.ItRelativeFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.RelativeFolder },
          new() {Rank = 5, Key = Cx.ItOperator, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.DigitalOperatorModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
        }
      },
      {
        WeItemType.DeskModel,  new List<ItemPropertyDefault>(){
          new() {Rank = 12, Key = Cx.ItDeskRole, DefaultValue = "0",  ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.DeskRoleModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },

          new() {Rank = 11, Key = Cx.ItEnabled, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 10, Key = Cx.ItOperator, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.DigitalOperatorModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },

          new() {Rank = 9, Key = Cx.ItSystemPromptTemplate, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Template },

          new() {Rank = 7, Key = Cx.ItOnSuccessSendTo, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.DeskModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 6, Key = Cx.ItOnFailSendTo, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.DeskModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 5, Key = Cx.ItOnPushbackSendTo, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.DeskModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 4, Key = Cx.ItMaxAttempts, DefaultValue = "3", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
          new() {Rank = 2, Key = Cx.ItCurrentTodo, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.TodoModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 1, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName },
        }
      },
      {
        WeItemType.TodoModel,  new List<ItemPropertyDefault>(){
          new() {Rank = 12, Key = Cx.ItConfirmedReady, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 11, Key = Cx.ItStatus, DefaultValue = ((int)WeItemType.TodoNotStarted).ToString(),  ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.TodoStatuses, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 10, Key = Cx.ItReferenceItem, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Reference },
          new() {Rank = 9, Key = Cx.ItUserPromptTemplate, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Template },
          new() {Rank = 8, Key = Cx.ItFromTodo, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.TodoModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 7, Key = Cx.ItCloseReason, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 6, Key = Cx.ItTodoDepth, DefaultValue= "1", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
        }
      },
      {
        WeItemType.TodoAttemptModel,  new List<ItemPropertyDefault>(){
          new() {Rank = 10, Key = Cx.ItStatus, DefaultValue = WeItemType.RunInProgress.AsIntString(),  ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RunStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 9, Key = Cx.ItContinueTodo, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.TodoModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 8, Key = Cx.ItSystemPrompt, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 7, Key = Cx.ItUserPrompt, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 6, Key = Cx.ItResponse, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 5, Key = Cx.ItOperator, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.DigitalOperatorModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
        }
      },
      #endregion
      #region Org Docs Defaults
      {
        WeItemType.OrgFolderModel,  new List<ItemPropertyDefault>(){
          new() {Rank = 1, Key = Cx.ItRelativeFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.RelativeFolder }
        }
      },
      {
        WeItemType.OrgFileModel,  new List<ItemPropertyDefault>(){
          new() {Rank = 1, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName }
        }
      },
      #endregion
      #endregion
      #region Rss Feed Defaults
      {
        WeItemType.RssFolderModel, new List<ItemPropertyDefault>(){
          new() {Rank = 10, Key = Cx.ItRelativeFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.RelativeFolder },
          new() {Rank = 2, Key = Cx.ItGuildNotes, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
        }

      },
      {
        WeItemType.RssChannelModel, new List<ItemPropertyDefault>(){
          new() {Rank = 10, Key = Cx.ItRelativeFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.RelativeFolder },
          new() {Rank = 5, Key = Cx.ItChannelUrl, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 3, Key = Cx.ItResyncChannel, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 2, Key = Cx.ItGuildNotes, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
        }
      },
      {
        WeItemType.RssItemModel, new List<ItemPropertyDefault>(){
          new() {Rank = 10, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName },          
          new() {Rank = 8, Key = Cx.ItHasUrl, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 7, Key = Cx.ItResolveState, DefaultValue = $"{(int)WeItemType.LinkNotResolved}", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.LinkResolutionTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 5, Key = Cx.ItResolveLink, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 3, Key = Cx.ItExtractLink, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 2, Key = Cx.ItGuildNotes, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 1, Key = Cx.ItMaxLinks, DefaultValue = "20", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer }
        }
      },
      {
        WeItemType.RssLinkedHtmlModel, new List<ItemPropertyDefault>(){
          new() {Rank = 10, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName },
          new() {Rank = 8, Key = Cx.ItHasUrl, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 7, Key = Cx.ItResolveState, DefaultValue = $"{(int)WeItemType.LinkNotResolved}", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.LinkResolutionTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 5, Key = Cx.ItMediaType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 2, Key = Cx.ItGuildNotes, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 1, Key = Cx.ItMaxLinks, DefaultValue = "20", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer }
        }
      },
      #endregion
      #region Game Defaults
      {
        WeItemType.GameRoomModel,
        new List<ItemPropertyDefault>(){
            new() {Rank = 2, Key = Cx.ItRelativeFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Folder }            
        }
      },
      { 
        WeItemType.ChessGameModel, new List<ItemPropertyDefault>() {
          new() {Rank = 20, Key = Cx.ItWhiteDesk, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.DeskModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 19, Key = Cx.ItBlackDesk, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.DeskModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 18, Key = Cx.ItGameStatus, DefaultValue = $"{(int)WeItemType.GameNotStarted}", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.GameStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor, IsReadOnly=true},
          new() {Rank = 17, Key = Cx.ItGameResult, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 15, Key = Cx.ItSideToMove, DefaultValue = $"{(int)WeItemType.PlayerWhite}", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.GameTwoPlayerToggle, EditorTypeId=(int)WeEditorType.LookupTypeEditor, IsReadOnly=true},
        }
      },
      #endregion
      #region Pattern makers
      // PatternModel, PatternDimensionModel, PatterOptionModel, PatternDrawModel
      { WeItemType.PatternModel, new List<ItemPropertyDefault>() { } },
      { WeItemType.PatternDimensionModel, new List<ItemPropertyDefault>() { } },
      { WeItemType.PatternOptionModel, new List<ItemPropertyDefault>() {        
          new() {Rank = 3, Key = Cx.ItIssuedCount, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },        
        }
      },
      { WeItemType.PatternDrawModel, new List<ItemPropertyDefault>() {
       // note idea is when draw is created, d rows like below are created for each dimension d and 1 option. 
       // new() {Rank = d.Rank, Key = d.Name,  DefaultValue = $"{PatternOption.Id}", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.PatternOptionModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          
          new() {Rank = 700003, Key = Cx.ItTodoItem,  DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.TodoModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 700005, Key = Cx.ItAddedBy, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 700007, Key = Cx.ItDrawStatus,  DefaultValue = WeItemType.DrawIssued.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.DrawStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 700008, Key = Cx.ItReplacedBy, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.PatternDrawModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 700009, Key = Cx.ItProduced, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Reference },          
        }
      },

      #endregion
      
      #region FileSystem Defaults
      {
        WeItemType.ProjectFolderModel,
        new List<ItemPropertyDefault>(){
            new() {Rank = 2, Key = Cx.ItRelativeFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Folder }            
        }
      },
      { WeItemType.ProjectDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      { WeItemType.DocRating, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItVote, DefaultValue = WeItemType.RatingNo.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.Ratings, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      {
        WeItemType.RelativeFolderModel,
        new List<ItemPropertyDefault>(){
            new() {Rank = 1, Key = Cx.ItRelativeFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.RelativeFolder }
        }
      },
      { WeItemType.RelativeFolderDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      { WeItemType.GithubRepoModel, new List<ItemPropertyDefault>() {
          new() {Rank = 20, Key = Cx.ItRelativeFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.RelativeFolder },
          new() {Rank = 19, Key = Cx.ItGithubCreds, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.GitHubCredentialModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 18, Key = Cx.ItRepoUrl, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 17, Key = Cx.ItRemoteName, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 16, Key = Cx.ItCurrentBranch, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.GithubRepoBranchModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 15, Key = Cx.ItLastCommitSha, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 14, Key = Cx.ItLastStatusChk, DefaultValue = "", ValueDataTypeId=(int)WeDataType.DateTime, EditorTypeId=(int)WeEditorType.Date },
          new() {Rank = 13, Key = Cx.ItIsDirty, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 12, Key = Cx.ItModifiedCount, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },          
          new() {Rank = 10, Key = Cx.ItUntrackedFiles, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer }
        }
      },
      { 
        WeItemType.GithubRepoBranchModel, new List<ItemPropertyDefault>() {
          new() {Rank = 20, Key = Cx.ItBranchName, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 19, Key = Cx.ItFriendlyName, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 17, Key = Cx.ItIsRemote, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 16, Key = Cx.ItTrackedBranchName, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 15, Key = Cx.ItLastCommitSha, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 14, Key = Cx.ItLastCommitDate, DefaultValue = "", ValueDataTypeId=(int)WeDataType.DateTime, EditorTypeId=(int)WeEditorType.Date },
          new() {Rank = 13, Key = Cx.ItLastCommitMessage, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 12, Key = Cx.ItLastCommitAuthor, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String }          
        }
      },
      {   WeItemType.GitFolderModel, new List<ItemPropertyDefault>() {
          new() {Rank = 20, Key = Cx.ItRelativeFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Folder },
          new() {Rank = 17, Key = Cx.ItGitPath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 15, Key = Cx.ItEntrySha, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 9, Key = Cx.ItRepoItemId, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.GithubRepoModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
        }
      },
      { WeItemType.GitFileModel, new List<ItemPropertyDefault>() {
          new() {Rank = 20, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName },
          new() {Rank = 20, Key = Cx.ItGitPath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName },
          new() {Rank = 18, Key = Cx.ItFileExt, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 15, Key = Cx.ItEntrySha, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 13, Key = Cx.ItFileSize, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Long, EditorTypeId=(int)WeEditorType.Integer },
          new() {Rank = 11, Key = Cx.ItIsBinary, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 9, Key = Cx.ItRepoItemId, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.GithubRepoModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 7, Key = Cx.ItParsedOn, DefaultValue = "", ValueDataTypeId=(int)WeDataType.DateTime, EditorTypeId=(int)WeEditorType.Date }
        }
      },          
      {
        WeItemType.FileMdModel,
        new List<ItemPropertyDefault>(){
            new() {Rank = 2, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName },
            new() {Rank = 1, Key = Cx.ItFileExt, DefaultValue = ".md", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String }
        }
      },
      { WeItemType.FileMdDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      {
        WeItemType.FileHtmlModel,
        new List<ItemPropertyDefault>(){
            new() {Rank = 2, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName },
            new() {Rank = 1, Key = Cx.ItFileExt, DefaultValue = ".html", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String }
        }
      },
      { WeItemType.FileHtmlDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      {
        WeItemType.FileConfigModel,
        new List<ItemPropertyDefault>(){
            new() {Rank = 2, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName },
            new() {Rank = 1, Key = Cx.ItFileExt, DefaultValue = ".json", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String }
        }
      },
      { WeItemType.FileConfigDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      #endregion
      #region AssetArchive    

      { WeItemType.AssetArchiveModel, new List<ItemPropertyDefault>() {        
        new() { Rank = 6, Key = Cx.ItServiceHost, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.HarnessAppModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
        new() { Rank = 8, Key = Cx.ItVolumeName, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        new() { Rank = 10, Key = Cx.ItRootFolder, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Folder },
        new() { Rank = 12, Key = Cx.ItArchiveKind, DefaultValue = WeItemType.AkArchive.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ArchiveKinds, EditorTypeId=(int)WeEditorType.LookupTypeEditor },        
        new() { Rank = 14, Key = Cx.ItAvailable, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
        new() { Rank = 16, Key = Cx.ItArchivePlan, DefaultValue = WeItemType.AsmMirror.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ArchiveStorageModels, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
        }
      },

    // policy is direction to move files off one asset archive into another identified by TargetArchive property.
    // plan to exclude young assets till reach Min age before offload when AssetArchive Kind is ICloudSync, Host Target Size Max is target size for archive, offload when in excess of it. (offload is relocate to target AA) 
      { WeItemType.OffloadPolicyModel, new List<ItemPropertyDefault>() {
          new() { Rank = 8, Key = Cx.ItTargetArchive, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.AssetArchiveModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank = 10, Key = Cx.ItMinAgeDays, DefaultValue = "90", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
          new() { Rank = 12, Key = Cx.ItBitBudget, DefaultValue = "100GB", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },

    // policy is direction to replicate an archive from parent into the target archive identified by ReplicatedArchive property. 
    // Plan to replicate assets across machines for redundancy. one policy per parent archive, target archive must be different from parent.
      { WeItemType.ReplicaPolicyModel, new List<ItemPropertyDefault>() {
          new() { Rank = 8, Key = Cx.ItReplicaArchive, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.AssetArchiveModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },    
    
      #endregion
      #region Comfy Service

      { WeItemType.ComfyServiceModel, new List<ItemPropertyDefault>() {
        new() {Rank = 3, Key = Cx.ItUrlBase, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        new() {Rank = 5, Key = Cx.ItServiceInput, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Folder },
        new() {Rank = 7, Key = Cx.ItServiceOutput, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Folder },
        new() {Rank = 9, Key = Cx.ItFloorStatus, DefaultValue = WeItemType.FloorDisabled.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.FloorStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
      } },
      //{ WeItemType.ComfyWorkflowFolderModel, new List<ItemPropertyDefault>() { } },
      { WeItemType.ComfyWorkflowTemplate, new List<ItemPropertyDefault>() {
        new() {Rank = 8, Key = Cx.ItTimeoutSec, DefaultValue = "300", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
        new() {Rank = 11, Key = Cx.ItEnabled, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
      } },
      { WeItemType.ComfyWfParamModel, new List<ItemPropertyDefault>() {
        new() {Rank = 6, Key = Cx.ItPropValue, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
        new() {Rank = 8, Key = Cx.ItSectionKey, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        new() {Rank = 9, Key = Cx.ItObjectKey, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        new() {Rank = 10, Key = Cx.ItPropKey, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        new() {Rank = 11, Key = Cx.ItOverrideType, DefaultValue = WeItemType.CtOverrideString.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ComfyTargetOverrideTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
      } },

     // { WeItemType.ComfyOperationsModel, new List<ItemPropertyDefault>() { } },
      { WeItemType.ComfyOpTodoModel, new List<ItemPropertyDefault>() {
          new() {Rank = 8, Key = Cx.ItTimeoutSec, DefaultValue = "300", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
          new() {Rank = 10, Key = Cx.ItConfirmedReady, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 11, Key = Cx.ItStatus, DefaultValue = ((int)WeItemType.TodoNotStarted).ToString(),  ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.TodoStatuses, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 12, Key = Cx.ItWfTemplate, DefaultValue = "",  ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ComfyWorkflowTemplate, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
      } },
      { WeItemType.ComfyOpParamModel, new List<ItemPropertyDefault>() {
        new() {Rank = 6, Key = Cx.ItPropValue, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
        new() {Rank = 8, Key = Cx.ItSectionKey, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        new() {Rank = 9, Key = Cx.ItObjectKey, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        new() {Rank = 10, Key = Cx.ItPropKey, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        new() {Rank = 11, Key = Cx.ItOverrideType, DefaultValue = WeItemType.CtOverrideString.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ComfyTargetOverrideTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },       
      } },
      { WeItemType.ComfyOpTodoAttemptModel, new List<ItemPropertyDefault>() {
        new() {Rank = 10, Key = Cx.ItStatus, DefaultValue = WeItemType.RunInProgress.AsIntString(),  ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RunStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
        new() {Rank = 6, Key = Cx.ItResponse, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },        
      } },
      { WeItemType.ComfyMediaFileModel, new List<ItemPropertyDefault>() {
        new() {Rank = 1, Key = Cx.ItExportOnWrite, DefaultValue="0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
        new() {Rank = 2, Key = Cx.ItPublishedUrl, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Url },
        new() {Rank = 9, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName },
        new() {Rank = 8, Key = Cx.ItMediaType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        new() {Rank = 11, Key = Cx.ItFromAttempt, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ComfyOpTodoAttemptModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
        new() {Rank = 11, Key = Cx.ItFromTodo, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ComfyOpTodoModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        
      } },
      #endregion
      #region Storytime Defaults

      { WeItemType.RealmModel, new List<ItemPropertyDefault>() {
          new() {Rank = 3, Key = Cx.ItExportOnWrite, DefaultValue="0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 11, Key = Cx.ItTone, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 8, Key = Cx.ItCoverImgPrompt, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo }
        }
      },
      { WeItemType.StoryModel, new List<ItemPropertyDefault>() {
          new() {Rank = 10, Key = Cx.ItTargetSceneCount, DefaultValue = "5", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
          new() {Rank = 9, Key = Cx.ItStoryStatus, DefaultValue = WeItemType.StoryProposed.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.StoryStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 8, Key = Cx.ItPovDefault, DefaultValue = WeItemType.PovUndefined.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.PovTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 5, Key = Cx.ItAddedBy, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
      { WeItemType.SceneModel, new List<ItemPropertyDefault>() {          
          new() {Rank = 10, Key = Cx.ItSceneStatus, DefaultValue = WeItemType.ScenePlanned.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.SceneStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 9, Key = Cx.ItEntryState, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 8, Key = Cx.ItExitState, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 7, Key = Cx.ItPov, DefaultValue = WeItemType.PovUndefined.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.PovTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 5, Key = Cx.ItBeatsRequested, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 3, Key = Cx.ItAddedBy, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
      { WeItemType.BeatModel, new List<ItemPropertyDefault>() {
          new() {Rank = 10, Key = Cx.ItCallSheetRequested, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 5, Key = Cx.ItAddedBy, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
      { WeItemType.CallSheetModel, new List<ItemPropertyDefault>() {      
          new() {Rank = 5, Key = Cx.ItAddedBy, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
      { WeItemType.ActorPerformanceModel, new List<ItemPropertyDefault>() {
          new() {Rank = 15, Key = Cx.ItCharacter, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.CharacterModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },          
          new() {Rank = 10, Key = Cx.ItInstructions, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 8, Key = Cx.ItRank, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
          new() {Rank = 5, Key = Cx.ItAddedBy, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
      { WeItemType.ObservationModel, new List<ItemPropertyDefault>() {
          new() {Rank = 5, Key = Cx.ItAddedBy, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
      { WeItemType.StoryRollupModel, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItExportOnWrite, DefaultValue="0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 10, Key = Cx.ItRealm, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 9, Key = Cx.ItCredits, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() {Rank = 5, Key = Cx.ItAddedBy, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 3, Key = Cx.ItCoverImgPrompt, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo }
        }
      },
      { WeItemType.MusicAlbumModel, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItExportOnWrite, DefaultValue="0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 9, Key = Cx.ItCredits, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
        }
      },
      { WeItemType.AlbumTrackModel, new List<ItemPropertyDefault>() {
          new() {Rank = 9, Key = Cx.ItCredits, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },          
        }
      },
      { WeItemType.LinkedOnModel, new List<ItemPropertyDefault>() {                    
          new() {Rank = 1, Key = Cx.ItPublishedUrl, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Url },
          new() {Rank = 2, Key = Cx.ItLinkIconUrl, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Url },
          new() {Rank = 3, Key = Cx.ItLinkAsEmbed, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo }
        }
      },

      #endregion
      #region CSharp Library Defaults

      { WeItemType.SolutionModel,
        new List<ItemPropertyDefault>(){
            new() {Rank = 3, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName },
            new() {Rank = 2, Key = Cx.ItFileExt, DefaultValue = ".sln", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Hidden },
            new() {Rank = 1, Key = Cx.ItSolutionGuid, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String }
        }
      },
      { WeItemType.SolutionDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      {
        WeItemType.SolutionImportModel,
        new List<ItemPropertyDefault>() {
          new() {Rank = 3, Key = Cx.ItRegisterObject, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.LibraryModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 2, Key = Cx.ItProjectGuid, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String }
        }
      },
      { WeItemType.TestSuiteModel, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.FileName },
          new() {Rank = 2, Key = Cx.ItFilter, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 4, Key = Cx.ItTimeoutSec, DefaultValue = "60", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
        }
      },
      { WeItemType.TestResultModel, new List<ItemPropertyDefault>(){ 
          new() {Rank = 1, Key = Cx.ItCommitSha, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 2, Key = Cx.ItStatus, DefaultValue = WeItemType.TestSuiteInProgress.AsIntString(), ValueDataTypeId=(int)WeDataType.Int,ReferenceItemTypeId=(int)WeItemType.TestSuiteRunStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 3, Key = Cx.ItExitCode, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 4, Key = Cx.ItDuration, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 5, Key = Cx.ItPassedCount, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
          new() {Rank = 6, Key = Cx.ItFailedCount, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
          new() {Rank = 7, Key = Cx.ItSkippedCount, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
      } },
      {
        WeItemType.LibraryModel,
        new List<ItemPropertyDefault>(){
          new() {Rank = 11, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 10, Key = Cx.ItNamespaceRoot, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 9, Key = Cx.ItTargetFramework, DefaultValue = "net9.0", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 8, Key = Cx.ItIsNullable, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 7, Key = Cx.ItImplicitUsing, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean},
          new() {Rank = 6, Key = Cx.ItVersion, DefaultValue = "1.0.0", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 5, Key = Cx.ItAssemblyVersion, DefaultValue = "1.0.0.0", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 4, Key = Cx.ItFileVersion, DefaultValue = "1.0.0.0", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 3, Key = Cx.ItIsTestLibrary, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 2, Key = Cx.ItFileExt, DefaultValue = ".csproj", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Hidden },
        }
      },
      { WeItemType.LibraryDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      {
        WeItemType.LibPackageRefModel, new List<ItemPropertyDefault>() {
          new() {Rank = 6, Key = Cx.ItPackageInclude, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 5, Key = Cx.ItPackageVersion, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 4, Key = Cx.ItPrivateAssets, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 3, Key = Cx.ItIncludeAssets, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
      {
        WeItemType.LibLibraryRefModel, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItLibraryInclude, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.LibraryModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
        }
      },
      {
        WeItemType.DependencyInjectionModel,
        new List<ItemPropertyDefault>(){
          new() {Rank = 7, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 6, Key = Cx.ItFileExt, DefaultValue = ".cs", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Hidden },
          new() {Rank = 5, Key = Cx.ItNamespace, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 4, Key = Cx.ItHasDbContext, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() {Rank = 3, Key = Cx.ItHasMediator, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean }
        }
      },
      { WeItemType.DependencyInjectionDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      {WeItemType.DiImportModel,
        new List<ItemPropertyDefault>() {
          new() {Rank = 3, Key = Cx.ItLifetimeScope, DefaultValue=WeItemType.CSLifetimeScoped.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.CSharpLifetimes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 2, Key = Cx.ItRegisterObject, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 1, Key = Cx.ItRegisterInterface, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean }
        }
      },
      {WeItemType.DbContextModel, new List<ItemPropertyDefault>(){
          new() {Rank = 3, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 2, Key = Cx.ItFileExt, DefaultValue = ".cs", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 1, Key = Cx.ItNamespace, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
      { WeItemType.DbContextDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      {WeItemType.DbContextEntityImportModel, new List<ItemPropertyDefault>() {
          new() {Rank = 2, Key = Cx.ItRegisterObject, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.EntityClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
        }
      },
      { WeItemType.NamespaceModel,
        new List<ItemPropertyDefault>() {
          new() {Rank = 3, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.RelativeFolder },
          new() {Rank = 2, Key = Cx.ItNamespace, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String }
        }
      },
      { WeItemType.NamespaceDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
/*
      { WeItemType.InterfaceModel,
        new List<ItemPropertyDefault>() {          
          new() {Rank = 2, Key = Cx.ItFileExt, DefaultValue = ".cs", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 3, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },          
          new() {Rank = 4, Key = Cx.ItNamespace, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 5, Key = Cx.ItBaseType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int32, ReferenceItemTypeId=(int)WeItemType.CSharpTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
        }
      }, 
     { WeItemType.InterfaceDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },

      { WeItemType.InterfacePropertyModel,
        new List<ItemPropertyDefault>() {
              new() {Rank=1, Key = Cx.ItPropertyDataType, DefaultValue = "64", ValueDataTypeId =(int)WeDataType.Int32, ReferenceItemTypeId =(int)WeItemType.CSharpTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
              new() {Rank=2, Key = Cx.ItIsNullable, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          }
      }, 

      { WeItemType.InterfaceMethodModel,
        new List<ItemPropertyDefault>() {
              new() {Rank=1, Key = Cx.ItReturnDataType, DefaultValue = "64", ValueDataTypeId =(int)WeDataType.Int32, ReferenceItemTypeId =(int)WeItemType.CSharpTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          }
      }, 
      { WeItemType.InterfaceMethodParameterModel,
        new List<ItemPropertyDefault>() {
              new() { Rank=1, Key = Cx.ItParameterDataType, DefaultValue = "64", ValueDataTypeId =(int)WeDataType.Int32, ReferenceItemTypeId =(int)WeItemType.CSharpTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
              new() { Rank=2, Key = Cx.ItIsNullable, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean }
          }
      },  */

      #endregion
      #region Class Defaults
      { WeItemType.RecordModel,
        new List<ItemPropertyDefault>() {
          new() { Rank = 17, Key = Cx.ItAccessModifier, DefaultValue = WeItemType.WePublic.AsIntString(), ValueDataTypeId=(int)WeDataType.Int,  ReferenceItemTypeId =(int) WeItemType.AccessibilityLookups, EditorTypeId =(int) WeEditorType.LookupTypeEditor},
          new() { Rank = 16, Key = Cx.ItFileExt, DefaultValue = ".cs", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 15, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 14, Key = Cx.ItNamespace, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 13, Key = Cx.ItBaseType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.CSharpTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank = 12, Key = Cx.ItInterface, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      { WeItemType.RecordDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      { WeItemType.StructModel,
        new List<ItemPropertyDefault>() {
          new() { Rank = 17, Key = Cx.ItAccessModifier, DefaultValue = WeItemType.WePublic.AsIntString(), ValueDataTypeId=(int)WeDataType.Int,  ReferenceItemTypeId =(int) WeItemType.AccessibilityLookups, EditorTypeId =(int) WeEditorType.LookupTypeEditor},
          new() { Rank = 16, Key = Cx.ItFileExt, DefaultValue = ".cs", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 15, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 14, Key = Cx.ItNamespace, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 13, Key = Cx.ItBaseType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.CSharpTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank = 12, Key = Cx.ItGenerateInterface, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
        }
      },
      { WeItemType.StructDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      { WeItemType.ClassModel,
        new List<ItemPropertyDefault>()  {
          new() { Rank = 19, Key = Cx.ItTestClassAttribute, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId =(int) WeEditorType.Boolean},
          new() { Rank = 18, Key = Cx.ItAccessModifier, DefaultValue = WeItemType.WePublic.AsIntString(), ValueDataTypeId=(int)WeDataType.Int,  ReferenceItemTypeId =(int) WeItemType.AccessibilityLookups, EditorTypeId =(int) WeEditorType.LookupTypeEditor},
          new() { Rank = 17, Key = Cx.ItFileExt, DefaultValue = ".cs", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Hidden },
          new() { Rank = 16, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 15, Key = Cx.ItNamespace, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 14, Key = Cx.ItBaseType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank = 13, Key = Cx.ItGenerateInterface, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() { Rank = 12, Key = Cx.ItRegisterDi, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() { Rank = 11, Key = Cx.ItIsStatic, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean  },
          }
      },
      { WeItemType.ClassDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      { WeItemType.ClassImportModel,
        new List<ItemPropertyDefault>() {
          new() {Rank = 4, Key = Cx.ItImportObject, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 3, Key = Cx.ItImportUseInterface, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean }
        }
      },
      { WeItemType.ClassPropertyModel,
        new List<ItemPropertyDefault>() {
          new() { Rank=5, Key = Cx.ItPropertyDataType, DefaultValue = WeItemType.CSharpIntType.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.CSharpTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=4, Key = Cx.ItPropertyClassType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=3, Key = Cx.ItIsNullable, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() { Rank=2, Key = Cx.ItHasSetter, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
        }
      },
      { WeItemType.ClassPropertyDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      { WeItemType.ClassMethodModel,
        new List<ItemPropertyDefault>() {
          new() { Rank=19, Key = Cx.ItTestMethodAttribute, DefaultValue = WeItemType.NoTestAttribute.AsIntString(), ValueDataTypeId=(int)WeDataType.Int,  ReferenceItemTypeId =(int) WeItemType.TestMethodTypes, EditorTypeId =(int) WeEditorType.LookupTypeEditor},
          new() { Rank=18, Key = Cx.ItAccessModifier, DefaultValue = WeItemType.WePublic.AsIntString(), ValueDataTypeId=(int)WeDataType.Int,  ReferenceItemTypeId =(int) WeItemType.AccessibilityLookups, EditorTypeId =(int) WeEditorType.LookupTypeEditor},
          new() { Rank=17, Key = Cx.ItReturnDataType, DefaultValue = WeItemType.CSharpIntType.AsIntString(), ValueDataTypeId =(int)WeDataType.Int, ReferenceItemTypeId =(int)WeItemType.CSharpTypes, EditorTypeId =(int)WeEditorType.LookupTypeEditor },
          new() { Rank=16, Key = Cx.ItReturnClassType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=15, Key = Cx.ItReturnNullable, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() { Rank=14, Key = Cx.ItIsAsync, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean  },
          new() { Rank=13, Key = Cx.ItIsVirtual, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean  },
          new() { Rank=12, Key = Cx.ItIsStatic, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean  },
          new() { Rank=11, Key = Cx.ItIsAbstract, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean  },
          new() { Rank=10, Key = Cx.ItIsSealed, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean  },
        }
      },
      { WeItemType.ClassMethodDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      { WeItemType.ClassMethodParameterModel,
          new List<ItemPropertyDefault>() {
              new() { Rank=5, Key = Cx.ItParameterDataType, DefaultValue = WeItemType.CSharpIntType.AsIntString(), ValueDataTypeId =(int) WeDataType.Int, ReferenceItemTypeId =(int) WeItemType.CSharpTypes, EditorTypeId =(int) WeEditorType.LookupTypeEditor },
              new() { Rank=4, Key = Cx.ItParameterClassType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
              new() { Rank=3, Key = Cx.ItIsNullable, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
              new() { Rank=2, Key = Cx.ItUseThis, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          }
      },
      { WeItemType.ClassMethodParameterDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      #endregion
      #region Entity Defaults
      { WeItemType.EntityClassModel,
        new List<ItemPropertyDefault>()  {
          new() { Rank = 17, Key = Cx.ItFileExt, DefaultValue = ".cs", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Hidden },
          new() { Rank = 16, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 15, Key = Cx.ItNamespace, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 14, Key = Cx.ItDbSchema, DefaultValue = "dbo", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 13, Key = Cx.ItDbTableName, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
      { WeItemType.EntityClassDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      { WeItemType.EntityClassImportModel, new List<ItemPropertyDefault>() {
          new() {Rank = 4, Key = Cx.ItImportObject, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 3, Key = Cx.ItImportUseInterface, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean }
        }
      },
      { WeItemType.EntityPropertyModel, new List<ItemPropertyDefault>() {
          new() { Rank=8, Key = Cx.ItPropertyDataType, DefaultValue = WeItemType.CSharpIntType.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.CSharpTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=7, Key = Cx.ItIsNullable, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() { Rank=6, Key = Cx.ItHasSetter, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() { Rank=5, Key = Cx.ItHasNavigation, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() { Rank=4, Key = Cx.ItIsPrimaryKey, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() { Rank=3, Key = Cx.ItMaxSize, DefaultValue = "-1", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
        }
      },
      { WeItemType.EntityPropertyDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      { WeItemType.EntityNavigationModel, new List<ItemPropertyDefault>() {
          new() { Rank=6, Key = Cx.ItPropertyClassType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.EntityClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=5, Key = Cx.ItHasNavigation, DefaultValue = WeItemType.NavHasOneToMany.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.NavigationTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=4, Key = Cx.ItDeleteBehavior, DefaultValue = WeItemType.EntityDeleteCascade.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.EntityDeleteBehaviors, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=3, Key = Cx.ItIsNullable, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean }
        }
      },
      { WeItemType.EntityNavigationDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      {
        WeItemType.EntityInboundNavigationModel, new List<ItemPropertyDefault>() {
          new() { Rank=7, Key = Cx.ItPropertyClassType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.EntityClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=6, Key = Cx.ItForeignKey, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.EntityPropertyModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=5, Key = Cx.ItHasNavigation, DefaultValue = WeItemType.NavHasManyToOne.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.NavigationTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=4, Key = Cx.ItIsNullable, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() { Rank=3, Key = Cx.ItInverseNavigation, DefaultValue="", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
      { WeItemType.EntityInboundNavigationDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      #endregion
      #region Handler Defaults
      { WeItemType.HandlerModel,
        new List<ItemPropertyDefault>()  {
          new() { Rank = 16, Key = Cx.ItFileExt, DefaultValue = ".cs", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Hidden },
          new() { Rank = 15, Key = Cx.ItFilePath, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 14, Key = Cx.ItNamespace, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
        }
      },
       { WeItemType.HandlerResponseModel,
        new List<ItemPropertyDefault>() {
          new() { Rank=3, Key = Cx.ItPropertyDataType, DefaultValue = WeItemType.CSharpIntType.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.CSharpTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=2, Key = Cx.ItPropertyClassType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
        }
      },
      { WeItemType.HandlerCommandModel,
        new List<ItemPropertyDefault>() {
          new() { Rank=3, Key = Cx.ItPropertyDataType, DefaultValue = WeItemType.CSharpIntType.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.CSharpTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=2, Key = Cx.ItPropertyClassType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
        }
      },
      { WeItemType.HandlerClassDocs,
        new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      { WeItemType.HandlerClassImportModel,
        new List<ItemPropertyDefault>() {
          new() {Rank = 4, Key = Cx.ItImportObject, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 3, Key = Cx.ItImportUseInterface, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean }
        }
      },
      { WeItemType.HandlerPropertyModel,
        new List<ItemPropertyDefault>() {
          new() { Rank=5, Key = Cx.ItPropertyDataType, DefaultValue = WeItemType.CSharpIntType.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.CSharpTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=4, Key = Cx.ItPropertyClassType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=3, Key = Cx.ItIsNullable, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          new() { Rank=2, Key = Cx.ItHasSetter, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
        }
      },
       { WeItemType.HandlerMethodModel,
        new List<ItemPropertyDefault>() {
          new() { Rank=19, Key = Cx.ItTestMethodAttribute, DefaultValue = WeItemType.NoTestAttribute.AsIntString(), ValueDataTypeId=(int)WeDataType.Int,  ReferenceItemTypeId =(int) WeItemType.TestMethodTypes, EditorTypeId =(int) WeEditorType.LookupTypeEditor},
          new() { Rank=18, Key = Cx.ItAccessModifier, DefaultValue = WeItemType.WePublic.AsIntString(), ValueDataTypeId=(int)WeDataType.Int,  ReferenceItemTypeId =(int) WeItemType.AccessibilityLookups, EditorTypeId =(int) WeEditorType.LookupTypeEditor},
          new() { Rank=17, Key = Cx.ItReturnDataType, DefaultValue = WeItemType.CSharpIntType.AsIntString(), ValueDataTypeId =(int)WeDataType.Int, ReferenceItemTypeId =(int)WeItemType.CSharpTypes, EditorTypeId =(int)WeEditorType.LookupTypeEditor },
          new() { Rank=16, Key = Cx.ItReturnClassType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank=15, Key = Cx.ItReturnNullable, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean  },
          new() { Rank=14, Key = Cx.ItIsAsync, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean  },
          new() { Rank=13, Key = Cx.ItIsVirtual, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean  },
          new() { Rank=12, Key = Cx.ItIsStatic, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean  },
          new() { Rank=11, Key = Cx.ItIsAbstract, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean  },
          new() { Rank=10, Key = Cx.ItIsSealed, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean  },
        }
      },
      { WeItemType.HandlerMethodDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      { WeItemType.HandlerMethodParameterModel,
          new List<ItemPropertyDefault>() {
              new() { Rank=5, Key = Cx.ItParameterDataType, DefaultValue = WeItemType.CSharpIntType.AsIntString(), ValueDataTypeId =(int) WeDataType.Int, ReferenceItemTypeId =(int) WeItemType.CSharpTypes, EditorTypeId =(int) WeEditorType.LookupTypeEditor },
              new() { Rank=4, Key = Cx.ItParameterClassType, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.ClassModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
              new() { Rank=3, Key = Cx.ItIsNullable, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
              new() { Rank=2, Key = Cx.ItUseThis, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
          }
      },
      { WeItemType.HandlerMethodParameterDocs, new List<ItemPropertyDefault>() {
          new() {Rank = 1, Key = Cx.ItResultingState, DefaultValue = WeItemType.Tie.AsIntString(), ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.RatingStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor }
        }
      },
      #endregion
      #region Survey 
      { WeItemType.SurveyModel, new List<ItemPropertyDefault>()  {
          new() {Rank = 6, Key = Cx.ItVersion, DefaultValue = "1.0", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() {Rank = 8, Key = Cx.ItStatus, DefaultValue = WeItemType.SurveyDraftState.AsIntString(),  ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.SurveyStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() {Rank = 10, Key = Cx.ItReferenceItem, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Reference },
      } },
      { WeItemType.QuestionModel, new List<ItemPropertyDefault>()  {
          new() { Rank = 2, Key = Cx.ItNumber, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 4, Key = Cx.ItQuestion, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() { Rank = 8, Key = Cx.ItType, DefaultValue = WeItemType.QuestionSingleChoice.AsIntString(),  ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.QuestionTypes, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank = 12, Key = Cx.ItRequired, DefaultValue = "1", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
      } },
      { WeItemType.OptionModel, new List<ItemPropertyDefault>()  {
          new() { Rank = 2, Key = Cx.ItCode, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 4, Key = Cx.ItOption, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() { Rank = 6, Key = Cx.ItScore, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Integer },
          new() { Rank = 8, Key = Cx.ItNextQuestion, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.QuestionModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank = 10, Key = Cx.ItEndsSurvey, DefaultValue = "0", ValueDataTypeId=(int)WeDataType.Boolean, EditorTypeId=(int)WeEditorType.Boolean },
      } },
      { WeItemType.SubmissionModel, new List<ItemPropertyDefault>()  {          
          new() { Rank = 2, Key = Cx.ItSurvey, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.SurveyModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
//          new() { Rank = 4, Key = Cx.ItReferenceItem, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, EditorTypeId=(int)WeEditorType.Reference },
          new() { Rank = 6, Key = Cx.ItStatus, DefaultValue = WeItemType.SubmissionInProgress.AsIntString(),  ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.SubmissionStatus, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank = 8, Key = Cx.ItWaitingOn, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.QuestionModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank = 9, Key = Cx.ItTodoItem, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.TodoModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank = 10, Key = Cx.ItAddedBy, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
      } },
      { WeItemType.ResponseModel, new List<ItemPropertyDefault>()  {
          new() { Rank = 2, Key = Cx.ItNumber, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
          new() { Rank = 4, Key = Cx.ItQuestion, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.QuestionModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank = 6, Key = Cx.ItOption, DefaultValue = "", ValueDataTypeId=(int)WeDataType.Int, ReferenceItemTypeId=(int)WeItemType.OptionModel, EditorTypeId=(int)WeEditorType.LookupTypeEditor },
          new() { Rank = 7, Key = Cx.ItResponse, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.Memo },
          new() { Rank = 10, Key = Cx.ItAddedBy, DefaultValue = "", ValueDataTypeId=(int)WeDataType.StrAscii, EditorTypeId=(int)WeEditorType.String },
      } },
      #endregion


    };
  }
}
