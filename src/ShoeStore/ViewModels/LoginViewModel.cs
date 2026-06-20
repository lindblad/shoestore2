using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoeStore.Services;

namespace ShoeStore.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _shell;
    private readonly ShopRepository _repo;

    [ObservableProperty] private string _login = "";
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private string? _error;

    public LoginViewModel(MainWindowViewModel shell, ShopRepository repo)
    {
        _shell = shell;
        _repo = repo;
    }

    [RelayCommand]
    private void SignIn()
    {
        Error = null;
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            Error = "Введите логин и пароль.";
            return;
        }

        var user = _repo.Authenticate(Login.Trim(), Password);
        if (user is null)
        {
            Error = "Неверный логин или пароль.";
            return;
        }

        Session.SignIn(user);
        _shell.ShowProducts();
    }

    [RelayCommand]
    private void ContinueAsGuest()
    {
        Session.SignInAsGuest();
        _shell.ShowProducts();
    }
}
