using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using ShoeStore.ViewModels;
using ShoeStore.Views;

namespace ShoeStore.Services;

public class DialogService : IDialogService
{
    private readonly Window _owner;
    private ProductEditWindow? _openEditWindow;

    public DialogService(Window owner) => _owner = owner;

    public Task ShowAsync(string title, string message, DialogIcon icon)
    {
        var box = new MessageBoxWindow(title, message, icon, isConfirm: false);
        return box.ShowDialogAsync(_owner);
    }

    public Task<bool> ConfirmAsync(string title, string message)
    {
        var box = new MessageBoxWindow(title, message, DialogIcon.Question, isConfirm: true);
        return box.ShowDialogAsync(_owner);
    }

    public async Task<bool> EditProductAsync(ProductEditViewModel vm)
    {

        if (_openEditWindow is not null)
        {
            _openEditWindow.Activate();
            return false;
        }

        var window = new ProductEditWindow(vm);
        _openEditWindow = window;
        try
        {
            return await window.ShowDialog<bool>(_owner);
        }
        finally
        {
            _openEditWindow = null;
        }
    }

    public async Task<string?> PickImageAsync()
    {
        var files = await _owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите изображение товара",
            AllowMultiple = false,
            FileTypeFilter = new List<FilePickerFileType>
            {
                new("Изображения") { Patterns = new[] { "*.png", "*.jpg", "*.jpeg", "*.bmp", "*.gif", "*.webp" } },
            },
        });

        var file = files.FirstOrDefault();
        return file?.TryGetLocalPath();
    }
}
