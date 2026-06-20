using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoeStore.Models;
using ShoeStore.Services;

namespace ShoeStore.ViewModels;

public partial class ProductEditViewModel : ObservableObject
{
    private readonly ShopRepository _repo;
    private readonly IDialogService _dialog;
    private readonly Product? _original;

    public bool IsNew { get; }
    public string Title { get; }
    public bool ShowId { get; }
    public string IdText { get; }

    public List<Category> Categories { get; }
    public List<Manufacturer> Manufacturers { get; }
    public List<Supplier> Suppliers { get; }
    public List<Unit> Units { get; }

    [ObservableProperty] private string _productName = "";
    [ObservableProperty] private string _description = "";
    [ObservableProperty] private Category? _selectedCategory;
    [ObservableProperty] private Manufacturer? _selectedManufacturer;
    [ObservableProperty] private Supplier? _selectedSupplier;
    [ObservableProperty] private Unit? _selectedUnit;
    [ObservableProperty] private string _priceText = "0";
    [ObservableProperty] private string _stockText = "0";
    [ObservableProperty] private string _discountText = "0";
    [ObservableProperty] private string? _imagePath;

    public event Action<bool>? CloseRequested;

    public ProductEditViewModel(ShopRepository repo, IDialogService dialog, Product? product)
    {
        _repo = repo;
        _dialog = dialog;
        _original = product;
        IsNew = product is null;
        Title = IsNew ? "Добавление товара" : "Редактирование товара";
        ShowId = !IsNew;
        IdText = IsNew ? "" : product!.ProductID.ToString();

        Categories = repo.GetCategories();
        Manufacturers = repo.GetManufacturers();
        Suppliers = repo.GetSuppliers();
        Units = repo.GetUnits();

        if (product is null)
        {
            SelectedCategory = Categories.FirstOrDefault();
            SelectedManufacturer = Manufacturers.FirstOrDefault();
            SelectedSupplier = Suppliers.FirstOrDefault();
            SelectedUnit = Units.FirstOrDefault();
        }
        else
        {
            ProductName = product.ProductName;
            Description = product.Description ?? "";
            PriceText = product.Price.ToString(CultureInfo.InvariantCulture);
            StockText = product.StockQuantity.ToString();
            DiscountText = product.Discount.ToString(CultureInfo.InvariantCulture);
            ImagePath = product.ImagePath;
            SelectedCategory = Categories.FirstOrDefault(c => c.CategoryID == product.CategoryID);
            SelectedManufacturer = Manufacturers.FirstOrDefault(m => m.ManufacturerID == product.ManufacturerID);
            SelectedSupplier = Suppliers.FirstOrDefault(s => s.SupplierID == product.SupplierID);
            SelectedUnit = Units.FirstOrDefault(u => u.UnitID == product.UnitID);
        }
    }

    [RelayCommand]
    private async Task PickImageAsync()
    {
        var path = await _dialog.PickImageAsync();
        if (string.IsNullOrWhiteSpace(path)) return;
        try
        {
            var newRel = ImageStore.SaveResized(path);
            ImageStore.Delete(ImagePath);
            ImagePath = newRel;
        }
        catch (Exception ex)
        {
            await _dialog.ShowAsync("Ошибка изображения",
                $"Не удалось обработать изображение: {ex.Message}", DialogIcon.Error);
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {

        var priceStr = (PriceText ?? "").Replace(',', '.').Trim();
        if (!double.TryParse(priceStr, NumberStyles.Float, CultureInfo.InvariantCulture, out var price) || price < 0)
        {
            await _dialog.ShowAsync("Проверьте данные",
                "Цена должна быть неотрицательным числом (допускаются сотые, например 6490.50).", DialogIcon.Warning);
            return;
        }

        if (!int.TryParse((StockText ?? "").Trim(), out var stock) || stock < 0)
        {
            await _dialog.ShowAsync("Проверьте данные",
                "Количество на складе должно быть целым неотрицательным числом.", DialogIcon.Warning);
            return;
        }

        var discStr = (DiscountText ?? "").Replace(',', '.').Trim();
        if (!double.TryParse(discStr, NumberStyles.Float, CultureInfo.InvariantCulture, out var discount)
            || discount < 0 || discount > 100)
        {
            await _dialog.ShowAsync("Проверьте данные",
                "Скидка должна быть числом от 0 до 100.", DialogIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(ProductName))
        {
            await _dialog.ShowAsync("Проверьте данные", "Укажите наименование товара.", DialogIcon.Warning);
            return;
        }
        if (SelectedCategory is null || SelectedManufacturer is null || SelectedSupplier is null || SelectedUnit is null)
        {
            await _dialog.ShowAsync("Проверьте данные",
                "Выберите категорию, производителя, поставщика и единицу измерения.", DialogIcon.Warning);
            return;
        }

        try
        {
            if (IsNew)
            {
                _repo.AddProduct(new Product
                {
                    ProductName = ProductName.Trim(),
                    CategoryID = SelectedCategory.CategoryID,
                    Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
                    ManufacturerID = SelectedManufacturer.ManufacturerID,
                    SupplierID = SelectedSupplier.SupplierID,
                    Price = price,
                    UnitID = SelectedUnit.UnitID,
                    StockQuantity = stock,
                    Discount = discount,
                    ImagePath = ImagePath,
                });
            }
            else
            {
                _repo.UpdateProduct(new Product
                {
                    ProductID = _original!.ProductID,
                    ProductName = ProductName.Trim(),
                    CategoryID = SelectedCategory.CategoryID,
                    Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
                    ManufacturerID = SelectedManufacturer.ManufacturerID,
                    SupplierID = SelectedSupplier.SupplierID,
                    Price = price,
                    UnitID = SelectedUnit.UnitID,
                    StockQuantity = stock,
                    Discount = discount,
                    ImagePath = ImagePath,
                });
            }
            CloseRequested?.Invoke(true);
        }
        catch (Exception ex)
        {
            await _dialog.ShowAsync("Ошибка сохранения", ex.Message, DialogIcon.Error);
        }
    }

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(false);
}
