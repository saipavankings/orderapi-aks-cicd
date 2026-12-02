using Microsoft.EntityFrameworkCore;
using OrderApi.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace OrderApi.Data;

public class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(order => order.CustomerName)
                .HasMaxLength(200);

            entity.Property(order => order.ProductName)
                .HasMaxLength(200);

            entity.Property(order => order.Price)
                .HasPrecision(18, 2);

            entity.Property(order => order.Status)
                .HasConversion<string>()
                .HasMaxLength(50);
        });
    }
}