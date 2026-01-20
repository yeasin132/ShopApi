using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Data; // CORRECTED NAMESPACE

public class ApplicationDbContext : IdentityDbContext<ApplicationUser> // CORRECTED INHERITANCE
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // DbSets from your old ShopApiDbContext
    public DbSet<InventoryItem> InventoryItems { get; set; } = null!; // CORRECTED NULLABILITY
    public DbSet<Customer> Customers { get; set; } = null!; // CORRECTED NULLABILITY
    public DbSet<Bill> Bills { get; set; } = null!; // CORRECTED NULLABILITY
    public DbSet<BillItem> BillItems { get; set; } = null!; // CORRECTED NULLABILITY

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ensure the ProductId column maps to decimal(18,2)
        modelBuilder.Entity<InventoryItem>(b =>
        {
            b.HasIndex(i => i.ProductId).IsUnique();

            b.Property(i => i.ProductId)
             .HasColumnType("decimal(18,2)")
             .HasPrecision(18,2);
        });

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "John Doe", Email = "john.doe@example.com", Phone = "123-456-7890" },
            new Customer { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com", Phone = "098-765-4321" }
        );

        modelBuilder.Entity<InventoryItem>().HasData(
            new InventoryItem { Id = 1, ProductId = 101m, ProductName = "Laptop Pro", StockAvailable = 15m, RecordStock = 1200.00m, PricePerPiece = 1200.00m },
            new InventoryItem { Id = 2, ProductId = 102m, ProductName = "Wireless Mouse", StockAvailable = 50m, RecordStock = 25.50m, PricePerPiece = 25.50m },
            new InventoryItem { Id = 3, ProductId = 103m, ProductName = "Mechanical Keyboard", StockAvailable = 30m, RecordStock = 75.00m, PricePerPiece = 75.00m },
            new InventoryItem { Id = 4, ProductId = 104m, ProductName = "4K Monitor", StockAvailable = 8m, RecordStock = 450.00m, PricePerPiece = 450.00m }
        );
    }
}