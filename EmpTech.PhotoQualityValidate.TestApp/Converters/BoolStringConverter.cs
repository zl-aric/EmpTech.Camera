using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace EmpTech.PhotoQualityValidate.TestApp.Converters;

/// <summary>
/// 在 bool 和 字符串"True"/"False" 之间互转，用于 OptionPropertyItem.ValueString 与 CheckBox.IsChecked 的绑定
/// </summary>
public class BoolStringConverter : IValueConverter
{
    public static readonly BoolStringConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string s)
            return s.Equals("True", StringComparison.OrdinalIgnoreCase);
        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool b)
            return b.ToString();
        return "False";
    }
}
