using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assigment01.Migrations
{
    /// <inheritdoc />
    public partial class relationbetweenstudentandcourseandstudetncours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CourseId",
                table: "Students_Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StudentId",
                table: "Students_Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Students_Courses_CourseId",
                table: "Students_Courses",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_Courses_StudentId",
                table: "Students_Courses",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Courses_Courses_CourseId",
                table: "Students_Courses",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "CourseId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Courses_Students_StudentId",
                table: "Students_Courses",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Courses_Courses_CourseId",
                table: "Students_Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Courses_Students_StudentId",
                table: "Students_Courses");

            migrationBuilder.DropIndex(
                name: "IX_Students_Courses_CourseId",
                table: "Students_Courses");

            migrationBuilder.DropIndex(
                name: "IX_Students_Courses_StudentId",
                table: "Students_Courses");

            migrationBuilder.DropColumn(
                name: "CourseId",
                table: "Students_Courses");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "Students_Courses");
        }
    }
}
