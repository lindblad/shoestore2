using ShoeStore.Models;

namespace ShoeStore.Services;

public enum AppRole { Guest, Client, Manager, Administrator }

public static class Session
{
    public static User? CurrentUser { get; private set; }
    public static AppRole Role { get; private set; } = AppRole.Guest;

    public static void SignIn(User user)
    {
        CurrentUser = user;
        Role = user.RoleID switch
        {
            2 => AppRole.Manager,
            3 => AppRole.Administrator,
            _ => AppRole.Client,
        };
    }

    public static void SignInAsGuest()
    {
        CurrentUser = null;
        Role = AppRole.Guest;
    }

    public static string DisplayName => CurrentUser?.FullName ?? "Гость";

    public static string RoleTitle => Role switch
    {
        AppRole.Administrator => "Администратор",
        AppRole.Manager => "Менеджер",
        AppRole.Client => "Клиент",
        _ => "Гость",
    };

    public static bool CanUseProductTools => Role is AppRole.Manager or AppRole.Administrator;
    public static bool CanManageProducts => Role is AppRole.Administrator;
    public static bool CanViewOrders => Role is AppRole.Manager or AppRole.Administrator;
}
