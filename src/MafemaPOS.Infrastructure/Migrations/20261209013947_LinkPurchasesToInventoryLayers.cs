using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MafemaPOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class LinkPurchasesToInventoryLayers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PurchaseDetailId",
                table: "InventoryLayers",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLayers_PurchaseDetailId",
                table: "InventoryLayers",
                column: "PurchaseDetailId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryLayers_PurchaseDetails_PurchaseDetailId",
                table: "InventoryLayers",
                column: "PurchaseDetailId",
                principalTable: "PurchaseDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryLayers_PurchaseDetails_PurchaseDetailId",
                table: "InventoryLayers");

            migrationBuilder.DropIndex(
                name: "IX_InventoryLayers_PurchaseDetailId",
                table: "InventoryLayers");

            migrationBuilder.DropColumn(
                name: "PurchaseDetailId",
                table: "InventoryLayers");
        }
    }
}
