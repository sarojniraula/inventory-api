using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inventory.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStockMovementsAndTenantConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryItems_Products_ProductId",
                table: "InventoryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryItems_StockLocations_StockLocationId",
                table: "InventoryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_InventoryItems_InventoryItemId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_StockLocations_OrganizationId",
                table: "StockLocations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_InventoryItemId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_InventoryItems_ProductId_StockLocationId",
                table: "InventoryItems");

            migrationBuilder.DropIndex(
                name: "IX_InventoryItems_StockLocationId",
                table: "InventoryItems");

            migrationBuilder.AddColumn<long>(
                name: "OrganizationId",
                table: "Reservations",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OrganizationId",
                table: "InventoryItems",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_StockLocations_OrganizationId_Id",
                table: "StockLocations",
                columns: new[] { "OrganizationId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Products_OrganizationId_Id",
                table: "Products",
                columns: new[] { "OrganizationId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_InventoryItems_OrganizationId_Id",
                table: "InventoryItems",
                columns: new[] { "OrganizationId", "Id" });

            migrationBuilder.CreateTable(
                name: "StockMovements",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: false),
                    InventoryItemId = table.Column<long>(type: "bigint", nullable: false),
                    QuantityChange = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<int>(type: "integer", nullable: false),
                    BalanceAfter = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockMovements", x => x.Id);
                    table.CheckConstraint("CK_StockMovement_BalanceAfter", "\"BalanceAfter\" >= 0");
                    table.CheckConstraint("CK_StockMovement_QuantityChange", "\"QuantityChange\" <> 0");
                    table.CheckConstraint("CK_StockMovement_Reason", "\"Reason\" IN (100, 200, 300, 400, 500, 600, 601, 700, 800, 900)");
                    table.ForeignKey(
                        name: "FK_StockMovements_InventoryItems_OrganizationId_InventoryItemId",
                        columns: x => new { x.OrganizationId, x.InventoryItemId },
                        principalTable: "InventoryItems",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_OrganizationId_InventoryItemId",
                table: "Reservations",
                columns: new[] { "OrganizationId", "InventoryItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_OrganizationId_ProductId_StockLocationId",
                table: "InventoryItems",
                columns: new[] { "OrganizationId", "ProductId", "StockLocationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_OrganizationId_StockLocationId",
                table: "InventoryItems",
                columns: new[] { "OrganizationId", "StockLocationId" });

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_OrganizationId_CreatedAt",
                table: "StockMovements",
                columns: new[] { "OrganizationId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_OrganizationId_InventoryItemId",
                table: "StockMovements",
                columns: new[] { "OrganizationId", "InventoryItemId" });

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryItems_Products_OrganizationId_ProductId",
                table: "InventoryItems",
                columns: new[] { "OrganizationId", "ProductId" },
                principalTable: "Products",
                principalColumns: new[] { "OrganizationId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryItems_StockLocations_OrganizationId_StockLocationId",
                table: "InventoryItems",
                columns: new[] { "OrganizationId", "StockLocationId" },
                principalTable: "StockLocations",
                principalColumns: new[] { "OrganizationId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_InventoryItems_OrganizationId_InventoryItemId",
                table: "Reservations",
                columns: new[] { "OrganizationId", "InventoryItemId" },
                principalTable: "InventoryItems",
                principalColumns: new[] { "OrganizationId", "Id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryItems_Products_OrganizationId_ProductId",
                table: "InventoryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryItems_StockLocations_OrganizationId_StockLocationId",
                table: "InventoryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_InventoryItems_OrganizationId_InventoryItemId",
                table: "Reservations");

            migrationBuilder.DropTable(
                name: "StockMovements");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_StockLocations_OrganizationId_Id",
                table: "StockLocations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_OrganizationId_InventoryItemId",
                table: "Reservations");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Products_OrganizationId_Id",
                table: "Products");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_InventoryItems_OrganizationId_Id",
                table: "InventoryItems");

            migrationBuilder.DropIndex(
                name: "IX_InventoryItems_OrganizationId_ProductId_StockLocationId",
                table: "InventoryItems");

            migrationBuilder.DropIndex(
                name: "IX_InventoryItems_OrganizationId_StockLocationId",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "InventoryItems");

            migrationBuilder.CreateIndex(
                name: "IX_StockLocations_OrganizationId",
                table: "StockLocations",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_InventoryItemId",
                table: "Reservations",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_ProductId_StockLocationId",
                table: "InventoryItems",
                columns: new[] { "ProductId", "StockLocationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_StockLocationId",
                table: "InventoryItems",
                column: "StockLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryItems_Products_ProductId",
                table: "InventoryItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryItems_StockLocations_StockLocationId",
                table: "InventoryItems",
                column: "StockLocationId",
                principalTable: "StockLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_InventoryItems_InventoryItemId",
                table: "Reservations",
                column: "InventoryItemId",
                principalTable: "InventoryItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
