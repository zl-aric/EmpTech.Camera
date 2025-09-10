using System;
using Avalonia.Data.Converters;
using Avalonia.Media;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Layout;

namespace EmpTech.Camera.App.Converters;

public class SubHeaderTextStateToBrushConverter: IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        if (value is not SubHeaderTextState state)
            return new SolidColorBrush(Color.Parse("#181818"));

        return state switch
        {
            SubHeaderTextState.Successful => new SolidColorBrush(Color.Parse("#108E17")),
            SubHeaderTextState.Failed => new SolidColorBrush(Color.Parse("#DF1F1F")),
            _ => new SolidColorBrush(Color.Parse("#181818"))
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => throw new NotImplementedException();
}