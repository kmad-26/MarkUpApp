using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarkUpApp.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLegacyNotecardProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "subject",
                table: "Notecard");

            migrationBuilder.DropColumn(
                name: "tagList",
                table: "Notecard");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "subject",
                table: "Notecard",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tagList",
                table: "Notecard",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
