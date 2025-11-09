using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Present.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Ta3dil : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Records_Sessions_AttendenceSessionId",
                table: "Records");

            migrationBuilder.DropForeignKey(
                name: "FK_Records_Sessions_SessionId",
                table: "Records");

            migrationBuilder.DropIndex(
                name: "IX_Records_AttendenceSessionId",
                table: "Records");

            migrationBuilder.DropColumn(
                name: "AttendenceSessionId",
                table: "Records");

            migrationBuilder.AddForeignKey(
                name: "FK_Records_Sessions_SessionId",
                table: "Records",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Records_Sessions_SessionId",
                table: "Records");

            migrationBuilder.AddColumn<int>(
                name: "AttendenceSessionId",
                table: "Records",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Records_AttendenceSessionId",
                table: "Records",
                column: "AttendenceSessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Records_Sessions_AttendenceSessionId",
                table: "Records",
                column: "AttendenceSessionId",
                principalTable: "Sessions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Records_Sessions_SessionId",
                table: "Records",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
