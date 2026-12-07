using Microsoft.EntityFrameworkCore;
using Orders.Api.Entities;

namespace Orders.Api.Data;

public sealed class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customers", "dbo");
            entity.HasKey(e => e.CustomerId);
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.FullName).HasColumnName("full_name").HasColumnType("nvarchar(200)");
            entity.Property(e => e.Email).HasColumnName("email").HasColumnType("nvarchar(320)");
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasColumnType("bit");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("orders", "dbo");
            entity.HasKey(e => e.OrderId);
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.Status).HasColumnName("status").HasColumnType("nvarchar(32)");
            entity.Property(e => e.TotalAmount).HasColumnName("total_amount").HasColumnType("decimal(12,2)");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}
