using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media;
using ShoeStore.Services;

namespace ShoeStore.Views;

public partial class MessageBoxWindow : Window
{
    public bool Result { get; private set; }

    public MessageBoxWindow()
    {
        InitializeComponent();
    }

    public MessageBoxWindow(string title, string message, DialogIcon icon, bool isConfirm) : this()
    {
        TitleText.Text = title;
        MessageText.Text = message;

        var (glyph, color) = icon switch
        {
            DialogIcon.Error    => ("✕", "#C0392B"),
            DialogIcon.Warning  => ("!", "#E67E22"),
            DialogIcon.Question => ("?", "#1F3A5F"),
            _                   => ("i", "#2E8B57"),
        };
        IconGlyph.Text = glyph;
        IconCircle.Background = new SolidColorBrush(Color.Parse(color));

        if (isConfirm)
        {
            AddButton("Да", true, isPrimary: true);
            AddButton("Нет", false, isPrimary: false);
        }
        else
        {
            AddButton("ОК", true, isPrimary: true);
        }
    }

    private void AddButton(string text, bool result, bool isPrimary)
    {
        var btn = new Button
        {
            Content = text,
            Padding = new Avalonia.Thickness(20, 8),
            IsDefault = isPrimary,
        };
        if (isPrimary)
        {
            btn.Background = new SolidColorBrush(Color.Parse("#1F3A5F"));
            btn.Foreground = Brushes.White;
        }
        btn.Click += (_, _) => { Result = result; Close(result); };
        Buttons.Children.Add(btn);
    }

    public Task<bool> ShowDialogAsync(Window owner) => ShowDialog<bool>(owner);
}
