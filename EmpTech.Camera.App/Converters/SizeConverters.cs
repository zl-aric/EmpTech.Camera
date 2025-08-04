using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace EmpTech.Camera.App.Converters;

public class SizeConverters : IValueConverter
{
    public static readonly SizeConverters ToHalf = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double d)
        {
            if (d <= 0)
                return 12;
            var scale = 0.5;
            if (parameter != null && double.TryParse(parameter.ToString(), out var parsedScale))
            {
                scale = parsedScale;
            }

            return d * scale;
        }

        return value;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}