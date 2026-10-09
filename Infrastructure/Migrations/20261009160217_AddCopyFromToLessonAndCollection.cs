using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCopyFromToLessonAndCollection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CopyFromId",
                table: "Lessons",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "CopyFromId",
                table: "Collections",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_CopyFromId",
                table: "Lessons",
                column: "CopyFromId");

            migrationBuilder.CreateIndex(
                name: "IX_Collections_CopyFromId",
                table: "Collections",
                column: "CopyFromId");

            migrationBuilder.AddForeignKey(
                name: "FK_Collections_Collections_CopyFromId",
                table: "Collections",
                column: "CopyFromId",
                principalTable: "Collections",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_Lessons_CopyFromId",
                table: "Lessons",
                column: "CopyFromId",
                principalTable: "Lessons",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Collections_Collections_CopyFromId",
                table: "Collections");

            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_Lessons_CopyFromId",
                table: "Lessons");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_CopyFromId",
                table: "Lessons");

            migrationBuilder.DropIndex(
                name: "IX_Collections_CopyFromId",
                table: "Collections");

            migrationBuilder.DropColumn(
                name: "CopyFromId",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "CopyFromId",
                table: "Collections");
        }
    }
}
