using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoeStore.Models;
using ShoeStore.Services;

namespace ShoeStore.ViewModels;

public partial class ProductListViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _shell;
    private readonly ShopRepository _repo;
    private readonly IDialogService _dialog;

    private List<Product> _all = new();

    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<Supplier> Suppliers { get; } = new();

    public bool CanUseTools => Session.CanUseProductTools;
    public bool CanManage => Session.CanManageProducts;
    public bool CanViewOrders => Session.CanViewOrders;

    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private Supplier? _selectedSupplier;

    [ObservableProperty] private int _sortIndex;
    [ObservableProperty] private string _statusText = "";

    public ProductListViewModel(MainWindowViewModel shell, ShopRepository repo, IDialogService dialog)
    {
        _shell = shell;
        _repo = repo;
        _dialog = dialog;
        Load();
    }

    private void Load()
    {
        _all = _repo.GetProducts();

        Suppliers.Clear();
        Suppliers.Add(new Supplier { SupplierID = 0, SupplierName = "Все поставщики" });
        foreach (var s in _repo.GetSuppliers()) Suppliers.Add(s);
        SelectedSupplier ??= Suppliers[0];

        ApplyView();
    }

    partial void OnSearchTextChanged(string value) => ApplyView();
    partial void OnSelectedSupplierChanged(Supplier? value) => ApplyView();
    partial void OnSortIndexChanged(int value) => ApplyView();

    private void ApplyView()
    {
        IEnumerable<Product> q = _all;

        if (SelectedSupplier is { SupplierID: > 0 } sup)
            q = q.Where(p => p.SupplierID == sup.SupplierID);

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var t = SearchText.Trim().ToLowerInvariant();
            q = q.Where(p =>
                p.ProductName.ToLowerInvariant().Contains(t) ||
                p.CategoryName.ToLowerInvariant().Contains(t) ||
                p.ManufacturerName.ToLowerInvariant().Contains(t) ||
                p.SupplierName.ToLowerInvariant().Contains(t) ||
                p.UnitName.ToLowerInvariant().Contains(t) ||
                (p.Description ?? "").ToLowerInvariant().Contains(t));
        }

        q = SortIndex switch
        {
            1 => q.OrderBy(p => p.StockQuantity),
            2 => q.OrderByDescending(p => p.StockQuantity),
            _ => q.OrderBy(p => p.ProductID),
        };

        Products.Clear();
        foreach (var p in q) Products.Add(p);
        StatusText = $"Показано товаров: {Products.Count} из {_all.Count}";
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        var vm = new ProductEditViewModel(_repo, _dialog, null);
        if (await _dialog.EditProductAsync(vm)) Load();
    }

    [RelayCommand]
    private async Task EditAsync(Product? product)
    {
        if (product is null) return;
        var vm = new ProductEditViewModel(_repo, _dialog, product);
        if (await _dialog.EditProductAsync(vm)) Load();
    }

    [RelayCommand]
    private async Task DeleteAsync(Product? product)
    {
        if (product is null) return;

        if (_repo.IsProductInOrder(product.ProductID))
        {
            await _dialog.ShowAsync("Удаление невозможно",
                $"Товар «{product.ProductName}» присутствует в заказе и не может быть удалён.",
                DialogIcon.Warning);
            return;
        }

        var ok = await _dialog.ConfirmAsync("Удаление товара",
            $"Удалить товар «{product.ProductName}»? Действие необратимо.");
        if (!ok) return;

        _repo.DeleteProduct(product.ProductID);
        Load();
    }

    [RelayCommand]
    private void OpenOrders() => _shell.ShowOrders();
}
