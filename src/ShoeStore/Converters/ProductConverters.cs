using System;
using System.Globalization;
using System.IO;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ShoeStore.Models;
using ShoeStore.Services;

namespace ShoeStore.Converters;

public class RowBackgroundConverter : IValueConverter
{
    public static readonly IBrush OutOfStock = new SolidColorBrush(Color.Parse("#ADD8E6"));
    public static readonly IBrush BigDiscount = new SolidColorBrush(Color.Parse("#2E8B57"));

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Product p)
        {
            if (p.IsOutOfStock) return OutOfStock;
            if (p.IsBigDiscount) return BigDiscount;
        }
        return Brushes.Transparent;
    }

    public object ConvertBack(object? value, Type t, object? p, CultureInfo c) => throw new NotSupportedException();
}

public class RowForegroundConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is Product { IsOutOfStock: false, IsBigDiscount: true } ? Brushes.White : Brushes.Black;

    public object ConvertBack(object? value, Type t, object? p, CultureInfo c) => throw new NotSupportedException();
}

public class ImagePathConverter : IValueConverter
{
    private static Bitmap? _placeholder;

    private static Bitmap Placeholder()
    {
        _placeholder ??= new Bitmap(AssetLoader.Open(new Uri("avares://ShoeStore/Assets/placeholder.png")));
        return _placeholder;
    }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string rel && !string.IsNullOrWhiteSpace(rel))
        {
            var full = Path.IsPathRooted(rel) ? rel : Path.Combine(AppContext.BaseDirectory, rel);
            if (File.Exists(full))
            {
                try { return new Bitmap(full); }
                catch {  }
            }
        }
        return Placeholder();
    }

    public object ConvertBack(object? value, Type t, object? p, CultureInfo c) => throw new NotSupportedException();
}
