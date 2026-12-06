using DarkKitchen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.DataAccess;

public class DarkKitchenContext(DbContextOptions<DarkKitchenContext> options)
    : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Promotion> Promotions { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderProduct> OrderProducts { get; set; }
    public DbSet<DeliveryType> DeliveryTypes { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<DeliveryType>()
            .Property(d => d.Cost)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .OwnsOne(o => o.Address);

        modelBuilder.Entity<Order>()
            .HasMany(o => o.Products)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Order>()
            .HasMany(o => o.Promotions)
            .WithMany();

        modelBuilder.Entity<Promotion>()
            .HasMany(p => p.Products)
            .WithMany();

        modelBuilder.Entity<Order>()
            .HasOne(o => o.DeliveryType)
            .WithMany()
            .HasForeignKey(o => o.DeliveryTypeId);
    }
}
