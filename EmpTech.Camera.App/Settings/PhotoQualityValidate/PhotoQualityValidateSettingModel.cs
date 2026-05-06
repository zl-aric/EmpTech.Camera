using System;
using Avalonia.Media;
using EmpTech.Camera.App.Settings;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Core.Enums;
using EmpTech.Core.Option;
using EmpTech.QualityValidate.Bases;
using BusinessTypeEnum = EmpTech.Camera.Data.Enums.BusinessType;

namespace EmpTech.Camera.App.Settings.PhotoQualityValidate;

/// <summary>
/// 照片质量检测配置页面的 ViewModel
/// </summary>
[Menu(9)]
public partial class PhotoQualityValidateSettingModel : ObservableObject
{
    private readonly PhotoQualityValidateExtenOption _extenOption;

    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));

    /// <summary>
    /// 运行时模式
    /// </summary>
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(IsMockMode))]
    private PeripheralDeviceRuntime _runtime;

    /// <summary>
    /// 是否启用插件
    /// </summary>
    [ObservableProperty] private bool _enabled;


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
    /// 显示“请先勾选插件”提示（有可用插件但未选中任何）
    /// </summary>
    public bool ShowSelectPluginHint => HasAvailablePlugins && !HasSelectedPlugins;

    /// <summary>
    /// 当前正在编辑配置的插件
    /// </summary>
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasCurrentPlugin))]
    private SelectablePluginItem? _currentEditPlugin;

    /// <summary>
    /// 是否有当前编辑的插件
    /// </summary>
    public bool HasCurrentPlugin => CurrentEditPlugin != null && CurrentEditPlugin.IsSelected;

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
    /// 防止业务类型互斥逻辑引发重入
    /// </summary>
    private bool _isApplyingBusinessTypeMutualExclusion;

    /// <summary>
    /// 状态消息
    /// </summary>
    [ObservableProperty] private string _statusMessage = "";

    /// <summary>
    /// 保存是否成功
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusMessageForeground))]
    private bool _isSaveSuccess = true;

    /// <summary>
    /// 状态消息前景色（成功绿色，失败红色）
    /// </summary>
    public IBrush StatusMessageForeground => IsSaveSuccess ? Brushes.Green : Brushes.Red;

    public PhotoQualityValidateSettingModel()
    {
        _extenOption = BaseOption<PhotoQualityValidateExtenOption>.LoadFromFile();
        _runtime = _extenOption.Runtime;
        _enabled = _extenOption.Enable;

        LoadPlugins();

        // 先订阅每个插件的选中状态变化，再恢复选中状态，确保 SelectedPlugins 集合被正确填充
        foreach (var plugin in AvailablePlugins)
        {
            plugin.PropertyChanged += OnPluginPropertyChanged;
        }

        // 初始化每个插件的业务类型列表，并订阅互斥事件
        InitializePluginBusinessTypes();
        SubscribeBusinessTypeItemChanges();

        // 恢复之前选中的插件状态（此时 OnPluginPropertyChanged 已订阅，IsSelected=true 会自动添加到 SelectedPlugins）
        foreach (var plugin in _extenOption.SelectedPluginKeys
                     .Select(key => AvailablePlugins.FirstOrDefault(p => p.Key == key)).OfType<SelectablePluginItem>())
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
        LoadMockPluginOptions();
    }

    private void OnPluginPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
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

    // partial void OnRuntimeChanged(PeripheralDeviceRuntime value)
    // {
    //     if (value == PeripheralDeviceRuntime.Mock)
    //     {
    //         // 切换到模拟模式时清空真实插件编辑，加载 Mock 配置
    //         CurrentEditPlugin = null;
    //         LoadMockPluginOptions();
    //     }
    //     else
    //     {
    //         // 切换到真实模式时清空 Mock 配置
    //         MockProperties.Clear();
    //     }
    // }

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
        var pluginInterface = typeof(IPhotoQualityValidate);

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
            .Where(p => p.CanRead && p.CanWrite && p.Name != "ConfigFilePath")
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

            // 保存业务类型质检配置（从插件维度推导）
            _extenOption.BusinessTypeConfigs = BuildBusinessTypeConfigs();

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
                    IsSaveSuccess = false;
                    return;
                }
            }

            // 4. 保存 Mock 配置
            if (IsMockMode && MockProperties.Count > 0)
            {
                SaveMockPluginOptions();
            }

            StatusMessage = "配置已保存";
            IsSaveSuccess = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"保存失败：{ex.Message}";
            IsSaveSuccess = false;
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

    /// <summary>
    /// 从插件的 BusinessTypeItems 推导出业务类型质检配置
    /// </summary>
    private List<BusinessTypeQualityValidateConfig> BuildBusinessTypeConfigs()
    {
        return Enum.GetValues(typeof(BusinessTypeEnum))
            .Cast<BusinessTypeEnum>()
            .Select(bt =>
            {
                var pluginKeys = AvailablePlugins
                    .Where(p => p.IsSelected && p.BusinessTypeItems.Any(bti => bti.BusinessType == bt && bti.IsChecked))
                    .Select(p => p.Key)
                    .ToList();

                return new BusinessTypeQualityValidateConfig
                {
                    BusinessType = bt,
                    SelectedPluginKeys = pluginKeys
                };
            })
            .ToList();
    }

    /// <summary>
    /// 订阅每个插件中业务类型复选项的变化事件，用于实现互斥校验
    /// </summary>
    private void SubscribeBusinessTypeItemChanges()
    {
        foreach (var plugin in AvailablePlugins)
        {
            foreach (var bti in plugin.BusinessTypeItems)
            {
                bti.PropertyChanged += OnBusinessTypeItemChanged;
            }
        }
    }

    /// <summary>
    /// 业务类型复选项变化时的互斥处理：同一业务类型只能分配给一个插件
    /// </summary>
    private void OnBusinessTypeItemChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (_isApplyingBusinessTypeMutualExclusion) return;
        if (e.PropertyName != nameof(PluginBusinessTypeItem.IsChecked)) return;
        if (sender is not PluginBusinessTypeItem { IsChecked: true } changedItem) return;

        _isApplyingBusinessTypeMutualExclusion = true;
        try
        {
            // 找到所有其他插件中相同业务类型的项，取消勾选
            foreach (var plugin in AvailablePlugins)
            {
                foreach (var bti in plugin.BusinessTypeItems)
                {
                    if (bti.BusinessType == changedItem.BusinessType && bti != changedItem && bti.IsChecked)
                    {
                        bti.IsChecked = false;
                    }
                }
            }
        }
        finally
        {
            _isApplyingBusinessTypeMutualExclusion = false;
        }
    }

    /// <summary>
    /// 初始化每个插件的业务类型复选框列表
    /// </summary>
    private void InitializePluginBusinessTypes()
    {
        // 构建查找表：业务类型 → 已选插件 Key 集合
        var businessTypePluginKeys = new Dictionary<BusinessTypeEnum, HashSet<string>>();
        foreach (var config in _extenOption.BusinessTypeConfigs)
        {
            var keys = config.SelectedPluginKeys ?? [];
            businessTypePluginKeys[config.BusinessType] = new HashSet<string>(keys);
        }

        foreach (var plugin in AvailablePlugins)
        {
            foreach (BusinessTypeEnum type in Enum.GetValues(typeof(BusinessTypeEnum)))
            {
                var field = type.GetType().GetField(type.ToString());
                var desc = field?.GetCustomAttributes(typeof(DescriptionAttribute), false)
                    .OfType<DescriptionAttribute>()
                    .FirstOrDefault();
                var displayName = desc?.Description ?? type.ToString();

                var isChecked = businessTypePluginKeys.TryGetValue(type, out var keys) && keys.Contains(plugin.Key);

                plugin.BusinessTypeItems.Add(new PluginBusinessTypeItem(type, displayName, isChecked));
            }
        }
    }
}

/// <summary>
/// 插件维度的业务类型复选项
/// </summary>
public partial class PluginBusinessTypeItem : ObservableObject
{
    public BusinessTypeEnum BusinessType { get; }
    public string DisplayName { get; }

    [ObservableProperty] private bool _isChecked;

    public PluginBusinessTypeItem(BusinessTypeEnum businessType, string displayName, bool isChecked = false)
    {
        BusinessType = businessType;
        DisplayName = displayName;
        _isChecked = isChecked;
    }
}

/// <summary>
/// 可选中的插件列表项
/// </summary>
public partial class SelectablePluginItem : ObservableObject
{
    public string Key { get; }
    public PluginMetadata Metadata { get; }

    [ObservableProperty] private bool _isSelected;

    public string DisplayName => $"{Metadata.Name}  ({Metadata.Description})  v{Metadata.Version}";

    /// <summary>
    /// 该插件负责的业务类型列表
    /// </summary>
    public ObservableCollection<PluginBusinessTypeItem> BusinessTypeItems { get; } = [];

    public SelectablePluginItem(string key, PluginMetadata metadata)
    {
        Key = key;
        Metadata = metadata;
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

    public bool IsBool => (Nullable.GetUnderlyingType(PropertyInfo.PropertyType) ?? PropertyInfo.PropertyType) ==
                          typeof(bool);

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

    public object? ConvertBack(object? value, Type targetType, object? parameter,
        System.Globalization.CultureInfo culture)
        => Avalonia.Data.BindingNotification.UnsetValue;
}