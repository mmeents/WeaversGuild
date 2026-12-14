using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Weavers.Core.Migrations
{
    /// <inheritdoc />
    public partial class DbVer160x12x1AddsNewCmds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "CommandDefs",
                columns: new[] { "Id", "Code", "Description", "Group", "LegacyId", "McpCode" },
                values: new object[,]
                {
                    { 16, "CmdGetContentLines", "Gets a subset of the content lines of an item by its ID.", "query", 1, "getContentLines" },
                    { 26, "CmdReplaceContent", "Replaces content in an item. Can only be 1 matching text to replace available or it will fail.", "modify", 1, "replaceContent" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 26);
        }
    }
}
