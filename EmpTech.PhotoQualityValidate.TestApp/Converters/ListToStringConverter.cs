using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Data.Converters;

namespace EmpTech.PhotoQualityValidate.TestApp.Converters;

/// <summary>
/// 将 List&lt;string&gt; 转换为逗号分隔字符串，空列表显示为"未知"
/// </summary>
public class ListToStringConverter : IValueConverter
{
    public static readonly ListToStringConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is IEnumerable<string> list)
        {
            var items = list.ToList();
            return items.Count == 0 ? "未知" : string.Join("、", items);
        }
        return string.Empty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
