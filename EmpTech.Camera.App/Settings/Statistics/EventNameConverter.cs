using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;

namespace EmpTech.Camera.App.Settings.Statistics;

public class EventNameConverter : IValueConverter
{
    public static readonly EventNameConverter Instance = new EventNameConverter();
    
    // 定义页面名称映射字典
    private static readonly Dictionary<string, string> EventMap = new()
    {
        {"ReadIdCardAsync", "刷身份证"},
        {"ReadPassportAsync", "刷护照"},
        {"SlipPrint", "凭条打印"},
        {"PhotoPrint", "照片打印"},
        {"UploadPhotoToHX", "照片上传航信"},
        {"ManualCheck", "人检"},
        {"StartCapture", "拍照"}
    };
    
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string viewModelName) return value;

        return EventMap.TryGetValue(viewModelName, out var pageDescription) ? pageDescription :
            viewModelName;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}