using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ShoeStore.Data;
using ShoeStore.Models;

namespace ShoeStore.Services;

public class ShopRepository
{
    public User? Authenticate(string login, string password)
    {
        using var db = new AppDbContext();
        return db.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.Login == login && u.Password == password);
    }

    public List<Product> GetProducts()
    {
        using var db = new AppDbContext();
        return db.Products
            .Include(p => p.Category)
            .Include(p => p.Manufacturer)
            .Include(p => p.Supplier)
            .Include(p => p.Unit)
            .AsNoTracking()
            .OrderBy(p => p.ProductID)
            .ToList();
    }

    public List<Category> GetCategories()
    {
        using var db = new AppDbContext();
        return db.Categories.AsNoTracking().OrderBy(c => c.CategoryName).ToList();
    }

    public List<Manufacturer> GetManufacturers()
    {
        using var db = new AppDbContext();
        return db.Manufacturers.AsNoTracking().OrderBy(m => m.ManufacturerName).ToList();
    }

    public List<Supplier> GetSuppliers()
    {
        using var db = new AppDbContext();
        return db.Suppliers.AsNoTracking().OrderBy(s => s.SupplierName).ToList();
    }

    public List<Unit> GetUnits()
    {
        using var db = new AppDbContext();
        return db.Units.AsNoTracking().OrderBy(u => u.UnitName).ToList();
    }

    public List<CustomerOrder> GetOrders()
    {
        using var db = new AppDbContext();
        return db.Orders
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .AsNoTracking()
            .OrderByDescending(o => o.OrderID)
            .ToList();
    }

    public int NextProductId()
    {
        using var db = new AppDbContext();
        return (db.Products.Max(p => (int?)p.ProductID) ?? 0) + 1;
    }

    public void AddProduct(Product p)
    {
        using var db = new AppDbContext();
        db.Products.Add(p);
        db.SaveChanges();
    }

    public void UpdateProduct(Product p)
    {
        using var db = new AppDbContext();
        var existing = db.Products.First(x => x.ProductID == p.ProductID);
        existing.ProductName = p.ProductName;
        existing.CategoryID = p.CategoryID;
        existing.Description = p.Description;
        existing.ManufacturerID = p.ManufacturerID;
        existing.SupplierID = p.SupplierID;
        existing.Price = p.Price;
        existing.UnitID = p.UnitID;
        existing.StockQuantity = p.StockQuantity;
        existing.Discount = p.Discount;
        existing.ImagePath = p.ImagePath;
        db.SaveChanges();
    }

    public bool IsProductInOrder(int productId)
    {
        using var db = new AppDbContext();
        return db.OrderItems.Any(i => i.ProductID == productId);
    }

    public void DeleteProduct(int productId)
    {
        using var db = new AppDbContext();
        var p = db.Products.First(x => x.ProductID == productId);
        db.Products.Remove(p);
        db.SaveChanges();
    }
}
