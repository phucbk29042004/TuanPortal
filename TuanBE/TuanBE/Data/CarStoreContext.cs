using Microsoft.EntityFrameworkCore;
using TuanBE.Models.Entities;

namespace TuanBE.Data;

public class CarStoreContext : DbContext
{
    public CarStoreContext(DbContextOptions<CarStoreContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Car>(builder =>
        {
            builder.Property(c => c.Price).HasColumnType("decimal(18,2)");
            builder.Property(c => c.CreatedAt).HasDefaultValueSql("sysutcdatetime()");
            builder.Property(c => c.MileageKm).HasDefaultValue(0);
            builder.Property(c => c.IsFeatured).HasDefaultValue(false);
            builder.Property(c => c.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Cart>(builder =>
        {
            builder.HasIndex(c => c.UserId).IsUnique();
            builder.Property(c => c.CreatedAt).HasDefaultValueSql("sysutcdatetime()");
        });

        modelBuilder.Entity<CartItem>(builder =>
        {
            builder.HasIndex(ci => new { ci.CartId, ci.CarId }).IsUnique();
            builder.Property(ci => ci.UnitPrice).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Order>(builder =>
        {
            builder.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
            builder.Property(o => o.Status).HasDefaultValue("Pending");
            builder.Property(o => o.CreatedAt).HasDefaultValueSql("sysutcdatetime()");
        });

        modelBuilder.Entity<OrderItem>(builder =>
        {
            builder.Property(oi => oi.UnitPrice).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Payment>(builder =>
        {
            builder.HasIndex(p => p.OrderId).IsUnique();
            builder.Property(p => p.Amount).HasColumnType("decimal(18,2)");
            builder.Property(p => p.Status).HasDefaultValue("Initiated");
        });

        modelBuilder.Entity<User>(builder =>
        {
            builder.HasIndex(u => u.Email).IsUnique();
            builder.Property(u => u.Role).HasMaxLength(20).HasDefaultValue("User");
            builder.Property(u => u.CreatedAt).HasDefaultValueSql("sysutcdatetime()");
        });
    }
}

