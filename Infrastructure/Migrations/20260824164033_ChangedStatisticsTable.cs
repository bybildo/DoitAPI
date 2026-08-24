using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangedStatisticsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "CardId",
                table: "CardStatistics",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "DefinitionId",
                table: "CardStatistics",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "TermId",
                table: "CardStatistics",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CardStatistics_DefinitionId",
                table: "CardStatistics",
                column: "DefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_CardStatistics_Global_Unique",
                table: "CardStatistics",
                columns: new[] { "UserId", "TermId", "DefinitionId" },
                unique: true,
                filter: "\"TermId\" IS NOT NULL AND \"DefinitionId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CardStatistics_Local_Unique",
                table: "CardStatistics",
                columns: new[] { "UserId", "CardId" },
                unique: true,
                filter: "\"CardId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CardStatistics_TermId",
                table: "CardStatistics",
                column: "TermId");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardStatistics_Collocations_DefinitionId",
                table: "CardStatistics");

            migrationBuilder.DropForeignKey(
                name: "FK_CardStatistics_Collocations_TermId",
                table: "CardStatistics");

            migrationBuilder.DropIndex(
                name: "IX_CardStatistics_DefinitionId",
                table: "CardStatistics");

            migrationBuilder.DropIndex(
                name: "IX_CardStatistics_Global_Unique",
                table: "CardStatistics");

            migrationBuilder.DropIndex(
                name: "IX_CardStatistics_Local_Unique",
                table: "CardStatistics");

            migrationBuilder.DropIndex(
                name: "IX_CardStatistics_TermId",
                table: "CardStatistics");

            migrationBuilder.DropColumn(
                name: "DefinitionId",
                table: "CardStatistics");

            migrationBuilder.DropColumn(
                name: "TermId",
                table: "CardStatistics");

            migrationBuilder.AlterColumn<long>(
                name: "CardId",
                table: "CardStatistics",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);
        }
    }
}
