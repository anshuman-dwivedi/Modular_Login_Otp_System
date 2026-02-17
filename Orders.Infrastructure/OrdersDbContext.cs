using Microsoft.EntityFrameworkCore;
using Orders.Domain;

namespace Orders.Infrastructure;

public class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options)
        : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(builder =>
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.ProductName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(o => o.Price)
                   .HasColumnType("decimal(18,2)");

            builder.Property(o => o.CreatedBy)
                   .IsRequired();
            builder.Property(o => o.RowVersion).IsRowVersion();
        });
    }
}
