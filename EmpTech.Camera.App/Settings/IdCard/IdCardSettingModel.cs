using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Settings;
using EmpTech.Core.Enums;
using System;

namespace EmpTech.Camera.App.Settings.IdCard;

[Menu(5, GroupName = "外设配置")]
public partial class IdCardSettingModel : SettingModelBase<IdCardOption>
{
    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));

    [ObservableProperty] private PeripheralDeviceRuntime _runtime;

    [ObservableProperty] private int _retryTimes;

    [ObservableProperty] private bool _expiryDateValidated;

    [ObservableProperty] private int _minAge;

    [ObservableProperty] private bool _enableInputName;

    [ObservableProperty] private int _ledIndex;

    public IdCardSettingModel() : base()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}