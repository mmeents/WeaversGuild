using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Weavers.Core.Migrations
{
    /// <inheritdoc />
    public partial class DbVer160x12x2AddsNewDeleteCmd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 23,
                column: "Description",
                value: "Update the content of an items description.");

            migrationBuilder.InsertData(
                table: "CommandDefs",
                columns: new[] { "Id", "Code", "Description", "Group", "LegacyId", "McpCode" },
                values: new object[] { 24, "CmdDeleteItemContentLines", "Delete a range of content lines from an items description.", "modify", 1, "deleteItemContentLines" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.UpdateData(
                table: "CommandDefs",
                keyColumn: "Id",
                keyValue: 23,
                column: "Description",
                value: "Update the content of an item of one of the File types or Method types.");
        }
    }
}
