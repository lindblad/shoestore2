using System.Collections.Generic;
using CommunityToolkit.Mvvm.Input;
using ShoeStore.Models;
using ShoeStore.Services;

namespace ShoeStore.ViewModels;

public partial class OrdersViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _shell;

    public List<CustomerOrder> Orders { get; }

    public OrdersViewModel(MainWindowViewModel shell, ShopRepository repo)
    {
        _shell = shell;
        Orders = repo.GetOrders();
    }

    [RelayCommand]
    private void Back() => _shell.ShowProducts();
}
