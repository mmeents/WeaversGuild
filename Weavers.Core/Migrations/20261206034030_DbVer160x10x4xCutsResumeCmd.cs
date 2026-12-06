using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Weavers.Core.Migrations
{
    /// <inheritdoc />
    public partial class DbVer160x10x4xCutsResumeCmd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 523);

            migrationBuilder.UpdateData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 503,
                column: "Description",
                value: "Adds a new question to a survey.");

            migrationBuilder.UpdateData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 505,
                columns: new[] { "Description", "McpCode" },
                values: new object[] { "Adds a new option to a question.", "addQuestionOption" });

            migrationBuilder.UpdateData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 515,
                column: "Description",
                value: "Gets the results of the survey.");

            migrationBuilder.UpdateData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 521,
                column: "Description",
                value: "Adds or resumes a new submission by todoId, serves first question.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 503,
                column: "Description",
                value: "Adds a new question.");

            migrationBuilder.UpdateData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 505,
                columns: new[] { "Description", "McpCode" },
                values: new object[] { "Adds a new option.", "addOption" });

            migrationBuilder.UpdateData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 515,
                column: "Description",
                value: "Gets the results of a completed survey.");

            migrationBuilder.UpdateData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 521,
                column: "Description",
                value: "Adds a new submission, serves first question.");

            migrationBuilder.InsertData(
                table: "CommandDefs",
                columns: new[] { "Id", "Code", "Description", "Group", "LegacyId", "McpCode" },
                values: new object[] { 523, "CmdResumeSubmission", "Resumes a submission, serves next question.", "survey", 1, "resumeSubmission" });
        }
    }
}
