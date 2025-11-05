namespace ThermoSense.Extensions;

public static class ReflectionExtensions
{
    public static int GetCharacterCount<T>(this T item)
    {
        if (item == null) return 0;

        var properties = item.GetType()
            .GetProperties(System.Reflection.BindingFlags.Instance |
                           System.Reflection.BindingFlags.Public |
                           System.Reflection.BindingFlags.DeclaredOnly
            );

        int totalCount = 0;

        foreach (var prop in properties)
        {
            var propType = prop.PropertyType;

            // avoid navigation/complex objects
            if (propType.IsPrimitive || propType.IsValueType || propType == typeof(string))
            {
                var value = prop.GetValue(item);
                if (value == null) continue;

                totalCount += value.ToString()?.Length ?? 0;
            }
        }

        return totalCount;
    }
}
