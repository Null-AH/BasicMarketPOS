using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Migrations
{
    /// <inheritdoc />
    public partial class AddedMarketBillAndBillItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MarketItems",
                table: "MarketItems");

            migrationBuilder.RenameTable(
                name: "MarketItems",
                newName: "MarketItem");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MarketItem",
                table: "MarketItem",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MarketItem",
                table: "MarketItem");

            migrationBuilder.RenameTable(
                name: "MarketItem",
                newName: "MarketItems");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MarketItems",
                table: "MarketItems",
                column: "Id");
        }
    }
}
