using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ThermoSense.Converters;

public class ComboForegroundConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		Brush fallbackBrush = Brushes.Black;

		Brush? placeholderBrush = values.Length > 0 ? values[0] as Brush : null;
		Brush? foregroundBrush = values.Length > 1 ? values[1] as Brush : null;
		object? selectedItem = values.Length > 2 ? values[2] : null;

		if (selectedItem == null)
			return placeholderBrush ?? fallbackBrush;

		var idProperty = selectedItem.GetType().GetProperty("Id");
		if (idProperty?.GetValue(selectedItem) is int id)
		{
			if (id == 0)
				return placeholderBrush ?? foregroundBrush ?? fallbackBrush;
			else
				return foregroundBrush ?? placeholderBrush ?? fallbackBrush;
		}

		return foregroundBrush ?? placeholderBrush ?? fallbackBrush;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		=> throw new NotImplementedException();
}