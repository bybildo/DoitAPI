using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixStatisticsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardStatistics_Collocations_DefinitionId",
                table: "CardStatistics");

            migrationBuilder.DropForeignKey(
                name: "FK_CardStatistics_Collocations_TermId",
                table: "CardStatistics");

            migrationBuilder.AddForeignKey(
                name: "FK_CardStatistics_Collocations_DefinitionId",
                table: "CardStatistics",
                column: "DefinitionId",
                principalTable: "Collocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_CardStatistics_Collocations_TermId",
                table: "CardStatistics",
                column: "TermId",
                principalTable: "Collocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardStatistics_Collocations_DefinitionId",
                table: "CardStatistics");

            migrationBuilder.DropForeignKey(
                name: "FK_CardStatistics_Collocations_TermId",
                table: "CardStatistics");

            migrationBuilder.AddForeignKey(
                name: "FK_CardStatistics_Collocations_DefinitionId",
                table: "CardStatistics",
                column: "DefinitionId",
                principalTable: "Collocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CardStatistics_Collocations_TermId",
                table: "CardStatistics",
                column: "TermId",
                principalTable: "Collocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
