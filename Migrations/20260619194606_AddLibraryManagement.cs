using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace havells_portal.Migrations
{
    /// <inheritdoc />
    public partial class AddLibraryManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblLibraryBook",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Author = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ISBN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblLibraryBook", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblBookIssue",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: true),
                    FacultyId = table.Column<int>(type: "int", nullable: true),
                    LibraryBookId = table.Column<int>(type: "int", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeadlineDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Fine = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookIssue", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblBookIssue_tblFaculty_FacultyId",
                        column: x => x.FacultyId,
                        principalTable: "tblFaculty",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblBookIssue_tblLibraryBook_LibraryBookId",
                        column: x => x.LibraryBookId,
                        principalTable: "tblLibraryBook",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblBookIssue_tblStudent_StudentId",
                        column: x => x.StudentId,
                        principalTable: "tblStudent",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblBookIssue_FacultyId",
                table: "tblBookIssue",
                column: "FacultyId");

            migrationBuilder.CreateIndex(
                name: "IX_tblBookIssue_LibraryBookId",
                table: "tblBookIssue",
                column: "LibraryBookId");

            migrationBuilder.CreateIndex(
                name: "IX_tblBookIssue_StudentId",
                table: "tblBookIssue",
                column: "StudentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblBookIssue");

            migrationBuilder.DropTable(
                name: "tblLibraryBook");
        }
    }
}
