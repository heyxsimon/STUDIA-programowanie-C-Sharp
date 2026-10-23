using System.Globalization;
using Microsoft.Maui.Controls;

namespace Lista.Converters;

public class BoolToTakNieConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return boolValue ? "tak" : "nie";
        return "nie";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string stringValue)
            return stringValue.ToLower() == "tak";
        return false;
    }
}
