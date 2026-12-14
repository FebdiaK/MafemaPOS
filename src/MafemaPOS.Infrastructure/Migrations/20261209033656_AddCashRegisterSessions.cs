using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MafemaPOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCashRegisterSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CashRegisterSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OpenedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    OpeningCash = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    OpeningNotes = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true),
                    ClosedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ExpectedCashAtClose = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true),
                    CountedCashAtClose = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true),
                    Difference = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true),
                    ClosingNotes = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashRegisterSessions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CashRegisterSessions_ClosedAt",
                table: "CashRegisterSessions",
                column: "ClosedAt",
                unique: true,
                filter: "ClosedAt IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CashRegisterSessions");
        }
    }
}
