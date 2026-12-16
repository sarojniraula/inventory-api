using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOrganizationFunctions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            using var stream = typeof(AddOrganizationFunctions)
                .Assembly
                .GetManifestResourceStream(
                    "Migrations.Sql.AddOrganizationFunctions.sql")
                ?? throw new InvalidOperationException("SQL resource not found.");

            using var reader = new StreamReader(stream);

            migrationBuilder.Sql(reader.ReadToEnd());
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP FUNCTION IF EXISTS public.get_organization_by_id(bigint);
                DROP FUNCTION IF EXISTS public.create_organization(text);
                """);
        }
    }
}
