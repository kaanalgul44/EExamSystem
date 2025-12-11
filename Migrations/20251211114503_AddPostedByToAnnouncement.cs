using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EExamSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddPostedByToAnnouncement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PostedBy",
                table: "Announcements",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PostedBy",
                table: "Announcements");
        }
    }
}
