using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCardsCountToLessonTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CollectionCards_Collections_CollectionId",
                table: "CollectionCards");

            migrationBuilder.DropForeignKey(
                name: "FK_CollectionCards_Lessons_LessonId",
                table: "CollectionCards");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CollectionCards",
                table: "CollectionCards");

            migrationBuilder.RenameTable(
                name: "CollectionCards",
                newName: "CollectionLessons");

            migrationBuilder.RenameIndex(
                name: "IX_CollectionCards_LessonId",
                table: "CollectionLessons",
                newName: "IX_CollectionLessons_LessonId");

            migrationBuilder.AddColumn<int>(
                name: "CardsCount",
                table: "Lessons",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CollectionLessons",
                table: "CollectionLessons",
                columns: new[] { "CollectionId", "LessonId" });

            migrationBuilder.AddForeignKey(
                name: "FK_CollectionLessons_Collections_CollectionId",
                table: "CollectionLessons",
                column: "CollectionId",
                principalTable: "Collections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CollectionLessons_Lessons_LessonId",
                table: "CollectionLessons",
                column: "LessonId",
                principalTable: "Lessons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CollectionLessons_Collections_CollectionId",
                table: "CollectionLessons");

            migrationBuilder.DropForeignKey(
                name: "FK_CollectionLessons_Lessons_LessonId",
                table: "CollectionLessons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CollectionLessons",
                table: "CollectionLessons");

            migrationBuilder.DropColumn(
                name: "CardsCount",
                table: "Lessons");

            migrationBuilder.RenameTable(
                name: "CollectionLessons",
                newName: "CollectionCards");

            migrationBuilder.RenameIndex(
                name: "IX_CollectionLessons_LessonId",
                table: "CollectionCards",
                newName: "IX_CollectionCards_LessonId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CollectionCards",
                table: "CollectionCards",
                columns: new[] { "CollectionId", "LessonId" });

            migrationBuilder.AddForeignKey(
                name: "FK_CollectionCards_Collections_CollectionId",
                table: "CollectionCards",
                column: "CollectionId",
                principalTable: "Collections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CollectionCards_Lessons_LessonId",
                table: "CollectionCards",
                column: "LessonId",
                principalTable: "Lessons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
