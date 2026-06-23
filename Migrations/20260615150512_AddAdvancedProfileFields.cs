using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace havells_portal.Migrations
{
    /// <inheritdoc />
    public partial class AddAdvancedProfileFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "tblStudent",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "CGPA",
                table: "tblStudent",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "GuardianName",
                table: "tblStudent",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GuardianPhone",
                table: "tblStudent",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Section",
                table: "tblStudent",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "tblFaculty",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Designation",
                table: "tblFaculty",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmploymentType",
                table: "tblFaculty",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "JoiningDate",
                table: "tblFaculty",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Salary",
                table: "tblFaculty",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Specialization",
                table: "tblFaculty",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "tblStudent");

            migrationBuilder.DropColumn(
                name: "CGPA",
                table: "tblStudent");

            migrationBuilder.DropColumn(
                name: "GuardianName",
                table: "tblStudent");

            migrationBuilder.DropColumn(
                name: "GuardianPhone",
                table: "tblStudent");

            migrationBuilder.DropColumn(
                name: "Section",
                table: "tblStudent");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "tblFaculty");

            migrationBuilder.DropColumn(
                name: "Designation",
                table: "tblFaculty");

            migrationBuilder.DropColumn(
                name: "EmploymentType",
                table: "tblFaculty");

            migrationBuilder.DropColumn(
                name: "JoiningDate",
                table: "tblFaculty");

            migrationBuilder.DropColumn(
                name: "Salary",
                table: "tblFaculty");

            migrationBuilder.DropColumn(
                name: "Specialization",
                table: "tblFaculty");
        }
    }
}
