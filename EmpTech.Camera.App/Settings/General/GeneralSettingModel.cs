using System;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Enums;

namespace EmpTech.Camera.App.Settings.General;

public partial class GeneralSettingModel : SettingModelBase<GeneralOption>
{
    public Array DeviceTypes { get; } = Enum.GetValues(typeof(IdentityDeviceType));
    
    [ObservableProperty] private IdentityDeviceType _deviceType;

    public GeneralSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}