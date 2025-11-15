using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;

namespace EmpTech.Camera.App.Settings.Statistics;

public class PageNameConverter : IValueConverter
{
    public static readonly PageNameConverter Instance = new PageNameConverter();
    
    // 定义页面名称映射字典
    private static readonly Dictionary<string, string> PageNameMap = new()
    {
        // 业务类型选择页面
        {"BusinessTypeSelectViewModel", "多业务类型选择"},
        {"BusinessTypeSingleViewModel", "单业务类型选择"},
        
        // 身份认证页面
        {"AuthTypeViewModel", "身份认证方式选择"},
        {"AuthByScanIdCardViewModel", "身份证扫描"},
        {"AuthByScanPassportViewModel", "护照扫描"},
        {"AuthByInputIdCardViewModel", "身份证手动输入"},
        {"AuthByInputPassportViewModel", "护照手动输入"},
        {"AuthByInputHKPermitViewModel", "港澳通行证输入"},
        {"AuthByInputTWPermitViewModel", "台胞证输入"},
        
        // 拍照相关页面
        {"PhotographSelectViewModel", "照片选择"},
        {"PhotographViewModel", "拍照页面"},
        {"PhotoUploadViewModel", "照片上传"},
        {"PhotoTemplateSelectViewModel", "照片尺寸选择"},
        
        // 打印相关页面
        {"EntrySlipPrinterViewModel", "回执单打印"},
        {"ElectronicSlipViewModel", "电子回执单"},
        {"PhotoPrinterViewModel", "照片打印"},
        
        // 系统页面
        {"FinishedViewModel", "完成页面"},
        {"LockScreenViewModel", "锁屏页面"},
        {"NotificationViewModel", "照相须知页面"},
        
        // 设置页面
        {"SettingViewModel", "系统设置"},
        
        // 其他页面
        {"MainWindowViewModel", "主窗口"},
        {"MainViewModel", "主页面"},
        {"StartViewModel", "启动页面"},
        {"LocalizationEditorViewModel", "本地化编辑器"}
    };
    
    /// <summary>
    /// 添加或更新页面名称映射
    /// </summary>
    /// <param name="viewModelName">ViewModel类名</param>
    /// <param name="pageDescription">页面描述</param>
    public static void AddOrUpdatePageNameMapping(string viewModelName, string pageDescription)
    {
        PageNameMap[viewModelName] = pageDescription;
    }
    
    /// <summary>
    /// 获取页面名称映射
    /// </summary>
    /// <param name="viewModelName">ViewModel类名</param>
    /// <returns>页面描述</returns>
    public static string GetPageDescription(string viewModelName)
    {
        return PageNameMap.TryGetValue(viewModelName, out var pageDescription) ? pageDescription : viewModelName;
    }

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string viewModelName) return value;

        return PageNameMap.TryGetValue(viewModelName, out var pageDescription) ? pageDescription :
            viewModelName;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}