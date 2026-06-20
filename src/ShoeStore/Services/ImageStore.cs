using System;
using System.IO;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace ShoeStore.Services;

public static class ImageStore
{
    public const int Width = 300;
    public const int Height = 200;
    private const string Folder = "ProductImages";

    private static string FolderPath => Path.Combine(AppContext.BaseDirectory, Folder);

    public static string SaveResized(string sourcePath)
    {
        Directory.CreateDirectory(FolderPath);
        using var src = new Bitmap(sourcePath);
        using var scaled = src.CreateScaledBitmap(new PixelSize(Width, Height), BitmapInterpolationMode.HighQuality);
        var name = $"product_{Guid.NewGuid():N}.png";
        scaled.Save(Path.Combine(FolderPath, name));
        return Path.Combine(Folder, name);
    }

    public static void Delete(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return;
        try
        {
            var full = Path.Combine(AppContext.BaseDirectory, relativePath);
            if (File.Exists(full)) File.Delete(full);
        }
        catch {  }
    }
}
