using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryItemFunctions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            using var stream = typeof(AddInventoryItemFunctions)
                .Assembly
                .GetManifestResourceStream(
                    "Migrations.Sql.AddInventoryItemFunctions.sql")
                ?? throw new InvalidOperationException("SQL resource not found.");

            using var reader = new StreamReader(stream);

            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP FUNCTION IF EXISTS public.get_inventory_item_by_id(bigint, bigint);
                DROP FUNCTION IF EXISTS public.get_inventory_item_by_product_and_location(bigint, bigint, bigint);
                DROP FUNCTION IF EXISTS public.create_inventory_item(bigint, bigint, bigint);
                """);
        }
    }
}
