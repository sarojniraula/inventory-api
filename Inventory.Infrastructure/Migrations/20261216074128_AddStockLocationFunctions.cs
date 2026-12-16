using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStockLocationFunctions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            using var stream = typeof(AddStockLocationFunctions)
                .Assembly
                .GetManifestResourceStream(
                    "Migrations.Sql.AddStockLocationFunctions.sql")
                ?? throw new InvalidOperationException("SQL resource not found.");

            using var reader = new StreamReader(stream);

            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP FUNCTION IF EXISTS public.get_stock_location_by_id(bigint, bigint);
                DROP FUNCTION IF EXISTS public.get_stock_locations(bigint);
                DROP FUNCTION IF EXISTS public.create_stock_location(bigint, text);
                """);
        }
    }
}
