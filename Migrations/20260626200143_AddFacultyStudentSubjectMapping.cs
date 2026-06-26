using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace havells_portal.Migrations
{
    /// <inheritdoc />
    public partial class AddFacultyStudentSubjectMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblSubject",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSubject", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblSubject_tblDepartment_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "tblDepartment",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tblFacultyStudentSubjectMapping",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FacultyId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFacultyStudentSubjectMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblFacultyStudentSubjectMapping_tblFaculty_FacultyId",
                        column: x => x.FacultyId,
                        principalTable: "tblFaculty",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblFacultyStudentSubjectMapping_tblStudent_StudentId",
                        column: x => x.StudentId,
                        principalTable: "tblStudent",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblFacultyStudentSubjectMapping_tblSubject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "tblSubject",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblFacultyStudentSubjectMapping_FacultyId_StudentId_SubjectId",
                table: "tblFacultyStudentSubjectMapping",
                columns: new[] { "FacultyId", "StudentId", "SubjectId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblFacultyStudentSubjectMapping_StudentId",
                table: "tblFacultyStudentSubjectMapping",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblFacultyStudentSubjectMapping_SubjectId",
                table: "tblFacultyStudentSubjectMapping",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_tblSubject_DepartmentId",
                table: "tblSubject",
                column: "DepartmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblFacultyStudentSubjectMapping");

            migrationBuilder.DropTable(
                name: "tblSubject");
        }
    }
}
