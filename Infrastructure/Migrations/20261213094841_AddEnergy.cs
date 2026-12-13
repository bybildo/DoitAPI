using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEnergy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultDailyQuota",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "CurrentQuota",
                table: "UserLessonSettings");

            migrationBuilder.RenameColumn(
                name: "DailyQuota",
                table: "UserLessonSettings",
                newName: "DailyEnergy");

            migrationBuilder.AddColumn<double>(
                name: "CurrentEnergy",
                table: "UserSettings",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "DailyEnergy",
                table: "UserSettings",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "EnergyUpdatedAt",
                table: "UserSettings",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnergyIgnoredAlways",
                table: "UserSettings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnergyIgnoredToday",
                table: "UserSettings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsShowTimeNextSession",
                table: "UserSettings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastFsrsStudiedAt",
                table: "UserSettings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnergyIgnored",
                table: "UserLessonSettings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastFsrsStudiedAt",
                table: "UserLessonSettings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastStudiedAt",
                table: "UserLessonSettings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UserLessonActivities",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    LessonId = table.Column<long>(type: "bigint", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    SessionCount = table.Column<int>(type: "integer", nullable: false),
                    EnergySpent = table.Column<double>(type: "double precision", nullable: false),
                    NewCardsCount = table.Column<int>(type: "integer", nullable: false),
                    ReviewedCardsCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLessonActivities", x => new { x.UserId, x.LessonId, x.Date });
                    table.ForeignKey(
                        name: "FK_UserLessonActivities_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "Lessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserLessonActivities_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserLessonActivities_LessonId",
                table: "UserLessonActivities",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLessonActivities_UserId_Date",
                table: "UserLessonActivities",
                columns: new[] { "UserId", "Date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserLessonActivities");

            migrationBuilder.DropColumn(
                name: "CurrentEnergy",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "DailyEnergy",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "EnergyUpdatedAt",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "IsEnergyIgnoredAlways",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "IsEnergyIgnoredToday",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "IsShowTimeNextSession",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "LastFsrsStudiedAt",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "IsEnergyIgnored",
                table: "UserLessonSettings");

            migrationBuilder.DropColumn(
                name: "LastFsrsStudiedAt",
                table: "UserLessonSettings");

            migrationBuilder.DropColumn(
                name: "LastStudiedAt",
                table: "UserLessonSettings");

            migrationBuilder.RenameColumn(
                name: "DailyEnergy",
                table: "UserLessonSettings",
                newName: "DailyQuota");

            migrationBuilder.AddColumn<int>(
                name: "DefaultDailyQuota",
                table: "UserSettings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "CurrentQuota",
                table: "UserLessonSettings",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
