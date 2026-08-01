using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDraftTableCardFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Le_Users_UserId",
                table: "Le");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Le",
                table: "Le");

            migrationBuilder.RenameTable(
                name: "Le",
                newName: "LessonDrafts");

            migrationBuilder.RenameIndex(
                name: "IX_Le_UserId",
                table: "LessonDrafts",
                newName: "IX_LessonDrafts_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Le_CreatedAt",
                table: "LessonDrafts",
                newName: "IX_LessonDrafts_CreatedAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LessonDrafts",
                table: "LessonDrafts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LessonDrafts_Users_UserId",
                table: "LessonDrafts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LessonDrafts_Users_UserId",
                table: "LessonDrafts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LessonDrafts",
                table: "LessonDrafts");

            migrationBuilder.RenameTable(
                name: "LessonDrafts",
                newName: "Le");

            migrationBuilder.RenameIndex(
                name: "IX_LessonDrafts_UserId",
                table: "Le",
                newName: "IX_Le_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_LessonDrafts_CreatedAt",
                table: "Le",
                newName: "IX_Le_CreatedAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Le",
                table: "Le",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Le_Users_UserId",
                table: "Le",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
