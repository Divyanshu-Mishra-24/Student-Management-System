using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace havells_portal.Migrations
{
    /// <inheritdoc />
    public partial class AddBatchTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BatchId",
                table: "tblStudent",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tblBatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBatch", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblStudent_BatchId",
                table: "tblStudent",
                column: "BatchId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblStudent_tblBatch_BatchId",
                table: "tblStudent",
                column: "BatchId",
                principalTable: "tblBatch",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblStudent_tblBatch_BatchId",
                table: "tblStudent");

            migrationBuilder.DropTable(
                name: "tblBatch");

            migrationBuilder.DropIndex(
                name: "IX_tblStudent_BatchId",
                table: "tblStudent");

            migrationBuilder.DropColumn(
                name: "BatchId",
                table: "tblStudent");
        }
    }
}
