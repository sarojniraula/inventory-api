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
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasIndex(p => new { p.OrganizationId, p.Sku })
            .IsUnique();

        modelBuilder.Entity<InventoryItem>()
            .HasIndex(i => new { i.OrganizationId, i.ProductId, i.StockLocationId })
            .IsUnique();

        modelBuilder.Entity<StockMovement>()
            .HasIndex(s => new { s.OrganizationId, s.CreatedAt });

        modelBuilder.Entity<InventoryItem>()
            .HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => new { i.OrganizationId, i.ProductId })
            .HasPrincipalKey(p => new { p.OrganizationId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InventoryItem>()
            .HasOne(i => i.StockLocation)
            .WithMany()
            .HasForeignKey(i => new { i.OrganizationId, i.StockLocationId })
            .HasPrincipalKey(s => new { s.OrganizationId, s.Id })
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.InventoryItem)
            .WithMany()
            .HasForeignKey(r => new { r.OrganizationId, r.InventoryItemId })
            .HasPrincipalKey(i => new { i.OrganizationId, i.Id })
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StockMovement>()
            .HasOne(s => s.InventoryItem)
            .WithMany()
            .HasForeignKey(s => new { s.OrganizationId, s.InventoryItemId })
            .HasPrincipalKey(i => new { i.OrganizationId, i.Id })
            .OnDelete(DeleteBehavior.Restrict);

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

        modelBuilder.Entity<StockMovement>()
            .ToTable(t =>
            {
                t.HasCheckConstraint("CK_StockMovement_QuantityChange",
                    "\"QuantityChange\" <> 0");

                t.HasCheckConstraint("CK_StockMovement_BalanceAfter",
                    "\"BalanceAfter\" >= 0");

                t.HasCheckConstraint("CK_StockMovement_Reason",
                    "\"Reason\" IN (100, 200, 300, 400, 500, 600, 601, 700, 800, 900)");
            });
    }
}