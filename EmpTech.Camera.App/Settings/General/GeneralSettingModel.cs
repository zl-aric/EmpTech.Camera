using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.Service.Enums;

namespace EmpTech.Camera.App.Settings.General;

public partial class GeneralSettingModel : SettingModelBase<GeneralOption>
{
    public Array DeviceTypes { get; } = Enum.GetValues(typeof(IdentityDeviceType));
    public Array BusinessTypes { get; } = Enum.GetValues(typeof(BusinessType));

    [ObservableProperty] private IdentityDeviceType _deviceType;
    public ObservableCollection<BusinessType> SelectedBusinessTypes { get; } = [];

    public GeneralSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}