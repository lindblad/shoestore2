using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ShoeStore.Services;
using ShoeStore.ViewModels;
using ShoeStore.Views;

namespace ShoeStore;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow();
            var repo = new ShopRepository();
            var dialog = new DialogService(window);
            window.DataContext = new MainWindowViewModel(repo, dialog);
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
