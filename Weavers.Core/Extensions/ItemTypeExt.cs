using Weavers.Core.Constants;
using Weavers.Core.Enums;
using System.Collections.Generic;

namespace Weavers.Core.Extensions {

  public static class WeItemTypeExtensions {
    
    public static int ImageIndex(this WeItemType itemType) {
      return itemType switch {
        WeItemType.OrganizationModel => 20,
        WeItemType.HarnessAppModel => 28,
        WeItemType.HarnessSessionsModel => 13,
        WeItemType.HarnessAppSessionModel => 15,

        WeItemType.HarnessGatewaysModel => 13,
        WeItemType.PresenceTheLoomAppGatewayModel => 25,
        WeItemType.PresModelHumanModel => 19,
        WeItemType.PresenceLmStudioGatewayModel => 25,
        WeItemType.PresModelLmStudioModel => 19,
        WeItemType.PresenceClaudeGatewayModel => 25,
        WeItemType.PresModelClaudeModel => 19,
        WeItemType.PresenceGrokGatewayModel => 25,
        WeItemType.PresModelGrokModel => 19,

        WeItemType.CredentialStoreModel => 29,
        WeItemType.GitHubCredentialModel => 15,

        WeItemType.DigitalOperatorPoolModel => 19,
        WeItemType.DigitalOperatorModel => 19,

        WeItemType.OrgDeskRolesModel => 21,
        WeItemType.DeskRoleModel => 17,

        WeItemType.WorkGroupModel => 21,
        WeItemType.DeskLogModel => 22,
        WeItemType.DeskModel => 22,
        WeItemType.TodoModel => 23,
        WeItemType.TodoAttemptModel => 24,

        WeItemType.OrgFolderModel => 1,
        WeItemType.OrgFileModel => 17,

        WeItemType.RssFolderModel => 21,
        WeItemType.RssChannelModel => 6,
        WeItemType.RssItemModel => 14,
        WeItemType.RssLinkedHtmlModel => 16,

        WeItemType.GameRoomModel => 17,
        WeItemType.ChessGameModel => 18,

        WeItemType.PatternModel => 34,   // needs icons.
        WeItemType.PatternDimensionModel => 35,
        WeItemType.PatternOptionModel => 14,
        WeItemType.PatternDrawModel => 8,

        WeItemType.ProjectFolderModel => 1,
        WeItemType.RelativeFolderModel => 1,

        WeItemType.GithubRepoModel => 21,
        WeItemType.GithubRepoBranchModel => 13,
        WeItemType.GitFolderModel => 1,
        WeItemType.GitFileModel => 17,

        WeItemType.FileMdModel => 2,
        WeItemType.FileHtmlModel => 16,
        WeItemType.FileConfigModel => 17,

        WeItemType.AssetArchiveModel => 15,
        WeItemType.OffloadPolicyModel => 14,
        WeItemType.ReplicaPolicyModel => 14,

        WeItemType.ComfyServiceModel => 25,
        WeItemType.ComfyWorkflowFolderModel => 19, 
        WeItemType.ComfyWorkflowTemplate => 23, 
        WeItemType.ComfyWfParamModel => 14,  
        WeItemType.ComfyOperationsModel => 21, 
        WeItemType.ComfyOpTodoModel => 22,
        WeItemType.ComfyOpParamModel => 14,
        WeItemType.ComfyOpTodoAttemptModel => 24,
        WeItemType.ComfyMediaFileModel => 31,

        WeItemType.RealmModel => 1,
        WeItemType.StoryModel => 13,
        WeItemType.SceneModel => 18,
        WeItemType.BeatModel => 26,
        WeItemType.CallSheetModel => 2,
        WeItemType.CharacterModel => 19,
        WeItemType.PerformanceModel => 27,
        WeItemType.ActorPerformanceModel => 27,
        WeItemType.ObservationModel => 12,
        WeItemType.StoryRollupModel => 12,
        WeItemType.MusicAlbumModel => 33,
        WeItemType.AlbumTrackModel => 30,
        WeItemType.LinkedOnModel => 32,

        WeItemType.SolutionModel => 13,
        WeItemType.SolutionImportModel => 15,
        WeItemType.TestSuiteModel => 19,
        WeItemType.TestResultModel => 24,
        WeItemType.LibraryModel => 12,
        WeItemType.LibPackageRefModel => 15,
        WeItemType.LibLibraryRefModel => 15,
        WeItemType.DependencyInjectionModel => 5,
        WeItemType.DiImportModel => 6,
        WeItemType.DbContextModel => 4,
        WeItemType.DbContextEntityImportModel => 15,
        WeItemType.NamespaceModel => 11,
        WeItemType.InterfaceModel => 5,
        WeItemType.InterfacePropertyModel => 14,
        WeItemType.InterfaceMethodModel => 7,
        WeItemType.InterfaceMethodParameterModel => 8,
        WeItemType.ClassModel => 9,
        WeItemType.ClassImportModel => 6,
        WeItemType.ClassPropertyModel => 14,
        WeItemType.ClassMethodModel => 7,
        WeItemType.ClassMethodParameterModel => 8,
        WeItemType.EntityClassModel => 9,
        WeItemType.EntityClassImportModel => 8,
        WeItemType.EntityPropertyModel => 14,
        WeItemType.EntityNavigationModel => 6,
        WeItemType.EntityInboundNavigationModel => 15,
        WeItemType.EntityConfigurationModel => 9,
        WeItemType.HandlerModel => 10,
        WeItemType.HandlerResponseModel => 11,
        WeItemType.HandlerCommandModel => 12,
        WeItemType.HandlerClassModel => 13,
        WeItemType.HandlerPropertyModel => 14,
        WeItemType.HandlerMethodModel => 7,

        WeItemType.SurveyModel => 13,
        WeItemType.QuestionModel => 17,
        WeItemType.OptionModel => 14,
        WeItemType.SubmissionModel => 24,
        WeItemType.ResponseModel => 25,


        _ => -1
      };
    }

    public static HashSet<WeItemType> GetParentFileFolderDependTypes() {
      HashSet<WeItemType> fileNodeTypes = new HashSet<WeItemType>(){
 //       WeItemType.OrganizationModel,  removed because root is different than folder of leaf, no parent dependency.
        WeItemType.OrgDeskRolesModel,
        WeItemType.CredentialStoreModel,
        WeItemType.GitHubCredentialModel,
        WeItemType.DeskRoleModel,
        WeItemType.DigitalOperatorPoolModel,
        WeItemType.DigitalOperatorModel,
        WeItemType.WorkGroupModel,
        WeItemType.DeskLogModel,
        WeItemType.DeskModel,
        WeItemType.OrgFolderModel,
        WeItemType.OrgFileModel,
        WeItemType.RssFolderModel,
        WeItemType.RssChannelModel,
        WeItemType.RssItemModel,
        WeItemType.RssLinkedHtmlModel,
        WeItemType.ProjectFolderModel,
        WeItemType.RelativeFolderModel,
        WeItemType.GitFolderModel,
        WeItemType.GitFileModel,
        WeItemType.FileMdModel,
        WeItemType.FileHtmlModel,
        WeItemType.FileConfigModel,
        WeItemType.AssetArchiveModel,      
        WeItemType.SolutionModel,
        WeItemType.LibraryModel,
        WeItemType.DependencyInjectionModel,
        WeItemType.DbContextModel,
        WeItemType.NamespaceModel,
        WeItemType.ClassModel,
        WeItemType.EntityClassModel,
        WeItemType.EntityConfigurationModel
      };
      return fileNodeTypes;
    }

    public static HashSet<WeItemType> GetParentNamespaceDependTypes() {
      HashSet<WeItemType> namespaceTypes = new HashSet<WeItemType>(){
        WeItemType.LibraryModel,
        WeItemType.DependencyInjectionModel,
        WeItemType.DbContextModel,
        WeItemType.NamespaceModel,
        WeItemType.InterfaceModel,
        WeItemType.RecordModel,
        WeItemType.StructModel,
        WeItemType.ClassModel,
        WeItemType.EntityClassModel,
        WeItemType.EntityConfigurationModel,
        WeItemType.HandlerModel,
      };
      return namespaceTypes;
    }

    // These types have generated code in the descriptions.  generation depends on the
    // tree state. so when state changes, we need to update descriptions. but only for following:
    public static HashSet<WeItemType> GetGenerativeTypes() {
      HashSet<WeItemType> nodeTypes = new HashSet<WeItemType>(){
        WeItemType.SolutionModel,
        WeItemType.LibraryModel,
        WeItemType.DependencyInjectionModel,
        WeItemType.DbContextModel,
        WeItemType.ClassModel,
        WeItemType.EntityClassModel
      };
      return nodeTypes;
    }

    // list needs to include the group types that have child lookups for the properties combos.
    public static HashSet<WeItemType> GetLookupTypes() {
      HashSet<WeItemType> lookupTypes = new HashSet<WeItemType>(){
          WeItemType.NavigationTypes,
          WeItemType.SqlTypes,
          WeItemType.TestMethodTypes,
          WeItemType.CSharpLifetimes,
          WeItemType.CSharpTypes,
          WeItemType.EntityDeleteBehaviors,
          WeItemType.AccessibilityLookups,
          WeItemType.RatingStatus,
          WeItemType.Ratings,
          WeItemType.FloorStatus,
          WeItemType.LoomMcpCommands,
          WeItemType.TodoStatuses,
          WeItemType.RunStatus,
          WeItemType.DeskPreAssertCheckTypes,
          WeItemType.LinkResolutionTypes,
          WeItemType.StoryStatus,
          WeItemType.SceneStatus,
          WeItemType.PovTypes,
          WeItemType.GameStatus,
          WeItemType.GameTwoPlayerToggle,
          WeItemType.DrawStatus,
          WeItemType.ComfyTargetOverrideTypes,
          WeItemType.ArchiveKinds,
          WeItemType.ArchiveStorageModels,
          WeItemType.SurveyStatus,
          WeItemType.QuestionTypes,
          WeItemType.SubmissionStatus,
          WeItemType.TestSuiteRunStatus
      };
      return lookupTypes;
    }

    public static bool IsCSharpLookupType(this int itemTypeId) {
      return itemTypeId switch {
        (int)WeItemType.CSharpClassType => true,
        (int)WeItemType.CSharpRecordType => true,
        (int)WeItemType.CSharpStructType => true,
        _ => false
      };
    }

    // Does the ItFilePath property has a file when item parent type is needed
    // as a folder, so trim filenames if in the set.
    public static bool IsFileNameType(this int itemTypeId) {
      return itemTypeId switch {
        (int)WeItemType.DeskRoleModel => true,
        (int)WeItemType.DigitalOperatorModel => true,
        (int)WeItemType.DeskModel => true,
        (int)WeItemType.OrgFileModel => true,
        (int)WeItemType.RssItemModel => true,
        (int)WeItemType.RssLinkedHtmlModel => true,
        (int)WeItemType.GitFileModel => true,
        (int)WeItemType.FileMdModel => true,
        (int)WeItemType.FileHtmlModel => true,
        (int)WeItemType.FileConfigModel => true,
        (int)WeItemType.SolutionModel => true,
        (int)WeItemType.LibraryModel => true,
        (int)WeItemType.DependencyInjectionModel => true,
        (int)WeItemType.DbContextModel => true,
        (int)WeItemType.InterfaceModel => true,
        (int)WeItemType.RecordModel => true,
        (int)WeItemType.StructModel => true,
        (int)WeItemType.ClassModel => true,
        (int)WeItemType.EntityClassModel => true,
        _ => false
      };
    }

    public static bool IsFolderType(this int itemTypeId) {      
      return itemTypeId switch {
        (int)WeItemType.OrganizationModel => true,
        (int)WeItemType.OrgDeskRolesModel => true,
        (int)WeItemType.DigitalOperatorPoolModel => true,
        (int)WeItemType.WorkGroupModel => true,
        (int)WeItemType.DeskLogModel => true,
        (int)WeItemType.OrgFolderModel => true,
        (int)WeItemType.RssFolderModel => true,
        (int)WeItemType.RssChannelModel => true,
        (int)WeItemType.ProjectFolderModel => true,
        (int)WeItemType.RelativeFolderModel => true,
        _ => false
      };
    }

    public static bool IsAParentFolder(this int itemTypeId) {
      return itemTypeId switch {
        //(int)WeItemType.OrganizationModel => true,
        (int)WeItemType.OrgDeskRolesModel => true,
        (int)WeItemType.DigitalOperatorPoolModel => true,
        (int)WeItemType.WorkGroupModel => true,
        (int)WeItemType.DeskLogModel => true,
        (int)WeItemType.OrgFolderModel => true,
        (int)WeItemType.RssFolderModel => true,
        (int)WeItemType.RssChannelModel => true,
        (int)WeItemType.ProjectFolderModel => true,
        (int)WeItemType.RelativeFolderModel => true,
        (int)WeItemType.NamespaceModel => true,
        _ => false
      };
    }

    public static bool IsLinkedOnParent(this int itemTypeId) {
      return itemTypeId switch {
        (int)WeItemType.RealmModel => true,
        (int)WeItemType.StoryRollupModel => true,
        (int)WeItemType.MusicAlbumModel => true,
        (int)WeItemType.AlbumTrackModel => true,        
        _ => false
      };
    }

    public static bool IsClassType(this int itemTypeId) {
      return itemTypeId switch {
        (int)WeItemType.ClassModel => true,
        (int)WeItemType.EntityClassModel => true,
        _ => false
      };
    }

    public static bool IsContentType(this int itemTypeId) {
      return itemTypeId switch {
        (int)WeItemType.OrgFileModel => true,
        (int)WeItemType.RssItemModel => true,
        (int)WeItemType.RssLinkedHtmlModel => true,
        (int)WeItemType.GitFileModel => true,
        (int)WeItemType.FileMdModel => true,
        (int)WeItemType.FileHtmlModel => true,
        (int)WeItemType.FileConfigModel => true,
        (int)WeItemType.ComfyWorkflowTemplate => true,
        (int)WeItemType.ComfyOpTodoModel => true,
        (int)WeItemType.RealmModel => true,
        (int)WeItemType.StoryModel => true,
        (int)WeItemType.SceneModel => true,
        (int)WeItemType.BeatModel => true,
        (int)WeItemType.CharacterModel => true,
        (int)WeItemType.ObservationModel => true,
        (int)WeItemType.StoryRollupModel => true,
        (int)WeItemType.MusicAlbumModel => true,
        (int)WeItemType.AlbumTrackModel => true,
        (int)WeItemType.TestResultModel => true,
        _ => false
      };
    }

    public static bool IsWriteFileType(this int itemTypeId) {
      if (itemTypeId.IsFolderType()) { 
        return true;
      }
      return itemTypeId switch {
        (int)WeItemType.OrgFileModel => true,
        (int)WeItemType.LibraryModel => true,
        (int)WeItemType.SolutionModel => true,
        (int)WeItemType.OrganizationModel => true,
        (int)WeItemType.ProjectFolderModel => true,
        (int)WeItemType.RelativeFolderModel => true,
        (int)WeItemType.RssItemModel => true,
        (int)WeItemType.RssLinkedHtmlModel => true,
        (int)WeItemType.GitFileModel => true,
        (int)WeItemType.FileMdModel => true,
        (int)WeItemType.FileHtmlModel => true,
        (int)WeItemType.FileConfigModel => true,
        _ => false
      };
    }

    public static bool IsDataType(this int itemTypeID) {
      return itemTypeID switch {
        (int)WeItemType.CallSheetModel => true,
        (int)WeItemType.PerformanceModel => true,
        (int)WeItemType.ActorPerformanceModel => true,
        (int)WeItemType.ComfyWorkflowTemplate => true,
        (int)WeItemType.ComfyOpTodoModel => true,
        (int)WeItemType.ComfyOpParamModel => true,
        (int)WeItemType.ComfyOpTodoAttemptModel => true,
        _ => false
      };
    }

    public static bool IsMethodCodeType(this int itemTypeId) {
      return itemTypeId switch {
        (int)WeItemType.ClassMethodModel => true,
        (int)WeItemType.HandlerHandlerMethodModel => true,
        (int)WeItemType.HandlerMethodModel => true,
        _ => false
      };
    }


    public static bool IsLibraryType(this int? itemTypeId) {
      if (itemTypeId == null) return false;
      return itemTypeId switch {
        (int)WeItemType.LibraryModel => true,
        (int)WeItemType.DependencyInjectionModel => true,
        (int)WeItemType.DbContextModel => true,
        (int)WeItemType.NamespaceModel => true,
        (int)WeItemType.InterfaceModel => true,
        (int)WeItemType.RecordModel => true,
        (int)WeItemType.StructModel => true,
        (int)WeItemType.ClassModel => true,
        (int)WeItemType.EntityClassModel => true,
        _ => false
      };
    }

    public static bool IsOnPostPathUpdate(this int itemTypeId) {
      return itemTypeId switch {
        (int)WeItemType.OrganizationModel => true,
        (int)WeItemType.OrgDeskRolesModel => true,
        (int)WeItemType.DeskRoleModel => true,
        (int)WeItemType.DigitalOperatorPoolModel => true,
        (int)WeItemType.DigitalOperatorModel => true,
        (int)WeItemType.WorkGroupModel => true,
        (int)WeItemType.DeskLogModel => true,
        (int)WeItemType.DeskModel => true,
        (int)WeItemType.OrgFolderModel => true,
        (int)WeItemType.OrgFileModel => true,
        (int)WeItemType.ProjectFolderModel => true,
        (int)WeItemType.RelativeFolderModel => true,
        (int)WeItemType.GitFolderModel => true,
        (int)WeItemType.GitFileModel => true,
        (int)WeItemType.FileMdModel => true,
        (int)WeItemType.FileHtmlModel => true,
        (int)WeItemType.FileConfigModel => true,
        (int)WeItemType.LibraryModel => true,
        _ => false
      };
    }


    // For the types Path as a property, this gets the property name
    // that should be used to lookup it up.
    public static string GetFolderPropertyName(this int itemTypeId) {
      return itemTypeId switch {
        (int)WeItemType.OrganizationModel => Cx.ItRootFolder,
        (int)WeItemType.OrgDeskRolesModel => Cx.ItRelativeFolder,
        (int)WeItemType.DeskRoleModel => Cx.ItRelativeFolder,
        (int)WeItemType.DigitalOperatorPoolModel => Cx.ItRelativeFolder,
        (int)WeItemType.DigitalOperatorModel => Cx.ItFilePath,
        (int)WeItemType.WorkGroupModel => Cx.ItRelativeFolder,
        (int)WeItemType.DeskLogModel => Cx.ItRelativeFolder,
        (int)WeItemType.DeskModel => Cx.ItFilePath,
        (int)WeItemType.OrgFolderModel => Cx.ItRelativeFolder,
        (int)WeItemType.OrgFileModel => Cx.ItFilePath,
        (int)WeItemType.RssFolderModel => Cx.ItRelativeFolder,
        (int)WeItemType.RssChannelModel => Cx.ItRelativeFolder,
        (int)WeItemType.RssItemModel => Cx.ItFilePath,
        (int)WeItemType.RssLinkedHtmlModel => Cx.ItFilePath,
        (int)WeItemType.ProjectFolderModel => Cx.ItRelativeFolder,
        (int)WeItemType.RelativeFolderModel => Cx.ItRelativeFolder,
        (int)WeItemType.GithubRepoModel => Cx.ItRelativeFolder,
        (int)WeItemType.GitFolderModel => Cx.ItRelativeFolder,
        (int)WeItemType.GitFileModel => Cx.ItFilePath,
        (int)WeItemType.FileMdModel => Cx.ItFilePath,
        (int)WeItemType.FileHtmlModel => Cx.ItFilePath,
        (int)WeItemType.FileConfigModel => Cx.ItFilePath,
        (int)WeItemType.SolutionModel => Cx.ItFilePath,
        (int)WeItemType.LibraryModel => Cx.ItFilePath,
        (int)WeItemType.DependencyInjectionModel => Cx.ItFilePath,
        (int)WeItemType.DbContextModel => Cx.ItFilePath,
        (int)WeItemType.NamespaceModel => Cx.ItFilePath,
        (int)WeItemType.InterfaceModel => Cx.ItFilePath,
        (int)WeItemType.RecordModel => Cx.ItFilePath,
        (int)WeItemType.StructModel => Cx.ItFilePath,
        (int)WeItemType.ClassModel => Cx.ItFilePath,
        (int)WeItemType.EntityClassModel => Cx.ItFilePath,
        _ => ""
      };
    }

    public static bool IsParentFileWithFileLikeKids(this int itemTypeId) {
      return itemTypeId switch {
        (int)WeItemType.RssItemModel => true,
        (int)WeItemType.RssLinkedHtmlModel => true,
        (int)WeItemType.LibraryModel => true,
        (int)WeItemType.DependencyInjectionModel => true,
        (int)WeItemType.DbContextModel => true,
        (int)WeItemType.EntityClassModel => true,
        _ => false
      };
    }

    // Does type have a namespae property not "", and if so, what is the property name.
    // note, root is different then rest.
    public static string GetNamespacePropertyName(this int itemTypeId) {
      return itemTypeId switch {
        (int)WeItemType.LibraryModel => Cx.ItNamespaceRoot,
        (int)WeItemType.DependencyInjectionModel => Cx.ItNamespace,
        (int)WeItemType.DbContextModel => Cx.ItNamespace,
        (int)WeItemType.NamespaceModel => Cx.ItNamespace,
        (int)WeItemType.InterfaceModel => Cx.ItNamespace,
        (int)WeItemType.RecordModel => Cx.ItNamespace,
        (int)WeItemType.StructModel => Cx.ItNamespace,
        (int)WeItemType.ClassModel => Cx.ItNamespace,
        (int)WeItemType.EntityClassModel => Cx.ItNamespace,
        (int)WeItemType.EntityConfigurationModel => Cx.ItNamespace,
        (int)WeItemType.HandlerModel => Cx.ItNamespace,
        (int)WeItemType.HandlerResponseModel => Cx.ItNamespace,
        (int)WeItemType.HandlerCommandModel => Cx.ItNamespace,
        (int)WeItemType.HandlerClassModel => Cx.ItNamespace,
        _ => ""
      };
    }

    public static string AsCsCode(this WeItemType itemType) {
      return itemType switch {
        WeItemType.CSharpClassType => "class",
        WeItemType.CSharpRecordType => "record",
        WeItemType.CSharpStructType => "struct",
        WeItemType.CSharpStringType => "string",
        WeItemType.CSharpBoolType => "bool",
        WeItemType.CSharpCharType => "char",
        WeItemType.CSharpIntType => "int",
        WeItemType.CSharpLongType => "long",
        WeItemType.CSharpShortType => "short",
        WeItemType.CSharpDecimalType => "decimal",
        WeItemType.CSharpDoubleType => "double",
        WeItemType.CSharpFloatType => "float",
        WeItemType.CSharpByteType => "byte",
        WeItemType.CSharpDateTimeType => "DateTime",
        WeItemType.CSharpDateType => "Date",
        WeItemType.CSharpTimeType => "Time",
        WeItemType.CSharpDateTimeOffsetType => "DateTimeOffset",
        WeItemType.CSharpByteArrayType => "byte[]",
        WeItemType.CSharpGuidType => "Guid",
        _ => itemType.ToString().ToLower()
      };
    }

    public static string AsDefault(this WeItemType itemType) {
      return itemType switch {
        WeItemType.CSharpStringType => "string.Empty",
        WeItemType.CSharpBoolType => "false",
        WeItemType.CSharpCharType => "'\\0'",
        WeItemType.CSharpIntType => "0",
        WeItemType.CSharpLongType => "0L",
        WeItemType.CSharpShortType => "0",
        WeItemType.CSharpDecimalType => "0m",
        WeItemType.CSharpDoubleType => "0d",
        WeItemType.CSharpFloatType => "0f",
        WeItemType.CSharpByteType => "0",
        WeItemType.CSharpDateTimeType => "DateTime.MinValue",
        WeItemType.CSharpDateType => "DateTime.MinValue.Date",
        WeItemType.CSharpTimeType => "TimeSpan.Zero",
        WeItemType.CSharpDateTimeOffsetType => "DateTimeOffset.MinValue",
        WeItemType.CSharpByteArrayType => "Array.Empty<byte>()",
        WeItemType.CSharpGuidType => "Guid.Empty",
        _ => "null"
      };
    }

    // template to resolve the Entity Config column by type. valide and merge in max size if needed.
    public static string GetConfigSqlType(this WeItemType type, string maxSize) {
      string vmSize = maxSize.ValidateMaxSize(type);
      return type switch {
        WeItemType.CSharpStringType => $".HasColumnType(\"nvarchar({vmSize})\")",
        WeItemType.CSharpBoolType => ".HasColumnType(\"bit\")",
        WeItemType.CSharpIntType => ".HasColumnType(\"int\")",
        WeItemType.CSharpLongType => ".HasColumnType(\"bigint\")",
        WeItemType.CSharpShortType => ".HasColumnType(\"smallint\")",
        WeItemType.CSharpDecimalType => $".HasColumnType(\"decimal({vmSize})\")",
        WeItemType.CSharpDoubleType => $".HasColumnType(\"decimal({vmSize})\")",
        WeItemType.CSharpFloatType => $".HasColumnType(\"float({vmSize})\")",
        WeItemType.CSharpDateTimeType => ".HasColumnType(\"datetime2\")",
        WeItemType.CSharpDateType => ".HasColumnType(\"date\")",
        WeItemType.CSharpTimeType => ".HasColumnType(\"time\")",
        WeItemType.CSharpDateTimeOffsetType => ".HasColumnType(\"datetimeoffset\")",
        WeItemType.CSharpGuidType => ".HasColumnType(\"uniqueidentifier\")",
        _ => ""
      };
    }
    private static string ValidateMaxSize(this string maxSize, WeItemType weItem) {
      var sizeParts = maxSize.Parse("(), ");
      var firstpart = sizeParts.Length > 0 ? sizeParts[0] : "0";
      var secondpart = sizeParts.Length >= 2 ? sizeParts[1] : "0";
      var aVal = weItem switch {
        WeItemType.CSharpStringType => firstpart.ValidateString(),
        WeItemType.CSharpDecimalType => ValidateDecimal(firstpart, secondpart),
        WeItemType.CSharpDoubleType => ValidateDecimal(firstpart, secondpart),
        WeItemType.CSharpFloatType => int.TryParse(firstpart, out int f) && f > 0 ? f.ToString() : "53",
        _ => ""
      };

      return aVal;
    }
    private static string ValidateString(this string part) {
      if (part == "-1") return "max";
      if (part.Equals("MAX", StringComparison.OrdinalIgnoreCase)) return "max";
      if (int.TryParse(part, out int val)) {
        if (val <= 0 || val > 4000) return "max"; // SQL Server NVARCHAR limit is 4000 before MAX
        return val.ToString();
      }
      return "200"; // Default
    }
    private static string ValidateDecimal(string p, string s) {
      int.TryParse(p, out int precision);
      int.TryParse(s, out int scale);

      // SQL Server Defaults: Precision max 38, Scale cannot exceed precision
      precision = (precision <= 0 || precision > 38) ? 18 : precision;
      scale = (scale < 0 || scale > precision) ? 2 : scale;
      return $"{precision},{scale}";
    }


    public static string GetDeleteBehavior(this WeItemType deleteBehavior) {
      return deleteBehavior switch {
        WeItemType.EntityDeleteClientSetNull => ".OnDelete(DeleteBehavior.ClientSetNull)",
        WeItemType.EntityDeleteRestrict => ".OnDelete(DeleteBehavior.Restrict)",
        WeItemType.EntityDeleteSetNull => ".OnDelete(DeleteBehavior.SetNull)",
        WeItemType.EntityDeleteCascade => ".OnDelete(DeleteBehavior.Cascade)",
        WeItemType.EntityDeleteClientCascade => ".OnDelete(DeleteBehavior.ClientCascade)",
        WeItemType.EntityDeleteNoAction => ".OnDelete(DeleteBehavior.NoAction)",
        WeItemType.EntityDeleteClientNoAction => ".OnDelete(DeleteBehavior.ClientNoAction)",
        _ => ""
      };
    }

    public static bool IsValidGitFolderParent(this int itemTypeId) {
      return itemTypeId switch {
        (int)WeItemType.GitFolderModel => true,
        (int)WeItemType.ProjectFolderModel => true,
        (int)WeItemType.RelativeFolderModel => true,
        _ => false
      };
    }

    public static string GetPOVString(this string? povType) {
      int povInt = int.TryParse(povType, out int povVal) ? povVal : (int)WeItemType.PovUndefined;
      return povInt switch {
        (int)WeItemType.PovFirstPerson => "1st Person",
        (int)WeItemType.PovThirdPersonLimited => "3rd Person Limited",
        (int)WeItemType.PovThirdPersonOmniscient => "3rd Person Omniscient",
        _ => "Not set, use 3rd Person Limited"
      };
    }
     
    public static bool CanDuplicate(this int itemTypeId) {
      return itemTypeId switch {
        (int)WeItemType.PresModelClaudeModel => true,
        (int)WeItemType.PresModelGrokModel => true,
        (int)WeItemType.DigitalOperatorModel => true,
        (int)WeItemType.DeskRoleModel => true,
        (int)WeItemType.WorkGroupModel => true,
        (int)WeItemType.DeskModel => true,
        (int)WeItemType.TodoModel => true,
        (int)WeItemType.OrgFolderModel => true,
        (int)WeItemType.OrgFileModel => true,
        (int)WeItemType.RssFolderModel => true,
        (int)WeItemType.RssChannelModel => true,
        (int)WeItemType.RssItemModel => true,
        (int)WeItemType.RssLinkedHtmlModel => true,
        (int)WeItemType.GameRoomModel => true,
        (int)WeItemType.ChessGameModel => true,
        (int)WeItemType.PatternModel => true,   
        (int)WeItemType.PatternDimensionModel => true,
        (int)WeItemType.PatternOptionModel => true,
        (int)WeItemType.PatternDrawModel => true,
        (int)WeItemType.ProjectFolderModel => true,
        (int)WeItemType.RelativeFolderModel => true,
        (int)WeItemType.GitFolderModel => true,
        (int)WeItemType.GitFileModel => true,
        (int)WeItemType.FileMdModel => true,
        (int)WeItemType.FileHtmlModel => true,
        (int)WeItemType.FileConfigModel => true,

        (int)WeItemType.AssetArchiveModel => false,
        (int)WeItemType.OffloadPolicyModel => false,
        (int)WeItemType.ReplicaPolicyModel => false,

        (int)WeItemType.ComfyWorkflowTemplate => true,
        (int)WeItemType.ComfyWfParamModel => true,
        (int)WeItemType.ComfyOpTodoModel => true,
        (int)WeItemType.ComfyOpParamModel => true,
        (int)WeItemType.ComfyMediaFileModel => true,

        (int)WeItemType.RealmModel => true,
        (int)WeItemType.StoryModel => true,
        (int)WeItemType.SceneModel => true,
        (int)WeItemType.CharacterModel => true,
        (int)WeItemType.BeatModel => true,
        (int)WeItemType.CallSheetModel => true,
        (int)WeItemType.PerformanceModel => true,
        (int)WeItemType.ObservationModel => true,
        (int)WeItemType.StoryRollupModel => true,
        (int)WeItemType.MusicAlbumModel => true,
        (int)WeItemType.AlbumTrackModel => true,
        (int)WeItemType.LinkedOnModel => true,

        (int)WeItemType.LibraryModel => true,
        (int)WeItemType.DependencyInjectionModel => true,
        (int)WeItemType.DbContextModel => true,
        (int)WeItemType.SurveyModel => true,
        (int)WeItemType.QuestionModel => true,
        (int)WeItemType.OptionModel => true,
        _ => false
      };

    }
  }
}
