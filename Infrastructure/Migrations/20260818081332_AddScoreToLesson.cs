using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddScoreToLesson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserLessonSettings_LessonId",
                table: "UserLessonSettings");

            migrationBuilder.AddColumn<int>(
                name: "AllTimeScore",
                table: "Lessons",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TrendingScore",
                table: "Lessons",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_UserLessonSettings_LessonId_OpenedAt",
                table: "UserLessonSettings",
                columns: new[] { "LessonId", "OpenedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserLessonSettings_LessonId_OpenedAt",
                table: "UserLessonSettings");

            migrationBuilder.DropColumn(
                name: "AllTimeScore",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "TrendingScore",
                table: "Lessons");

            migrationBuilder.CreateIndex(
                name: "IX_UserLessonSettings_LessonId",
                table: "UserLessonSettings",
                column: "LessonId");
        }
    }
}
