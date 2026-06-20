using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoeStore.Services;

namespace ShoeStore.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ShopRepository _repo;
    private readonly IDialogService _dialog;

    [ObservableProperty] private ViewModelBase? _currentView;
    [ObservableProperty] private bool _showHeader;
    [ObservableProperty] private string _userName = "";
    [ObservableProperty] private string _roleTitle = "";

    public MainWindowViewModel() : this(new ShopRepository(), new NullDialogService()) { }

    public MainWindowViewModel(ShopRepository repo, IDialogService dialog)
    {
        _repo = repo;
        _dialog = dialog;
        ShowLogin();
    }

    public void ShowLogin()
    {
        Session.SignInAsGuest();
        ShowHeader = false;
        CurrentView = new LoginViewModel(this, _repo);
    }

    public void ShowProducts()
    {
        RefreshHeader();
        ShowHeader = true;
        CurrentView = new ProductListViewModel(this, _repo, _dialog);
    }

    public void ShowOrders()
    {
        RefreshHeader();
        ShowHeader = true;
        CurrentView = new OrdersViewModel(this, _repo);
    }

    private void RefreshHeader()
    {
        UserName = Session.DisplayName;
        RoleTitle = Session.RoleTitle;
    }

    [RelayCommand]
    private void Logout() => ShowLogin();
}
