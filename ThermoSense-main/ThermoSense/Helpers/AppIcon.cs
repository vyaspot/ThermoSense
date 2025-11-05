using System.Windows.Media.Imaging;

namespace ThermoSense.Helpers;

public static class AppIcons
{
    public static BitmapImage UserLogin { get; } = GetIcon("Assets/user.png", 256);


    // menu icons
    public static BitmapImage User { get; } = GetIcon("Assets/user.png", 32);
    public static BitmapImage Home { get; } = GetIcon("Assets/home.png", 32);
    public static BitmapImage Dashboard { get; } = GetIcon("Assets/dashboard.png", 32);
    public static BitmapImage Plus { get; } = GetIcon("Assets/plus.png", 32);
    public static BitmapImage List { get; } = GetIcon("Assets/list.png", 32);
    public static BitmapImage PlusBlack { get; } = GetIcon("Assets/plus-black.png", 32);
    public static BitmapImage ListBlack { get; } = GetIcon("Assets/list-black.png", 32);


    // button icons
    public static BitmapImage Home_16 { get; } = GetIcon("Assets/home.png", 16);
    public static BitmapImage User_16 { get; } = GetIcon("Assets/user.png", 16);
    public static BitmapImage Padlock_16 { get; } = GetIcon("Assets/padlock.png", 16);
    public static BitmapImage Pencil_16 { get; } = GetIcon("Assets/pencil.png", 16);
    public static BitmapImage Delete_16 { get; } = GetIcon("Assets/delete.png", 16);
    public static BitmapImage Search_16 { get; } = GetIcon("Assets/search.png", 16);
    public static BitmapImage Role_16 { get; } = GetIcon("Assets/role.png", 16);


    public static BitmapImage Error_24 { get; } = GetIcon("Assets/error.png", 24);
    public static BitmapImage Success_24 { get; } = GetIcon("Assets/success.png", 24);



    private static BitmapImage GetIcon(string relativePath, int size)
    {
        try
        {
            var uri = new Uri($"pack://application:,,,/ThermoSense;component/{relativePath}", UriKind.Absolute);
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = uri;
            bitmap.DecodePixelWidth = size;
            bitmap.DecodePixelHeight = size;
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }
        catch
        {
            return new BitmapImage();
        }
    }
}
