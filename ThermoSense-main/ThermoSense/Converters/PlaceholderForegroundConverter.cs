using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ThermoSense.Converters;

public class PlaceholderForegroundConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        var foregroundBrush = values[0] as Brush;
        var placeholderBrush = values[1] as Brush;

        return placeholderBrush ?? foregroundBrush ?? Brushes.Black;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
