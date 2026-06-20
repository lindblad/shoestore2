using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoeStore.Models;

[Table("Role")]
public class Role
{
    public int RoleID { get; set; }
    public string RoleName { get; set; } = "";
    public List<User> Users { get; set; } = new();
}

[Table("User")]
public class User
{
    public int UserID { get; set; }
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string? MiddleName { get; set; }
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
    public int RoleID { get; set; }
    public Role? Role { get; set; }

    [NotMapped]
    public string FullName
    {
        get
        {
            var middle = string.IsNullOrWhiteSpace(MiddleName) ? "" : $" {MiddleName}";
            return $"{LastName} {FirstName}{middle}".Trim();
        }
    }
}

[Table("Category")]
public class Category
{
    public int CategoryID { get; set; }
    public string CategoryName { get; set; } = "";
}

[Table("Manufacturer")]
public class Manufacturer
{
    public int ManufacturerID { get; set; }
    public string ManufacturerName { get; set; } = "";
}

[Table("Supplier")]
public class Supplier
{
    public int SupplierID { get; set; }
    public string SupplierName { get; set; } = "";
}

[Table("Unit")]
public class Unit
{
    public int UnitID { get; set; }
    public string UnitName { get; set; } = "";
}

[Table("Product")]
public class Product
{
    public int ProductID { get; set; }
    public string ProductName { get; set; } = "";
    public int CategoryID { get; set; }
    public string? Description { get; set; }
    public int ManufacturerID { get; set; }
    public int SupplierID { get; set; }
    public double Price { get; set; }
    public int UnitID { get; set; }
    public int StockQuantity { get; set; }
    public double Discount { get; set; }
    public string? ImagePath { get; set; }

    public Category? Category { get; set; }
    public Manufacturer? Manufacturer { get; set; }
    public Supplier? Supplier { get; set; }
    public Unit? Unit { get; set; }

    [NotMapped] public string CategoryName => Category?.CategoryName ?? "";
    [NotMapped] public string ManufacturerName => Manufacturer?.ManufacturerName ?? "";
    [NotMapped] public string SupplierName => Supplier?.SupplierName ?? "";
    [NotMapped] public string UnitName => Unit?.UnitName ?? "";

    [NotMapped] public bool HasDiscount => Discount > 0;
    [NotMapped] public bool IsBigDiscount => Discount > 15;
    [NotMapped] public bool IsOutOfStock => StockQuantity == 0;
    [NotMapped] public double FinalPrice => System.Math.Round(Price * (1 - Discount / 100.0), 2);
}

[Table("CustomerOrder")]
public class CustomerOrder
{
    public int OrderID { get; set; }
    public string OrderDate { get; set; } = "";
    public int UserID { get; set; }
    public string Status { get; set; } = "";
    public User? User { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}

[Table("OrderItem")]
public class OrderItem
{
    public int OrderID { get; set; }
    public int ProductID { get; set; }
    public int Quantity { get; set; }
    public CustomerOrder? Order { get; set; }
    public Product? Product { get; set; }
}
