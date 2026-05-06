using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using EmpTech.Camera.App.Settings;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Core.Enums;
using EmpTech.Core.Option;
using BusinessTypeEnum = EmpTech.Camera.Data.Enums.BusinessType;

namespace EmpTech.Camera.App.Settings.General;

[Menu(3)]
public partial class GeneralSettingModel : SettingModelBase<GeneralOption>
{
    public Array CaptureModes { get; } = Enum.GetValues(typeof(CaptureMode));
    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));
    public Array DeviceTypes { get; } = Enum.GetValues(typeof(IdentityDeviceType));
    public Array BusinessNoTypes { get; } = Enum.GetValues(typeof(BusinessNoType));

    [ObservableProperty] private CaptureMode _captureMode;
    [ObservableProperty] private string _deviceNo;
    [ObservableProperty] private IdentityDeviceType _deviceType;
    [ObservableProperty] private string _organization;
    [ObservableProperty] private PeripheralDeviceRuntime _iOControlRuntime;
    [ObservableProperty] private PeripheralDeviceRuntime _hXWebServiceRuntime;
    [ObservableProperty] private BusinessNoType _businessNoType;

    public ObservableCollection<BusinessTypeItem> BusinessTypeOptions { get; } = [];

    /// <summary>
    /// 已启用的业务类型列表（供默认主业务类型 ComboBox 选择）
    /// </summary>
    public ObservableCollection<BusinessTypeEnum> EnabledBusinessTypes { get; } = [];

    /// <summary>
    /// 默认的主业务类型
    /// </summary>
    [ObservableProperty]
    private BusinessTypeEnum _defaultBusinessType;

    /// <summary>
    /// 状态消息
    /// </summary>
    [ObservableProperty]
    private string _statusMessage = "";

    public GeneralSettingModel()
    {
        CopyFromOption();
        InitializeBusinessTypeOptions();
        InitEnabledBusinessTypes();
    }

    private void InitEnabledBusinessTypes()
    {
        foreach (var item in BusinessTypeOptions.Where(i => i.IsChecked))
        {
            EnabledBusinessTypes.Add(item.Type);
        }

        if (EnabledBusinessTypes.Count > 0 && !EnabledBusinessTypes.Contains(DefaultBusinessType))
        {
            DefaultBusinessType = EnabledBusinessTypes[0];
        }
    }

    private void RefreshEnabledBusinessTypes(BusinessTypeItem changedItem)
    {
        if (changedItem.IsChecked)
        {
            if (!EnabledBusinessTypes.Contains(changedItem.Type))
                EnabledBusinessTypes.Add(changedItem.Type);
        }
        else
        {
            EnabledBusinessTypes.Remove(changedItem.Type);
            if (EnabledBusinessTypes.Count > 0 && !EnabledBusinessTypes.Contains(DefaultBusinessType))
            {
                DefaultBusinessType = EnabledBusinessTypes[0];
            }
        }
    }

    private void InitializeBusinessTypeOptions()
    {
        BusinessTypeOptions.Clear();
        var businessTypeValue = (int)Option.BusinessType;

        foreach (BusinessTypeEnum type in Enum.GetValues(typeof(BusinessTypeEnum)))
        {
            var field = type.GetType().GetField(type.ToString());
            var desc = field?.GetCustomAttributes(typeof(DescriptionAttribute), false)
                .OfType<DescriptionAttribute>()
                .FirstOrDefault();
            var displayName = desc?.Description ?? type.ToString();

            var item = new BusinessTypeItem
            {
                Type = type,
                DisplayName = displayName,
                IsChecked = (businessTypeValue & (int)type) != 0
            };

            item.IsCheckedChanged += RefreshEnabledBusinessTypes;
            BusinessTypeOptions.Add(item);
        }
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();

        // 保存选中的业务类型
        Option.BusinessType = (BusinessTypeEnum)0;
        foreach (var item in BusinessTypeOptions)
        {
            if (item.IsChecked)
            {
                Option.BusinessType |= item.Type;
            }
        }

        Option.DefaultBusinessType = DefaultBusinessType;
        
        StatusMessage = "配置已保存";
    }
}

/// <summary>
/// 业务类型选项（UI项）
/// </summary>
public partial class BusinessTypeItem : ObservableObject
{
    private BusinessTypeEnum _type;
    private string _displayName = string.Empty;
    private bool _isChecked;

    public event Action<BusinessTypeItem>? IsCheckedChanged;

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
}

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