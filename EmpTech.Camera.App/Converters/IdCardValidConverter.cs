using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace EmpTech.Camera.App.Converters;

public class IdCardValidConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var b = value as bool?;
        if (b == null) return false;

        if ((parameter as string) == "true")
            return b.Value;
        if ((parameter as string) == "false")
            return !b.Value;

        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}