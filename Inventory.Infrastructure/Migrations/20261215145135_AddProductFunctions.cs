using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductFunctions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            using var stream = typeof(AddProductFunctions)
                .Assembly
                .GetManifestResourceStream(
                    "Migrations.Sql.AddProductFunctions.sql")
                ?? throw new InvalidOperationException("SQL resource not found.");

            using var reader = new StreamReader(stream);

            migrationBuilder.Sql(reader.ReadToEnd());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP FUNCTION IF EXISTS public.get_product_by_id(bigint, bigint);
                DROP FUNCTION IF EXISTS public.get_product_by_sku(bigint, text);
                DROP FUNCTION IF EXISTS public.create_product(bigint, text, text);
                """);
        }
    }
}
