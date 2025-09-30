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

        modelBuilder.Entity<InventoryItem>()
            .HasIndex(i => i.ProductId)
            .IsUnique();

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "John Doe", Email = "john.doe@example.com", Phone = "123-456-7890" },
            new Customer { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com", Phone = "098-765-4321" }
        );

        modelBuilder.Entity<InventoryItem>().HasData(
            new InventoryItem { Id = 1, ProductId = 101, ProductName = "Laptop Pro", StockAvailable = 15, RecordStock = 1200.00m },
            new InventoryItem { Id = 2, ProductId = 102, ProductName = "Wireless Mouse", StockAvailable = 50, RecordStock = 25.50m },
            new InventoryItem { Id = 3, ProductId = 103, ProductName = "Mechanical Keyboard", StockAvailable = 30, RecordStock = 75.00m },
            new InventoryItem { Id = 4, ProductId = 104, ProductName = "4K Monitor", StockAvailable = 8, RecordStock = 450.00m }
        );
    }
}