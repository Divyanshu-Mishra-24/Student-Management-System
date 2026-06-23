using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace havells_portal.Migrations
{
    /// <inheritdoc />
    public partial class AddDepartmentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "tblStudent",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "tblFaculty",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tblDepartment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDepartment", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblStudent_DepartmentId",
                table: "tblStudent",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblFaculty_DepartmentId",
                table: "tblFaculty",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblDepartment_Code",
                table: "tblDepartment",
                column: "Code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tblFaculty_tblDepartment_DepartmentId",
                table: "tblFaculty",
                column: "DepartmentId",
                principalTable: "tblDepartment",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_tblStudent_tblDepartment_DepartmentId",
                table: "tblStudent",
                column: "DepartmentId",
                principalTable: "tblDepartment",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblFaculty_tblDepartment_DepartmentId",
                table: "tblFaculty");

            migrationBuilder.DropForeignKey(
                name: "FK_tblStudent_tblDepartment_DepartmentId",
                table: "tblStudent");

            migrationBuilder.DropTable(
                name: "tblDepartment");

            migrationBuilder.DropIndex(
                name: "IX_tblStudent_DepartmentId",
                table: "tblStudent");

            migrationBuilder.DropIndex(
                name: "IX_tblFaculty_DepartmentId",
                table: "tblFaculty");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "tblStudent");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "tblFaculty");
        }
    }
}
