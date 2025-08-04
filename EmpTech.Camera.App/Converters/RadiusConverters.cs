using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace EmpTech.Camera.App.Converters;

public class RadiusConverters : IValueConverter
{
    public static readonly RadiusConverters ToHalf = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double d)
        {
            return new CornerRadius(d / 2);
        }

        return new CornerRadius(0);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}