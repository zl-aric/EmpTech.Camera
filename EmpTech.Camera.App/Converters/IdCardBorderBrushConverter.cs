using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace EmpTech.Camera.App.Converters;

public class IdCardBorderBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            true => new SolidColorBrush(Colors.Green),  // 校验通过
            false => new SolidColorBrush(Color.Parse("#e73b3b")),   // 校验失败
            null => new SolidColorBrush(Color.Parse("#007EFF")), // 默认颜色
            _ => new SolidColorBrush(Color.Parse("#007EFF"))
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
