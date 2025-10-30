using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.Service.Enums;
using EmpTech.Core.Enums;

namespace EmpTech.Camera.App.Settings.General;

public partial class GeneralSettingModel : SettingModelBase<GeneralOption>
{
    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));
    public Array DeviceTypes { get; } = Enum.GetValues(typeof(IdentityDeviceType));
    public Array BusinessTypes { get; } = Enum.GetValues(typeof(BusinessType));
    
    public Array BusinessNoTypes { get; } = Enum.GetValues(typeof(BusinessNoType));

    [ObservableProperty] private BusinessNoType _businessNoType;
    [ObservableProperty] private string _deviceNo;
    [ObservableProperty] private IdentityDeviceType _deviceType;
    [ObservableProperty] private string _areaCode;
    [ObservableProperty] private string _prefix;
    [ObservableProperty] private string _organization;
    [ObservableProperty] private string _versionInfo;
    /// <summary>
    /// OC控制板运行时
    /// </summary>
    [ObservableProperty] private PeripheralDeviceRuntime _iOControlRuntime;
    
    public ObservableCollection<BusinessType> SelectedBusinessTypes { get; } = [];
    
    public ObservableCollection<BusinessTypeOption> BusinessTypeOptions { get; } = [];

    public GeneralSettingModel()
    {
        CopyFromOption();
        // 初始化选中的业务类型
        LoadSelectedBusinessTypesFromOption();
        // 初始化业务类型选项
        InitializeBusinessTypeOptions();
    }

    private void LoadSelectedBusinessTypesFromOption()
    {
        SelectedBusinessTypes.Clear();
        var businessTypeValue = (int)Option.BusinessType;
        
        // 遍历所有业务类型并检查哪些被选中
        foreach (BusinessType type in Enum.GetValues(typeof(BusinessType)))
        {
            if ((businessTypeValue & (int)type) != 0)
            {
                SelectedBusinessTypes.Add(type);
            }
        }
    }
    
    private void InitializeBusinessTypeOptions()
    {
        BusinessTypeOptions.Clear();
        var businessTypeValue = (int)Option.BusinessType;
        
        foreach (BusinessType type in Enum.GetValues(typeof(BusinessType)))
        {
            var field = type.GetType().GetField(type.ToString());
            var desc = field?.GetCustomAttributes(typeof(DescriptionAttribute), false)
                .OfType<DescriptionAttribute>()
                .FirstOrDefault();
            var displayName = desc?.Description ?? type.ToString();
            
            BusinessTypeOptions.Add(new BusinessTypeOption
            {
                Type = type,
                DisplayName = displayName,
                IsChecked = (businessTypeValue & (int)type) != 0
            });
        }
    }

    protected override void OnSaveSettings()
    {
        // 将选中的业务类型保存回选项
        Option.BusinessType = (BusinessType)0;  // 使用0表示没有选择任何业务类型
        foreach (var option in BusinessTypeOptions)
        {
            if (option.IsChecked)
            {
                Option.BusinessType |= option.Type;
            }
        }
        CopyToOption();
    }
    
    // 添加一个属性用于绑定到UI，表示当前选中的业务类型值
    // public BusinessType BusinessType
    // {
    //     get
    //     {
    //         var result = (BusinessType)0;  // 使用0表示没有选择任何业务类型
    //         foreach (var option in BusinessTypeOptions)
    //         {
    //             if (option.IsChecked)
    //             {
    //                 result |= option.Type;
    //             }
    //         }
    //         return result;
    //     }
    //     set
    //     {
    //         foreach (var option in BusinessTypeOptions)
    //         {
    //             option.IsChecked = ((value & option.Type) == option.Type);
    //         }
    //     }
    // }
}

public class BusinessTypeOption : ObservableObject
{
    private BusinessType _type;
    private string _displayName = string.Empty;
    private bool _isChecked;

    public BusinessType Type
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
        set => SetProperty(ref _isChecked, value);
    }
}