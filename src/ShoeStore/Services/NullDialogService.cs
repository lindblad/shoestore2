using System.Threading.Tasks;
using ShoeStore.ViewModels;

namespace ShoeStore.Services;

public class NullDialogService : IDialogService
{
    public Task ShowAsync(string title, string message, DialogIcon icon) => Task.CompletedTask;
    public Task<bool> ConfirmAsync(string title, string message) => Task.FromResult(false);
    public Task<bool> EditProductAsync(ProductEditViewModel vm) => Task.FromResult(false);
    public Task<string?> PickImageAsync() => Task.FromResult<string?>(null);
}
