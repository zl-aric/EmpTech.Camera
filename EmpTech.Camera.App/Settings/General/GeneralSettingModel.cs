using System;
using EmpTech.Camera.App.Settings;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Core.Enums;

namespace EmpTech.Camera.App.Settings.General;

[Menu(3, Name = "General")]
public partial class GeneralSettingModel : SettingModelBase<GeneralOption>
{
    public Array CaptureModes { get; } = Enum.GetValues(typeof(CaptureMode));
    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));
    public Array DeviceTypes { get; } = Enum.GetValues(typeof(IdentityDeviceType));

    [ObservableProperty] private CaptureMode _captureMode;
    [ObservableProperty] private string _deviceNo;
    [ObservableProperty] private IdentityDeviceType _deviceType;
    [ObservableProperty] private string _organization;
    [ObservableProperty] private PeripheralDeviceRuntime _iOControlRuntime;
    [ObservableProperty] private PeripheralDeviceRuntime _hXWebServiceRuntime;

    public GeneralSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}