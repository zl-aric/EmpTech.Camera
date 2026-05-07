using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace EmpTech.PhotoQualityValidate.TestApp.Converters;

/// <summary>
/// bool HasError → Brush：true 返回红色边框，false 返回默认灰色边框
/// </summary>
public class HasErrorBrushConverter : IValueConverter
{
    public static readonly HasErrorBrushConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool hasError && hasError)
            return Brushes.Red;
        return new SolidColorBrush(Color.Parse("#AAAAAA"));
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
