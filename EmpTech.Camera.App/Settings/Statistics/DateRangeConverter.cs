using Avalonia.Data.Converters;
using System;
using System.Globalization;
using Avalonia;

namespace EmpTech.Camera.App.Settings.Statistics
{
    public class DateRangeConverter : IValueConverter
    {
        public static readonly DateRangeConverter Instance = new DateRangeConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateRangeOption currentOption && parameter is string targetOption)
            {
                return currentOption.ToString() == targetOption;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 实现 ConvertBack 方法
            if (value is bool isChecked && isChecked && parameter is string targetOption)
            {
                // 根据选中的按钮返回对应的 DateRangeOption
                return targetOption switch
                {
                    "Today" => DateRangeOption.Today,
                    "LastWeek" => DateRangeOption.LastWeek,
                    "LastMonth" => DateRangeOption.LastMonth,
                    "Custom" => DateRangeOption.Custom,
                    _ => DateRangeOption.Today
                };
            }
            // 如果未选中，返回 UnsetValue 表示不更新源值
            return AvaloniaProperty.UnsetValue;
        }
    }
}