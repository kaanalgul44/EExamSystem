using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EExamSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAttendanceToPercentageBased : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttendanceStatus",
                table: "Attendances");

            migrationBuilder.AddColumn<int>(
                name: "AttendedClasses",
                table: "Attendances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalClasses",
                table: "Attendances",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttendedClasses",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "TotalClasses",
                table: "Attendances");

            migrationBuilder.AddColumn<bool>(
                name: "AttendanceStatus",
                table: "Attendances",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
