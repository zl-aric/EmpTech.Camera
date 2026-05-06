using System;
using EmpTech.Camera.App.Settings;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Settings.PhotoQualityValidate;
using EmpTech.Camera.App.Settings.PhotoStore;
using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using EmpTech.QualityValidate.Bases;
using BusinessTypeEnum = EmpTech.Camera.Data.Enums.BusinessType;

namespace EmpTech.Camera.App.Settings.BType;

/// <summary>
/// 业务类型配置页面的 ViewModel
/// </summary>
[Menu(11, GroupName = "第三方接口")]
public partial class BTypeSettingModel : ObservableObject
{
    public ObservableCollection<BTypeItem> BusinessTypeOptions { get; } = [];

    /// <summary>
    /// 可用的照片质量检测插件列表（含元数据）
    /// </summary>
    public ObservableCollection<PluginSelectableItem> QualityValidatePlugins { get; } = [];

    /// <summary>
    /// 可用的照片存储插件列表（含元数据）
    /// </summary>
    public ObservableCollection<StorePluginSelectableItem> PhotoStorePlugins { get; } = [];

    public Array BusinessNoTypes { get; } = Enum.GetValues(typeof(BusinessNoType));

    /// <summary>
    /// 已启用的业务类型列表（供默认主业务类型 ComboBox 选择）
    /// </summary>
    public ObservableCollection<BusinessTypeEnum> EnabledBusinessTypes { get; } = [];

    private readonly BTypeOption _bTypeOption;
    private readonly PhotoQualityValidateExtenOption _qualityValidateOption;
    private readonly PhotoStoreExtenOption _photoStoreOption;

    /// <summary>
    /// 状态消息
    /// </summary>
    [ObservableProperty]
    private string _statusMessage = "";

    /// <summary>
    /// 业务编码生成规则
    /// </summary>
    [ObservableProperty]
    private BusinessNoType _businessNoType;

    /// <summary>
    /// 前缀（业务编码生成规则为"通过航信接口生成"时使用）
    /// </summary>
    [ObservableProperty]
    private string _prefix = string.Empty;

    /// <summary>
    /// 行政区划代码（业务编码生成规则为"通过航信接口生成"时使用）
    /// </summary>
    [ObservableProperty]
    private string _areaCode = string.Empty;

    /// <summary>
    /// 默认的主业务类型
    /// </summary>
    [ObservableProperty]
    private BusinessTypeEnum _defaultBusinessType;

    /// <summary>
    /// 是否显示航信相关字段
    /// </summary>
    public bool IsHxMode => BusinessNoType == BusinessNoType.GetByHx;

    public BTypeSettingModel()
    {
        _bTypeOption = BaseOption<BTypeOption>.LoadFromFile();
        _qualityValidateOption = BaseOption<PhotoQualityValidateExtenOption>.LoadFromFile();
        _photoStoreOption = BaseOption<PhotoStoreExtenOption>.LoadFromFile();

        // 从 BTypeOption 加载业务编码相关字段
        _businessNoType = _bTypeOption.BusinessNoType;
        _prefix = _bTypeOption.Prefix ?? string.Empty;
        _areaCode = _bTypeOption.AreaCode ?? string.Empty;
        _defaultBusinessType = _bTypeOption.DefaultBusinessType;

        LoadQualityValidatePlugins();
        LoadPhotoStorePlugins();
        InitializeBusinessTypeOptions();
        InitEnabledBusinessTypes();
    }

    partial void OnBusinessNoTypeChanged(BusinessNoType value)
    {
        OnPropertyChanged(nameof(IsHxMode));
    }

    /// <summary>
    /// 初始化时全量填充 EnabledBusinessTypes（仅构造时调用一次）
    /// </summary>
    private void InitEnabledBusinessTypes()
    {
        foreach (var item in BusinessTypeOptions.Where(i => i.IsChecked))
        {
            EnabledBusinessTypes.Add(item.Type);
        }

        // 如果配置中的默认类型不在已启用列表中，重置为第一个启用的类型
        if (EnabledBusinessTypes.Count > 0 && !EnabledBusinessTypes.Contains(DefaultBusinessType))
        {
            DefaultBusinessType = EnabledBusinessTypes[0];
        }
    }

    /// <summary>
    /// 根据变化的业务类型项，增量更新 EnabledBusinessTypes 列表
    /// </summary>
    private void RefreshEnabledBusinessTypes(BTypeItem changedItem)
    {
        if (changedItem.IsChecked)
        {
            if (!EnabledBusinessTypes.Contains(changedItem.Type))
                EnabledBusinessTypes.Add(changedItem.Type);
        }
        else
        {
            EnabledBusinessTypes.Remove(changedItem.Type);

            // 如果当前选中的默认类型被取消启用，重置为第一个启用的类型
            if (EnabledBusinessTypes.Count > 0 && !EnabledBusinessTypes.Contains(DefaultBusinessType))
            {
                DefaultBusinessType = EnabledBusinessTypes[0];
            }
        }
    }

    /// <summary>
    /// 通过反射加载照片存储插件元数据，仅保留配置中已选中的插件（排除 MockPlugin）
    /// </summary>
    private void LoadPhotoStorePlugins()
    {
        PhotoStorePlugins.Clear();

        var selectedKeys = _photoStoreOption.SelectedPluginKeys;

        var pluginInterface = typeof(IPhotoStorePlugin);
        var pluginTypes = pluginInterface.Assembly
            .GetTypes()
            .Where(t =>
                t is { IsAbstract: false, IsClass: true } &&
                pluginInterface.IsAssignableFrom(t) &&
                t.IsDefined(typeof(EmpTech.PhotoStore.Bases.PluginMetadataAttribute), false))
            .ToList();

        foreach (var type in pluginTypes)
        {
            var attr = (EmpTech.PhotoStore.Bases.PluginMetadataAttribute)type
                .GetCustomAttributes(typeof(EmpTech.PhotoStore.Bases.PluginMetadataAttribute), false)
                .First();

            if (attr.Name != EmpTech.PhotoStore.Bases.PluginConstants.MockPlugin && selectedKeys.Contains(attr.Name))
            {
                PhotoStorePlugins.Add(new StorePluginSelectableItem(attr.Name, attr.ToMetadata()));
            }
        }
    }

    /// <summary>
    /// 通过反射加载插件元数据，仅保留配置中已选中的插件（排除 MockPlugin）
    /// </summary>
    private void LoadQualityValidatePlugins()
    {
        QualityValidatePlugins.Clear();

        // 从配置中获取已选中的插件 Key
        var selectedKeys = _qualityValidateOption.SelectedPluginKeys;

        // 通过反射扫描所有标注了 [PluginMetadata] 的质检插件
        var pluginInterface = typeof(IPhotoQualityValidate);
        var pluginTypes = pluginInterface.Assembly
            .GetTypes()
            .Where(t =>
                t is { IsAbstract: false, IsClass: true } &&
                pluginInterface.IsAssignableFrom(t) &&
                t.IsDefined(typeof(EmpTech.QualityValidate.Bases.PluginMetadataAttribute), false))
            .ToList();

        foreach (var type in pluginTypes)
        {
            var attr = (EmpTech.QualityValidate.Bases.PluginMetadataAttribute)type
                .GetCustomAttributes(typeof(EmpTech.QualityValidate.Bases.PluginMetadataAttribute), false)
                .First();

            // 仅添加配置中已选中的插件（排除 MockPlugin）
            if (attr.Name != EmpTech.QualityValidate.Bases.PluginConstants.MockPlugin && selectedKeys.Contains(attr.Name))
            {
                QualityValidatePlugins.Add(new PluginSelectableItem(attr.Name, attr.ToMetadata()));
            }
        }
    }

    private void InitializeBusinessTypeOptions()
    {
        BusinessTypeOptions.Clear();
        var businessTypeValue = (int)_bTypeOption.BusinessType;

        foreach (BusinessTypeEnum type in Enum.GetValues(typeof(BusinessTypeEnum)))
        {
            var field = type.GetType().GetField(type.ToString());
            var desc = field?.GetCustomAttributes(typeof(DescriptionAttribute), false)
                .OfType<DescriptionAttribute>()
                .FirstOrDefault();
            var displayName = desc?.Description ?? type.ToString();

            // 从 BTypeOption.BusinessTypeConfigs 中读取该业务类型的质检配置
            var config = _bTypeOption.BusinessTypeConfigs
                .FirstOrDefault(c => c.BusinessType == type);

            // 从 BTypeOption.PhotoStoreConfigs 中读取该业务类型的照片存储配置
            var storeConfig = _bTypeOption.PhotoStoreConfigs
                .FirstOrDefault(c => c.BusinessType == type);

            var item = new BTypeItem
            {
                Type = type,
                DisplayName = displayName,
                IsChecked = (businessTypeValue & (int)type) != 0,
                QualityValidateEnabled = config?.QualityValidateEnabled ?? false,
                PhotoStoreEnabled = storeConfig?.PhotoStoreEnabled ?? false
            };

            // 订阅 IsChecked 变化事件，增量刷新 EnabledBusinessTypes
            item.IsCheckedChanged += RefreshEnabledBusinessTypes;

            // 填充可选质检插件列表（每个业务类型创建独立实例，避免 IsSelected 状态共享）
            foreach (var plugin in QualityValidatePlugins)
            {
                item.AvailablePlugins.Add(new PluginSelectableItem(plugin.Key, plugin.Metadata)
                {
                    GroupName = item.QualityValidateGroupName
                });
            }

            // 订阅质检插件的选中变化，反向同步到 SelectedPlugin
            foreach (var plugin in item.AvailablePlugins)
            {
                plugin.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(PluginSelectableItem.IsSelected) && plugin.IsSelected)
                    {
                        item.SelectedPlugin = plugin;
                    }
                };
            }

            // 在 AvailablePlugins 填充完毕后，根据保存的 Key 设置选中项（RadioButton 才能正确回显）
            if (!string.IsNullOrEmpty(config?.SelectedPluginKey))
            {
                item.SelectedPlugin = item.AvailablePlugins.FirstOrDefault(p => p.Key == config.SelectedPluginKey);
            }

            // 填充可选照片存储插件列表，并恢复选中状态
            foreach (var plugin in PhotoStorePlugins)
            {
                item.AvailableStorePlugins.Add(new StorePluginSelectableItem(plugin.Key, plugin.Metadata)
                {
                    IsSelected = storeConfig?.SelectedPluginKeys?.Contains(plugin.Key) ?? false
                });
            }

            BusinessTypeOptions.Add(item);
        }
    }

    [RelayCommand]
    private void SaveSettings()
    {
        try
        {
            // 1. 保存选中的业务类型到 BTypeOption
            _bTypeOption.BusinessType = (BusinessTypeEnum)0;
            foreach (var item in BusinessTypeOptions)
            {
                if (item.IsChecked)
                {
                    _bTypeOption.BusinessType |= item.Type;
                }
            }

            // 2. 保存业务编码相关字段到 BTypeOption
            _bTypeOption.BusinessNoType = BusinessNoType;
            _bTypeOption.Prefix = Prefix;
            _bTypeOption.AreaCode = AreaCode;
            _bTypeOption.DefaultBusinessType = DefaultBusinessType;

            // 3. 保存业务类型的质检配置到 BTypeOption
            _bTypeOption.BusinessTypeConfigs.Clear();
            foreach (var item in BusinessTypeOptions)
            {
                _bTypeOption.BusinessTypeConfigs.Add(new BusinessTypeQualityValidateConfig
                {
                    BusinessType = item.Type,
                    QualityValidateEnabled = item.QualityValidateEnabled,
                    SelectedPluginKey = item.SelectedPluginKey
                });
            }

            // 4. 保存业务类型的照片存储配置到 BTypeOption
            _bTypeOption.PhotoStoreConfigs.Clear();
            foreach (var item in BusinessTypeOptions)
            {
                _bTypeOption.PhotoStoreConfigs.Add(new BusinessTypePhotoStoreConfig
                {
                    BusinessType = item.Type,
                    PhotoStoreEnabled = item.PhotoStoreEnabled,
                    SelectedPluginKeys = item.AvailableStorePlugins
                        .Where(p => p.IsSelected)
                        .Select(p => p.Key)
                        .ToList()
                });
            }

            _bTypeOption.SaveToFile();

            StatusMessage = "配置已保存";
        }
        catch (Exception ex)
        {
            StatusMessage = $"保存失败：{ex.Message}";
        }
    }
}

/// <summary>
/// 业务类型选项（UI项）
/// </summary>
public partial class BTypeItem : ObservableObject
{
    private BusinessTypeEnum _type;
    private string _displayName = string.Empty;
    private bool _isChecked;
    private bool _qualityValidateEnabled;
    private string? _selectedPluginKey;
    private PluginSelectableItem? _selectedPlugin;
    private bool _photoStoreEnabled;

    /// <summary>
    /// 当 IsChecked 变化时触发，用于通知父 ViewModel 刷新已启用列表
    /// </summary>
    public event Action<BTypeItem>? IsCheckedChanged;

    public BusinessTypeEnum Type
    {
        get => _type;
        set => SetProperty(ref _type, value);
    }

    public string DisplayName
    {
        get => _displayName;
        set => SetProperty(ref _displayName, value);
    }

    public bool IsChecked
    {
        get => _isChecked;
        set
        {
            if (SetProperty(ref _isChecked, value))
            {
                IsCheckedChanged?.Invoke(this);
            }
        }
    }

    /// <summary>
    /// 是否开启照片质量检测
    /// </summary>
    public bool QualityValidateEnabled
    {
        get => _qualityValidateEnabled;
        set => SetProperty(ref _qualityValidateEnabled, value);
    }

    /// <summary>
    /// 选中的照片质量检测插件 Key
    /// </summary>
    public string? SelectedPluginKey
    {
        get => _selectedPluginKey;
        set
        {
            if (SetProperty(ref _selectedPluginKey, value))
            {
                // 同步 SelectedPlugin
                var matching = AvailablePlugins.FirstOrDefault(p => p.Key == value);
                if (matching != _selectedPlugin)
                    SelectedPlugin = matching;
            }
        }
    }

    /// <summary>
    /// 是否开启照片存储
    /// </summary>
    public bool PhotoStoreEnabled
    {
        get => _photoStoreEnabled;
        set => SetProperty(ref _photoStoreEnabled, value);
    }

    /// <summary>
    /// 质检插件 RadioButton 分组名（基于业务类型，确保不同业务类型互不影响）
    /// </summary>
    public string QualityValidateGroupName => $"QualityValidate_{Type}";


    /// <summary>
    /// 可选的照片存储插件列表（含完整元数据，支持多选）
    /// </summary>
    public ObservableCollection<StorePluginSelectableItem> AvailableStorePlugins { get; } = [];

    /// <summary>
    /// 是否有可用的照片存储插件
    /// </summary>
    public bool HasAvailableStorePlugins => AvailableStorePlugins.Count > 0;

    /// <summary>
    /// 选中的插件可选项（ComboBox 双向绑定对象）
    /// </summary>
    public PluginSelectableItem? SelectedPlugin
    {
        get => _selectedPlugin;
        set
        {
            if (SetProperty(ref _selectedPlugin, value))
            {
                // 同步所有 RadioButton 的 IsSelected 状态（确保同组互斥）
                foreach (var p in AvailablePlugins)
                {
                    p.IsSelected = p == value;
                }

                // 同步 SelectedPluginKey
                if (value?.Key != _selectedPluginKey)
                    SelectedPluginKey = value?.Key;
            }
        }
    }

    /// <summary>
    /// 可选的照片质量检测插件列表（含完整元数据）
    /// </summary>
    public ObservableCollection<PluginSelectableItem> AvailablePlugins { get; } = [];
}

/// <summary>
/// 质检插件可选项（显示名称+描述+版本，支持单选 RadioButton 绑定）
/// </summary>
public partial class PluginSelectableItem : ObservableObject
{
    /// <summary>插件 Key（服务注册 Key）</summary>
    public string Key { get; }

    /// <summary>插件元数据</summary>
    public EmpTech.QualityValidate.Bases.PluginMetadata Metadata { get; }

    /// <summary>UI 显示文本：名称 (描述) v版本号</summary>
    public string DisplayName => $"{Metadata.Name}  ({Metadata.Description})  v{Metadata.Version}";

    /// <summary>是否被选中（RadioButton 双向绑定用）</summary>
    [ObservableProperty]
    private bool _isSelected;

    /// <summary>RadioButton 分组名（按业务类型隔离）</summary>
    public string GroupName { get; set; } = string.Empty;

    public PluginSelectableItem(string key, EmpTech.QualityValidate.Bases.PluginMetadata metadata)
    {
        Key = key;
        Metadata = metadata;
    }
}

/// <summary>
/// 照片存储插件可选项（支持多选勾选）
/// </summary>
public partial class StorePluginSelectableItem : ObservableObject
{
    /// <summary>插件 Key（服务注册 Key）</summary>
    public string Key { get; }

    /// <summary>插件元数据</summary>
    public EmpTech.PhotoStore.Bases.PluginMetadata Metadata { get; }

    /// <summary>UI 显示文本：名称 (描述) v版本号</summary>
    public string DisplayName => $"{Metadata.Name}  ({Metadata.Description})  v{Metadata.Version}";

    /// <summary>是否被选中</summary>
    [ObservableProperty]
    private bool _isSelected;

    public StorePluginSelectableItem(string key, EmpTech.PhotoStore.Bases.PluginMetadata metadata)
    {
        Key = key;
        Metadata = metadata;
    }
}

/// <summary>
/// IsChecked → 背景色转换器（选中浅蓝，未选中白色）
/// </summary>
public class CheckedToBackgroundConverter : Avalonia.Data.Converters.IValueConverter
{
    public static CheckedToBackgroundConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        if (value is true)
            return new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromArgb(0xFF, 0xE3, 0xF2, 0xFD));
        return new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.White);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => Avalonia.Data.BindingNotification.UnsetValue;
}
