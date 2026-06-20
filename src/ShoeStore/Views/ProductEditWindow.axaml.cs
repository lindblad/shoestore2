using Avalonia.Controls;
using ShoeStore.ViewModels;

namespace ShoeStore.Views;

public partial class ProductEditWindow : Window
{
    public ProductEditWindow()
    {
        InitializeComponent();
    }

    public ProductEditWindow(ProductEditViewModel vm) : this()
    {
        DataContext = vm;

        vm.CloseRequested += result => Close(result);
    }
}
