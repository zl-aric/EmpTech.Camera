using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Core.Option;
using EmpTech.QualityValidate.Bases;

namespace EmpTech.PhotoQualityValidate.TestApp.ViewModels;

/// <summary>
/// 配置项编辑控件的 ViewModel。
/// 根据当前选中插件，动态反射其 PluginOption，生成可编辑的属性行。
/// </summary>
public partial class PluginOptionViewModel : ViewModelBase
{
    [ObservableProperty] private string _pluginName = "";
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusMessageForeground))]
    private bool _isSaveSuccess = true;
    [ObservableProperty] private bool _hasPlugin;

    /// <summary>
    /// 状态消息前景色（成功绿色，失败红色）
    /// </summary>
    public IBrush StatusMessageForeground => IsSaveSuccess ? Brushes.Green : Brushes.Red;

    public ObservableCollection<OptionPropertyItem> Properties { get; } = new();

    /// <summary>
    /// 切换当前插件：根据插件 Key 找到对应 PluginOption 类型并加载属性
    /// </summary>
    public void LoadPlugin(string? pluginKey)
    {
        Properties.Clear();
        StatusMessage = "";

        if (string.IsNullOrEmpty(pluginKey))
        {
            HasPlugin = false;
            PluginName = "";
            return;
        }

        var optionType = ResolveOptionType(pluginKey);
        if (optionType is null)
        {
            HasPlugin = false;
            PluginName = pluginKey;
            StatusMessage = "该插件没有配置项";
            IsSaveSuccess = false;
            return;
        }

        PluginName = pluginKey;
        HasPlugin = true;

        // 通过 BaseOption<T>.LoadFromFile() 加载当前值
        var genericBase = typeof(BaseOption<>).MakeGenericType(optionType);
        var loadMethod = genericBase.GetMethod("LoadFromFile", BindingFlags.Public | BindingFlags.Static)!;
        var instance = loadMethod.Invoke(null, null)!;

        // 获取所有可写的公共属性（排除 ConfigFilePath）
        var props = optionType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.CanWrite && p.Name != "ConfigFilePath")
            .ToList();

        foreach (var prop in props)
        {
            var value = prop.GetValue(instance);
            Properties.Add(new OptionPropertyItem(prop, value));
        }
    }

    [RelayCommand]
    private void SaveOption()
    {
        if (!HasPlugin || Properties.Count == 0) return;

        try
        {
            // 重新创建 option 实例并赋值
            var firstItem = Properties.First();
            var optionType = firstItem.PropertyInfo.DeclaringType!;
            var instance = Activator.CreateInstance(optionType)!;

            foreach (var item in Properties)
            {
                try
                {
                    var converted = ConvertValue(item.ValueString, item.PropertyInfo.PropertyType);
                    item.PropertyInfo.SetValue(instance, converted);
                    item.HasError = false;
                }
                catch
                {
                    item.HasError = true;
                }
            }

            if (Properties.Any(p => p.HasError))
            {
                StatusMessage = "保存失败：存在格式错误的配置项，请检查红色标记的字段";
                IsSaveSuccess = false;
                return;
            }

            // 调用 SaveToFile()
            var saveMethod = instance.GetType().GetMethod("SaveToFile", BindingFlags.Public | BindingFlags.Instance)!;
            saveMethod.Invoke(instance, null);
            StatusMessage = $"配置已保存到 Configs/{optionType.Name}.json";
            IsSaveSuccess = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"保存失败：{ex.Message}";
            IsSaveSuccess = false;
        }
    }

    private static object? ConvertValue(string? str, Type targetType)
    {
        if (str is null) return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;

        var underlying = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (underlying == typeof(string)) return str;
        if (underlying == typeof(bool)) return bool.Parse(str);
        if (underlying == typeof(int)) return int.Parse(str);
        if (underlying == typeof(long)) return long.Parse(str);
        if (underlying == typeof(double)) return double.Parse(str);
        if (underlying == typeof(float)) return float.Parse(str);
        if (underlying.IsEnum) return Enum.Parse(underlying, str);

        return Convert.ChangeType(str, underlying);
    }

    /// <summary>
    /// 根据插件 Key 找到其构造函数中 IOptionsMonitor&lt;TOption&gt; 的 TOption 类型
    /// </summary>
    private static Type? ResolveOptionType(string pluginKey)
    {
        var pluginInterface = typeof(IPhotoQualityValidate);
        var optionsMonitorDef = typeof(Microsoft.Extensions.Options.IOptionsMonitor<>);

        var pluginType = pluginInterface.Assembly
            .GetTypes()
            .FirstOrDefault(t =>
                t is { IsAbstract: false, IsClass: true } &&
                pluginInterface.IsAssignableFrom(t) &&
                t.IsDefined(typeof(PluginMetadataAttribute), false) &&
                ((PluginMetadataAttribute)t.GetCustomAttributes(typeof(PluginMetadataAttribute), false).First()).Name ==
                pluginKey);

        if (pluginType is null) return null;

        return pluginType
            .GetConstructors()
            .SelectMany(c => c.GetParameters())
            .Select(p => p.ParameterType)
            .Where(t => t.IsGenericType &&
                        t.GetGenericTypeDefinition() == optionsMonitorDef)
            .Select(t => t.GetGenericArguments()[0])
            .FirstOrDefault(t => t.IsSubclassOf(typeof(BaseOption<>).MakeGenericType(t)));
    }
}

/// <summary>
/// 表示一条可编辑的配置项
/// </summary>
public partial class OptionPropertyItem : ObservableObject
{
    public PropertyInfo PropertyInfo { get; }

    [ObservableProperty] private string? _valueString;
    [ObservableProperty] private bool _hasError;

    /// <summary>字段英文名</summary>
    public string Name => PropertyInfo.Name;

    /// <summary>中文显示名，来自 [OptionDisplay]；若无标注则回退到英文名</summary>
    public string DisplayName { get; }

    public string TypeName => FriendlyTypeName(PropertyInfo.PropertyType);
    public bool IsBool => (Nullable.GetUnderlyingType(PropertyInfo.PropertyType) ?? PropertyInfo.PropertyType) == typeof(bool);

    public OptionPropertyItem(PropertyInfo prop, object? value)
    {
        PropertyInfo = prop;
        _valueString = value?.ToString() ?? "";

        var attr = prop.GetCustomAttribute<OptionDisplayAttribute>();
        DisplayName = attr?.DisplayName ?? prop.Name;
    }

    private static string FriendlyTypeName(Type t)
    {
        var underlying = Nullable.GetUnderlyingType(t) ?? t;
        return underlying.Name switch
        {
            "String" => "文本",
            "Int32" => "整数",
            "Int64" => "长整数",
            "Boolean" => "布尔",
            "Double" => "小数",
            "Single" => "单精度",
            _ => underlying.Name
        };
    }
}
