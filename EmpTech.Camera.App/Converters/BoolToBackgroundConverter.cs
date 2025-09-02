using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace EmpTech.Camera.App.Converters;

public class BoolToBackgroundConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue && boolValue)
        {
            return new SolidColorBrush(Color.Parse("#FFF3CD")); // 浅黄色背景表示已修改
        }
        return new SolidColorBrush(Colors.Transparent);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}