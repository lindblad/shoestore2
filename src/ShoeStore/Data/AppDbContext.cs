using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using ShoeStore.Models;

namespace ShoeStore.Data;

public class AppDbContext : DbContext
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<CustomerOrder> Orders => Set<CustomerOrder>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public static string DbPath => Path.Combine(AppContext.BaseDirectory, "shoestore.db");

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite($"Data Source={DbPath};Foreign Keys=True");
    }

    protected override void OnModelCreating(ModelBuilder b)
    {

        b.Entity<CustomerOrder>().HasKey(o => o.OrderID);
        b.Entity<OrderItem>().HasKey(oi => new { oi.OrderID, oi.ProductID });

        b.Entity<Product>().HasOne(p => p.Category).WithMany().HasForeignKey(p => p.CategoryID);
        b.Entity<Product>().HasOne(p => p.Manufacturer).WithMany().HasForeignKey(p => p.ManufacturerID);
        b.Entity<Product>().HasOne(p => p.Supplier).WithMany().HasForeignKey(p => p.SupplierID);
        b.Entity<Product>().HasOne(p => p.Unit).WithMany().HasForeignKey(p => p.UnitID);

        b.Entity<User>().HasOne(u => u.Role).WithMany(r => r.Users).HasForeignKey(u => u.RoleID);

        b.Entity<CustomerOrder>().HasOne(o => o.User).WithMany().HasForeignKey(o => o.UserID);
        b.Entity<OrderItem>().HasOne(oi => oi.Order).WithMany(o => o.Items).HasForeignKey(oi => oi.OrderID);
        b.Entity<OrderItem>().HasOne(oi => oi.Product).WithMany().HasForeignKey(oi => oi.ProductID);
    }
}
