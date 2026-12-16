using Microsoft.EntityFrameworkCore;
using Inventory.BusinessLayer.Entities;

namespace Inventory.Infrastructure.Data;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(
        DbContextOptions<InventoryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockLocation> StockLocations => Set<StockLocation>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasIndex(p => new { p.OrganizationId, p.Sku })
            .IsUnique();

        modelBuilder.Entity<InventoryItem>()
            .HasIndex(i => new { i.ProductId, i.StockLocationId })
            .IsUnique();

        modelBuilder.Entity<InventoryItem>()
            .ToTable(t =>
            {
                t.HasCheckConstraint("CK_Inventory_Quantity",
                    "\"Quantity\" >= 0");

                t.HasCheckConstraint("CK_Inventory_ReservedQuantity",
                    "\"ReservedQuantity\" >= 0");

                t.HasCheckConstraint("CK_Inventory_Availability",
                    "\"ReservedQuantity\" <= \"Quantity\"");
            });

        modelBuilder.Entity<Reservation>()
            .ToTable(t =>
            {
                t.HasCheckConstraint("CK_Reservation_Quantity",
                    "\"Quantity\" > 0");
            });
    }
}