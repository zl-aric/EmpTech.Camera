using System;
using System.Globalization;
using Avalonia.Data.Converters;
using EmpTech.Camera.App.Enums;

namespace EmpTech.Camera.App.Converters;

public class DialogTypeToIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            MessageDialogType.Successful => "\ue7c5", // Success 图标
            MessageDialogType.Warning => "\ue7c7", // Warning 图标
            MessageDialogType.Error => "\ue7c4", // Error 图标
            _ => ""
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}