using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSubscribeCollection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserCollectionSubscriptions",
                table: "UserCollectionSubscriptions");

            migrationBuilder.AlterColumn<long>(
                name: "ParentCollectionId",
                table: "UserCollectionSubscriptions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserCollectionSubscriptions",
                table: "UserCollectionSubscriptions",
                columns: new[] { "UserId", "CollectionId", "ParentCollectionId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserCollectionSubscriptions",
                table: "UserCollectionSubscriptions");

            migrationBuilder.AlterColumn<long>(
                name: "ParentCollectionId",
                table: "UserCollectionSubscriptions",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserCollectionSubscriptions",
                table: "UserCollectionSubscriptions",
                columns: new[] { "UserId", "CollectionId" });
        }
    }
}
