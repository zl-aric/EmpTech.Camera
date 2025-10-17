using System;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.IDCard;

namespace EmpTech.Camera.App.Settings.IdCard;

public partial class IdCardSettingModel : SettingModelBase<IdCardOption>
{
    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));

    [ObservableProperty] private PeripheralDeviceRuntime _runtime;

    [ObservableProperty] private int _mockTime;
    
    [ObservableProperty] private int _retryTimes;

    [ObservableProperty] private bool _expiryDateValidated;

    [ObservableProperty] private int _minAge;

    [ObservableProperty] private bool _enableInputName;

    public IdCardSettingModel() : base()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}