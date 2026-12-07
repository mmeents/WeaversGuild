using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Weavers.Core.Migrations
{
    /// <inheritdoc />
    public partial class DbVer160x10x1xAddsSurveys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "CommandDefs",
                columns: new[] { "Id", "Code", "Description", "Group", "LegacyId", "McpCode" },
                values: new object[,]
                {
                    { 501, "CmdAddSurvey", "Adds a new survey.", "survey", 1, "addSurvey" },
                    { 503, "CmdAddQuestion", "Adds a new question.", "survey", 1, "addQuestion" },
                    { 505, "CmdAddOption", "Adds a new option.", "survey", 1, "addOption" },
                    { 511, "CmdOpenSurvey", "Sets Survey state. Closes Building, opens Submissions.", "survey", 1, "openSurvey" },
                    { 513, "CmdCloseSurvey", "Sets Survey state. Closes Submissions, Opens results.", "survey", 1, "closeSurvey" },
                    { 515, "CmdSurveyResults", "Gets the results of a completed survey.", "survey", 1, "surveyResults" },
                    { 521, "CmdAddSubmission", "Adds a new submission, serves first question.", "survey", 1, "addSubmission" },
                    { 523, "CmdResumeSubmission", "Resumes a submission, serves next question.", "survey", 1, "resumeSubmission" },
                    { 525, "CmdAddAnswer", "Adds a answer, advances to the next question or ends.", "survey", 1, "addAnswer" },
                    { 527, "CmdSkipAnswer", "Skips an answer, advances to the next question or ends.", "survey", 1, "skipAnswer" }
                });

            migrationBuilder.InsertData(
                table: "ItemTypes",
                columns: new[] { "Id", "Description", "EditorTypeId", "IconName", "IsVisible", "Name", "ParentTypeId", "Rank" },
                values: new object[,]
                {
                    { 350, "Survey Status", -1, "", true, "SurveyStatus", null, 25 },
                    { 360, "Question Types", -1, "", true, "QuestionTypes", null, 26 },
                    { 370, "Submission Status", -1, "", true, "SubmissionStatus", null, 27 },
                    { 2000, "Survey", -1, "", true, "SurveyModel", 1110, 2000 }
                });

            migrationBuilder.InsertData(
                table: "ItemPropertyDefaults",
                columns: new[] { "Id", "DefaultValue", "EditorTypeId", "IsVisible", "ItemTypeId", "Key", "Rank", "ReferenceItemTypeId", "ValueDataTypeId" },
                values: new object[,]
                {
                    { 289763456L, "", 16, true, 2000, "RefItem", 10, null, 57 },
                    { 956789925L, "351", 10, true, 2000, "Status", 8, 350, 57 },
                    { 1890802424L, "1.0", 4, true, 2000, "Version", 6, null, 54 }
                });

            migrationBuilder.InsertData(
                table: "ItemTypes",
                columns: new[] { "Id", "Description", "EditorTypeId", "IconName", "IsVisible", "Name", "ParentTypeId", "Rank" },
                values: new object[,]
                {
                    { 351, "Draft State", -1, "", true, "SurveyDraftState", 350, 1 },
                    { 352, "Open State", -1, "", true, "SurveyOpenState", 350, 2 },
                    { 353, "Closed State", -1, "", true, "SurveyClosedState", 350, 3 },
                    { 361, "Single Choice", -1, "", true, "QuestionSingleChoice", 360, 1 },
                    { 362, "Multiple Choice", -1, "", true, "QuestionMultipleChoice", 360, 2 },
                    { 363, "Open Ended", -1, "", true, "QuestionOpenEnded", 360, 3 },
                    { 371, "In Progress", -1, "", true, "SubmissionInProgress", 370, 1 },
                    { 372, "Completed", -1, "", true, "SubmissionCompleted", 370, 2 },
                    { 373, "Invalid", -1, "", true, "SubmissionInvalid", 370, 3 },
                    { 374, "Abandoned", -1, "", true, "SubmissionAbandoned", 370, 4 },
                    { 2001, "Survey Question", -1, "", true, "QuestionModel", 2000, 2001 },
                    { 2003, "Survey Submission", -1, "", true, "SubmissionModel", 2000, 2003 }
                });

            migrationBuilder.InsertData(
                table: "ItemPropertyDefaults",
                columns: new[] { "Id", "DefaultValue", "EditorTypeId", "IsVisible", "ItemTypeId", "Key", "Rank", "ReferenceItemTypeId", "ValueDataTypeId" },
                values: new object[,]
                {
                    { 289378497L, "", 4, true, 2003, "AddedBy", 10, null, 54 },
                    { 457994814L, "", 10, true, 2003, "WaitingOn", 8, 2001, 57 },
                    { 1050530803L, "", 12, true, 2001, "Question", 4, null, 54 },
                    { 1176937293L, "361", 10, true, 2001, "Type", 8, 360, 57 },
                    { 1209047100L, "371", 10, true, 2003, "Status", 6, 370, 57 },
                    { 1489611740L, "", 10, true, 2003, "Survey", 2, 2000, 57 },
                    { 1503843908L, "", 4, true, 2001, "Number", 2, null, 54 },
                    { 1792862947L, "1", 2, true, 2001, "Required", 12, null, 55 }
                });

            migrationBuilder.InsertData(
                table: "ItemTypes",
                columns: new[] { "Id", "Description", "EditorTypeId", "IconName", "IsVisible", "Name", "ParentTypeId", "Rank" },
                values: new object[,]
                {
                    { 2002, "Question Option", -1, "", true, "OptionModel", 2001, 2002 },
                    { 2004, "Submission Response", -1, "", true, "ResponseModel", 2003, 2004 }
                });

            migrationBuilder.InsertData(
                table: "ItemPropertyDefaults",
                columns: new[] { "Id", "DefaultValue", "EditorTypeId", "IsVisible", "ItemTypeId", "Key", "Rank", "ReferenceItemTypeId", "ValueDataTypeId" },
                values: new object[,]
                {
                    { 82089586L, "", 12, true, 2002, "Option", 4, null, 54 },
                    { 238417766L, "", 3, true, 2002, "Score", 6, null, 57 },
                    { 535203454L, "", 10, true, 2004, "Option", 6, 2002, 57 },
                    { 594717849L, "", 4, true, 2004, "Number", 2, null, 54 },
                    { 775160817L, "", 10, true, 2002, "NextQuestion", 8, 2001, 57 },
                    { 1035815940L, "0", 2, true, 2002, "EndsSurvey", 10, null, 55 },
                    { 1217015800L, "", 4, true, 2002, "Code", 2, null, 54 },
                    { 1496871219L, "", 12, true, 2004, "Response", 7, null, 54 },
                    { 1699847103L, "", 10, true, 2004, "Question", 4, 2001, 57 },
                    { 2091639345L, "", 4, true, 2004, "AddedBy", 10, null, 54 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 501);

            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 503);

            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 505);

            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 511);

            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 513);

            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 515);

            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 521);

            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 523);

            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 525);

            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 527);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 82089586L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 238417766L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 289378497L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 289763456L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 457994814L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 535203454L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 594717849L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 775160817L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 956789925L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 1035815940L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 1050530803L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 1176937293L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 1209047100L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 1217015800L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 1489611740L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 1496871219L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 1503843908L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 1699847103L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 1792862947L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 1890802424L);

            migrationBuilder.DeleteData(
                table: "ItemPropertyDefaults",
                keyColumn: "Id",
                keyValue: 2091639345L);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 351);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 352);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 353);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 361);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 362);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 363);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 371);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 372);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 373);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 374);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 350);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 360);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 370);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 2002);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 2004);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 2001);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 2003);

            migrationBuilder.DeleteData(
                table: "ItemTypes",
                keyColumn: "Id",
                keyValue: 2000);
        }
    }
}
