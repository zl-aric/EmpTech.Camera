using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace EmpTech.Camera.App.Converters;

public class ErrorStatusToForegroundConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isError && isError)
        {
            // 错误状态显示红色
            return new SolidColorBrush(Colors.Red);
        }
        
        // 正常状态根据参数显示颜色，如果没有参数则显示白色
        if (parameter is string param)
        {
            var colors = param.Split('|');
            if (colors.Length >= 2)
            {
                // 正常状态显示第二个颜色（默认颜色）
                return new SolidColorBrush(Color.Parse(colors[1]));
            }
            else if (colors.Length >= 1)
            {
                // 如果只有一个颜色，正常状态也显示这个颜色
                return new SolidColorBrush(Color.Parse(colors[0]));
            }
        }
        
        // 默认显示白色
        return new SolidColorBrush(Colors.White);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}