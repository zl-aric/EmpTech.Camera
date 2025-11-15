using System;
using System.Collections;
using System.Globalization;
using Avalonia.Data.Converters;

namespace EmpTech.Camera.App.Settings.Statistics;

public class EmptyListToBoolConverter : IValueConverter
{
    public static readonly EmptyListToBoolConverter Instance = new EmptyListToBoolConverter();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int count)
        {
            // 返回true如果列表为空，用于控制"暂无数据"提示的显示
            return count == 0;
        }

        return true;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}