using FreshFork.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshFork.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<FoodItem> FoodItems => Set<FoodItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(e =>
        {
            e.HasIndex(c => c.Slug).IsUnique();
            e.HasMany(c => c.Foods)
             .WithOne(f => f.Category)
             .HasForeignKey(f => f.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FoodItem>(e =>
        {
            e.HasIndex(f => f.Name);
            e.Property(f => f.Price).HasColumnType("TEXT"); // SQLite decimal
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.HasIndex(c => c.PhoneNumber);
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.HasIndex(o => o.OrderNumber).IsUnique();
            e.Property(o => o.Subtotal).HasColumnType("TEXT");
            e.Property(o => o.TaxAmount).HasColumnType("TEXT");
            e.Property(o => o.DeliveryCharge).HasColumnType("TEXT");
            e.Property(o => o.TotalAmount).HasColumnType("TEXT");
            e.HasMany(o => o.Items)
             .WithOne(i => i.Order)
             .HasForeignKey(i => i.OrderId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(e =>
        {
            e.Property(i => i.UnitPrice).HasColumnType("TEXT");
            e.HasOne(i => i.FoodItem)
             .WithMany(f => f.OrderItems)
             .HasForeignKey(i => i.FoodItemId)
             .OnDelete(DeleteBehavior.SetNull);
        });
    }
}