using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EExamSystem.Migrations
{
    /// <inheritdoc />
    public partial class ChangeAttendanceFromExamToCourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendances_Exams_ExamId",
                table: "Attendances");

            migrationBuilder.RenameColumn(
                name: "ExamId",
                table: "Attendances",
                newName: "CourseId");

            migrationBuilder.RenameIndex(
                name: "IX_Attendances_ExamId",
                table: "Attendances",
                newName: "IX_Attendances_CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_Courses_CourseId",
                table: "Attendances",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "CourseId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendances_Courses_CourseId",
                table: "Attendances");

            migrationBuilder.RenameColumn(
                name: "CourseId",
                table: "Attendances",
                newName: "ExamId");

            migrationBuilder.RenameIndex(
                name: "IX_Attendances_CourseId",
                table: "Attendances",
                newName: "IX_Attendances_ExamId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_Exams_ExamId",
                table: "Attendances",
                column: "ExamId",
                principalTable: "Exams",
                principalColumn: "ExamId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
