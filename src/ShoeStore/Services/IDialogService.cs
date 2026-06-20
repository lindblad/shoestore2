using System.Threading.Tasks;
using ShoeStore.ViewModels;

namespace ShoeStore.Services;

public enum DialogIcon { Info, Warning, Error, Question }

public interface IDialogService
{
    Task ShowAsync(string title, string message, DialogIcon icon);
    Task<bool> ConfirmAsync(string title, string message);

    Task<bool> EditProductAsync(ProductEditViewModel vm);

    Task<string?> PickImageAsync();
}
