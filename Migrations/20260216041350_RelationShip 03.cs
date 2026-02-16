using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITI.Migrations
{
    /// <inheritdoc />
    public partial class RelationShip03 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Stud_Courses",
                columns: table => new
                {
                    Stud_Id = table.Column<int>(type: "int", nullable: false),
                    Course_Id = table.Column<int>(type: "int", nullable: false),
                    StudentStdId = table.Column<int>(type: "int", nullable: false),
                    StuCourseCourseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stud_Courses", x => new { x.Stud_Id, x.Course_Id });
                    table.ForeignKey(
                        name: "FK_Stud_Courses_Courses_StuCourseCourseId",
                        column: x => x.StuCourseCourseId,
                        principalTable: "Courses",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stud_Courses_Students_StudentStdId",
                        column: x => x.StudentStdId,
                        principalTable: "Students",
                        principalColumn: "StdId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Stud_Courses_StuCourseCourseId",
                table: "Stud_Courses",
                column: "StuCourseCourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Stud_Courses_StudentStdId",
                table: "Stud_Courses",
                column: "StudentStdId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Stud_Courses");
        }
    }
}
