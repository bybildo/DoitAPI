using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeMemoTypeToTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MemorizationType",
                table: "UserLessonSettings");

            migrationBuilder.AddColumn<DateOnly>(
                name: "Deadline",
                table: "UserLessonSettings",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Deadline",
                table: "UserLessonSettings");

            migrationBuilder.AddColumn<int>(
                name: "MemorizationType",
                table: "UserLessonSettings",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
