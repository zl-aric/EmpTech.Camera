using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Core.Enums;
using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using BusinessTypeEnum = EmpTech.Camera.Data.Enums.BusinessType;

namespace EmpTech.Camera.App.Settings.PhotoStore;

/// <summary>
/// 照片存储配置页面的 ViewModel
/// </summary>
[Menu(10)]
public partial class PhotoStoreSettingModel : ObservableObject
{
    private readonly PhotoStoreExtenOption _extenOption;

    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));

    /// <summary>
    /// 运行时模式
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsMockMode))]
    private PeripheralDeviceRuntime _runtime;

    /// <summary>
    /// 是否启用插件
    /// </summary>
    [ObservableProperty]
    private bool _enabled;

    /// <summary>
    /// 是否为模拟模式
    /// </summary>
    public bool IsMockMode => Runtime == PeripheralDeviceRuntime.Mock;

    /// <summary>
    /// MockPlugin 的配置项列表（模拟模式下显示）
    /// </summary>
    public ObservableCollection<OptionPropertyItem> MockProperties { get; } = new();

    /// <summary>
    /// 所有可用的真实插件（排除 MockPlugin）
    /// </summary>
    public ObservableCollection<SelectablePluginItem> AvailablePlugins { get; } = new();

    /// <summary>
    /// 已选中的真实插件（用于 ComboBox 绑定）
    /// </summary>
    public ObservableCollection<SelectablePluginItem> SelectedPlugins { get; } = new();

    /// <summary>
    /// 是否有已选中的真实插件
    /// </summary>
    public bool HasSelectedPlugins => SelectedPlugins.Count > 0;

    /// <summary>
    /// 是否有可用的真实插件
    /// </summary>
    public bool HasAvailablePlugins => AvailablePlugins.Count > 0;

    /// <summary>
    /// 显示"请先勾选插件"提示（有可用插件但未选中任何）
    /// </summary>
    public bool ShowSelectPluginHint => HasAvailablePlugins && !HasSelectedPlugins;

    /// <summary>
    /// 当前正在编辑配置的插件
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasCurrentPlugin))]
    private SelectablePluginItem? _currentEditPlugin;

    /// <summary>
    /// 是否有当前编辑的插件
    /// </summary>
    public bool HasCurrentPlugin => CurrentEditPlugin is { IsSelected: true };

    /// <summary>
    /// 当前插件的配置项列表
    /// </summary>
    public ObservableCollection<OptionPropertyItem> Properties { get; } = new();

    /// <summary>
    /// 所有已编辑插件的配置缓存（Key 为插件 Key，Value 为编辑中的配置项列表）
    /// 切换插件时将当前 Properties 缓存，保存时持久化所有已勾选插件的缓存
    /// </summary>
    private readonly Dictionary<string, List<OptionPropertyItem>> _pluginOptionsCache = new();

    /// <summary>
    /// 状态消息
    /// </summary>
    [ObservableProperty]
    private string _statusMessage = "";

    /// <summary>
    /// 业务类型存储配置列表
    /// </summary>
    public ObservableCollection<PhotoStoreBusinessTypeItem> BusinessTypePhotoStoreItems { get; } = new();

    public PhotoStoreSettingModel()
    {
        _extenOption = BaseOption<PhotoStoreExtenOption>.LoadFromFile();
        _runtime = _extenOption.Runtime;
        _enabled = _extenOption.Enable;

        LoadPlugins();

        // 先订阅每个插件的选中状态变化，再恢复选中状态，确保 SelectedPlugins 集合被正确填充
        foreach (var plugin in AvailablePlugins)
        {
            plugin.PropertyChanged += OnPluginPropertyChanged;
        }

        // 恢复之前选中的插件状态（此时 OnPluginPropertyChanged 已订阅，IsSelected=true 会自动添加到 SelectedPlugins）
        foreach (var plugin in _extenOption.SelectedPluginKeys.Select(key => AvailablePlugins.FirstOrDefault(p => p.Key == key)).OfType<SelectablePluginItem>())
        {
            plugin.IsSelected = true;
        }

        SelectedPlugins.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(HasSelectedPlugins));
            OnPropertyChanged(nameof(ShowSelectPluginHint));
        };

        // 默认选中第一个已选中的插件作为当前编辑插件
        CurrentEditPlugin = SelectedPlugins.FirstOrDefault();

        // 如果初始即为模拟模式，加载 Mock 配置
        if (IsMockMode)
        {
            LoadMockPluginOptions();
        }

        LoadPhotoStoreConfigs();
    }

    private void OnPluginPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SelectablePluginItem.IsSelected) && sender is SelectablePluginItem item)
        {
            if (item.IsSelected)
            {
                if (!SelectedPlugins.Contains(item))
                    SelectedPlugins.Add(item);
            }
            else
            {
                SelectedPlugins.Remove(item);
                _pluginOptionsCache.Remove(item.Key);
                if (CurrentEditPlugin == item)
                    CurrentEditPlugin = null;
            }
        }
    }

    partial void OnRuntimeChanged(PeripheralDeviceRuntime value)
    {
        if (value == PeripheralDeviceRuntime.Mock)
        {
            // 切换到模拟模式时清空真实插件编辑，加载 Mock 配置
            CurrentEditPlugin = null;
            LoadMockPluginOptions();
        }
        else
        {
            // 切换到真实模式时清空 Mock 配置
            MockProperties.Clear();
        }
    }

    partial void OnCurrentEditPluginChanged(SelectablePluginItem? oldValue, SelectablePluginItem? newValue)
    {
        // 切换前，将旧插件的编辑内容缓存
        if (oldValue != null && Properties.Count > 0)
        {
            _pluginOptionsCache[oldValue.Key] = Properties.ToList();
        }

        // 如果新插件有缓存，从缓存恢复；否则从文件加载
        if (newValue != null && _pluginOptionsCache.TryGetValue(newValue.Key, out var cached))
        {
            Properties.Clear();
            StatusMessage = "";
            foreach (var item in cached)
            {
                Properties.Add(item);
            }
        }
        else
        {
            LoadPluginOptions(newValue?.Key);
        }
    }

    private void LoadPlugins()
    {
        var pluginInterface = typeof(IPhotoStorePlugin);

        var pluginTypes = pluginInterface.Assembly
            .GetTypes()
            .Where(t =>
                t is { IsAbstract: false, IsClass: true } &&
                pluginInterface.IsAssignableFrom(t) &&
                t.IsDefined(typeof(PluginMetadataAttribute), false))
            .ToList();

        foreach (var attr in pluginTypes.Select(type => (PluginMetadataAttribute)type
                     .GetCustomAttributes(typeof(PluginMetadataAttribute), false)
                     .First()).Where(attr => attr.Name != PluginConstants.MockPlugin))
        {
            AvailablePlugins.Add(new SelectablePluginItem(attr.Name, attr.ToMetadata()));
        }
    }

    /// <summary>
    /// 加载 MockPlugin 的 PluginOption 配置项
    /// </summary>
    private void LoadMockPluginOptions()
    {
        MockProperties.Clear();

        var optionType = ResolveOptionType(PluginConstants.MockPlugin);
        if (optionType is null) return;

        var genericBase = typeof(BaseOption<>).MakeGenericType(optionType);
        var loadMethod = genericBase.GetMethod("LoadFromFile", BindingFlags.Public | BindingFlags.Static)!;
        var instance = loadMethod.Invoke(null, null)!;

        var props = optionType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p is { CanRead: true, CanWrite: true } && p.Name != "ConfigFilePath")
            .ToList();

        foreach (var prop in props)
        {
            var value = prop.GetValue(instance);
            MockProperties.Add(new OptionPropertyItem(prop, value));
        }
    }

    private void LoadPluginOptions(string? pluginKey)
    {
        Properties.Clear();
        StatusMessage = "";

        if (string.IsNullOrEmpty(pluginKey))
            return;

        var optionType = ResolveOptionType(pluginKey);
        if (optionType is null)
        {
            StatusMessage = "该插件没有配置项";
            return;
        }

        var genericBase = typeof(BaseOption<>).MakeGenericType(optionType);
        var loadMethod = genericBase.GetMethod("LoadFromFile", BindingFlags.Public | BindingFlags.Static)!;
        var instance = loadMethod.Invoke(null, null)!;

        var props = optionType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p is { CanRead: true, CanWrite: true } && p.Name != "ConfigFilePath")
            .ToList();

        foreach (var prop in props)
        {
            var value = prop.GetValue(instance);
            Properties.Add(new OptionPropertyItem(prop, value));
        }
    }

    [RelayCommand]
    private void SaveSettings()
    {
        try
        {
            // 1. 保存扩展配置
            _extenOption.Runtime = Runtime;
            _extenOption.Enable = Enabled;
            _extenOption.SelectedPluginKeys = AvailablePlugins
                .Where(p => p.IsSelected)
                .Select(p => p.Key)
                .ToList();

            // 保存业务类型存储配置
            foreach (var item in BusinessTypePhotoStoreItems)
            {
                var config = _extenOption.PhotoStoreConfigs.FirstOrDefault(c => c.BusinessType == item.BusinessType);
                if (config != null)
                {
                    config.PhotoStoreEnabled = item.PhotoStoreEnabled;
                    config.SelectedPluginKeys = item.PluginSelections
                        .Where(p => p.IsSelected)
                        .Select(p => p.Key)
                        .ToList();
                }
            }

            _extenOption.SaveToFile();

            // 2. 缓存当前正在编辑的插件配置
            if (CurrentEditPlugin != null && Properties.Count > 0)
            {
                _pluginOptionsCache[CurrentEditPlugin.Key] = Properties.ToList();
            }

            // 3. 保存所有已勾选且已缓存的插件配置
            var selectedKeys = _extenOption.SelectedPluginKeys.ToHashSet();
            foreach (var kvp in _pluginOptionsCache.Where(kvp => selectedKeys.Contains(kvp.Key) && kvp.Value.Count > 0))
            {
                SaveOptionFromProperties(kvp.Value);
                if (kvp.Value.Any(p => p.HasError))
                {
                    StatusMessage = $"保存失败：插件 {kvp.Key} 存在格式错误的配置项，请检查红色标记的字段";
                    return;
                }
            }

            // 4. 保存 Mock 配置
            if (IsMockMode && MockProperties.Count > 0)
            {
                SaveMockPluginOptions();
            }

            StatusMessage = "配置已保存";
        }
        catch (Exception ex)
        {
            StatusMessage = $"保存失败：{ex.Message}";
        }
    }

    private void SaveMockPluginOptions()
    {
        SaveOptionFromProperties(MockProperties);
    }

    private void SaveOptionFromProperties(IList<OptionPropertyItem> properties)
    {
        var firstItem = properties.First();
        var optionType = firstItem.PropertyInfo.DeclaringType!;
        var instance = Activator.CreateInstance(optionType)!;

        foreach (var item in properties)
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

        if (properties.Any(p => p.HasError))
        {
            StatusMessage = "保存失败：存在格式错误的配置项，请检查红色标记的字段";
            return;
        }

        var saveMethod = instance.GetType().GetMethod("SaveToFile", BindingFlags.Public | BindingFlags.Instance)!;
        saveMethod.Invoke(instance, null);
    }

    private static object? ConvertValue(string? str, Type targetType)
    {
        if (str is null)
            return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;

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

    private static Type? ResolveOptionType(string pluginKey)
    {
        var pluginInterface = typeof(IPhotoStorePlugin);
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

    private void LoadPhotoStoreConfigs()
    {
        BusinessTypePhotoStoreItems.Clear();

        foreach (BusinessTypeEnum type in Enum.GetValues(typeof(BusinessTypeEnum)))
        {
            var field = type.GetType().GetField(type.ToString());
            var desc = field?.GetCustomAttributes(typeof(DescriptionAttribute), false)
                .OfType<DescriptionAttribute>()
                .FirstOrDefault();
            var displayName = desc?.Description ?? type.ToString();

            var config = _extenOption.PhotoStoreConfigs.FirstOrDefault(c => c.BusinessType == type);
            var selectedKeys = config?.SelectedPluginKeys ?? new List<string>();

            var item = new PhotoStoreBusinessTypeItem
            {
                BusinessType = type,
                DisplayName = displayName,
                PhotoStoreEnabled = config?.PhotoStoreEnabled ?? false
            };

            foreach (var plugin in AvailablePlugins)
            {
                item.PluginSelections.Add(new PluginSelectionItem
                {
                    Key = plugin.Key,
                    DisplayName = plugin.DisplayName,
                    IsSelected = selectedKeys.Contains(plugin.Key)
                });
            }

            BusinessTypePhotoStoreItems.Add(item);
        }
    }
}

/// <summary>
/// 业务类型存储配置项
/// </summary>
public partial class PhotoStoreBusinessTypeItem : ObservableObject
{
    public BusinessTypeEnum BusinessType { get; set; }
    public string DisplayName { get; set; } = string.Empty;

    [ObservableProperty]
    private bool _photoStoreEnabled;

    public ObservableCollection<PluginSelectionItem> PluginSelections { get; } = new();
}

/// <summary>
/// 插件选择项
/// </summary>
public partial class PluginSelectionItem : ObservableObject
{
    public string Key { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;

    [ObservableProperty]
    private bool _isSelected;
}

/// <summary>
/// 可选中的插件列表项
/// </summary>
public partial class SelectablePluginItem(string key, PluginMetadata metadata) : ObservableObject
{
    public string Key { get; } = key;
    public PluginMetadata Metadata { get; } = metadata;

    [ObservableProperty]
    private bool _isSelected;

    public string DisplayName => $"{Metadata.Name}  ({Metadata.Description})  v{Metadata.Version}";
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

    /// <summary>
    /// Bool 类型专用属性，用于 CheckBox 双向绑定
    /// </summary>
    public bool BoolValue
    {
        get => bool.TryParse(ValueString, out var b) && b;
        set => ValueString = value.ToString();
    }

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

/// <summary>
/// 错误状态转边框画刷的转换器（单例）
/// </summary>
public class ErrorBrushConverter : Avalonia.Data.Converters.IValueConverter
{
    public static ErrorBrushConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        if (value is true)
            return new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Red);
        return new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Gray);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => Avalonia.Data.BindingNotification.UnsetValue;
}
