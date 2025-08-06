using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;

namespace EmpTech.Camera.App.Converters;

public class ScaleConverter : IMultiValueConverter
{
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values is [double actualWidth, double designWidth, ..])
        {
            return actualWidth / designWidth;
        }
        return 1.0;
    }
}