using System.Globalization;
using System.Windows.Data;

using ThermoSense.Models;


namespace ThermoSense.Converters;

public class IsNotSelectedItemConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values?.Length != 3)
			return true;

		var currentItem = values[0]; // T
		var selected = values[1];    // PagingItem<T>
		var isEditing = values[2] is bool b && b;


		if (currentItem == null || selected == null)
			return true;

		// Check if selected is PagingItem<T>
		var selectedType = selected.GetType();

		if (!isEditing && selected != null)
		{
			// Enable delete for editing row oncancel
			if (selectedType.IsGenericType && selectedType.GetGenericTypeDefinition() == typeof(PagingItem<>))
			{
				var itemProp = selectedType.GetProperty("Item");
				var selectedItem = itemProp?.GetValue(selected);

				// Enable only if currentItem matches selectedItem
				if (Equals(currentItem, selectedItem))
					return true;
			}
		}

		if (selectedType.IsGenericType && selectedType.GetGenericTypeDefinition() == typeof(PagingItem<>))
		{
			var itemProp = selectedType.GetProperty("Item");
			var selectedItem = itemProp?.GetValue(selected);

			if (selectedItem == null)
				return true;

			// Compare by Id if available
			var currentIdProp = currentItem.GetType().GetProperty("Id");
			var selectedIdProp = selectedItem.GetType().GetProperty("Id");

			if (currentIdProp != null && selectedIdProp != null)
			{
				var currentId = currentIdProp.GetValue(currentItem);
				var selectedId = selectedIdProp.GetValue(selectedItem);

				return !Equals(currentId, selectedId);
			}

			// Fallback: compare by Sn
			var currentSnProp = currentItem.GetType().GetProperty("Sn");
			var selectedSnProp = selectedItem.GetType().GetProperty("Sn");

			if (currentSnProp != null && selectedSnProp != null)
			{
				var currentSn = currentSnProp.GetValue(currentItem);
				var selectedSn = selectedSnProp.GetValue(selectedItem);

				return !Equals(currentSn, selectedSn);
			}

			// Final fallback: reference compare
			return !Equals(currentItem, selectedItem);
		}

		return true;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		=> throw new NotImplementedException();
}