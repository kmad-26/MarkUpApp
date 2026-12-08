using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarkUpApp.Migrations
{
    /// <inheritdoc />
    public partial class tagList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "tagList",
                table: "Notecard",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tagList",
                table: "Notecard");
        }
    }
}
