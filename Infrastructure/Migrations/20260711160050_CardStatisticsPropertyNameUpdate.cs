using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CardStatisticsPropertyNameUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Reps",
                table: "CardStatistics",
                newName: "Step");

            migrationBuilder.RenameColumn(
                name: "Lapses",
                table: "CardStatistics",
                newName: "IncorrectAnswer");

            migrationBuilder.AddColumn<int>(
                name: "Step",
                table: "ReviewLogs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CorrectAnswer",
                table: "CardStatistics",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Step",
                table: "ReviewLogs");

            migrationBuilder.DropColumn(
                name: "CorrectAnswer",
                table: "CardStatistics");

            migrationBuilder.RenameColumn(
                name: "Step",
                table: "CardStatistics",
                newName: "Reps");

            migrationBuilder.RenameColumn(
                name: "IncorrectAnswer",
                table: "CardStatistics",
                newName: "Lapses");
        }
    }
}
