using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MafemaPOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSaleDetailAllocations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SaleDetailAllocations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SaleDetailId = table.Column<int>(type: "INTEGER", nullable: false),
                    InventoryLayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<decimal>(type: "TEXT", precision: 18, scale: 3, nullable: false),
                    UnitCostPrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleDetailAllocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaleDetailAllocations_InventoryLayers_InventoryLayerId",
                        column: x => x.InventoryLayerId,
                        principalTable: "InventoryLayers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleDetailAllocations_SaleDetails_SaleDetailId",
                        column: x => x.SaleDetailId,
                        principalTable: "SaleDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SaleDetailAllocations_InventoryLayerId",
                table: "SaleDetailAllocations",
                column: "InventoryLayerId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleDetailAllocations_SaleDetailId",
                table: "SaleDetailAllocations",
                column: "SaleDetailId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaleDetailAllocations");
        }
    }
}
