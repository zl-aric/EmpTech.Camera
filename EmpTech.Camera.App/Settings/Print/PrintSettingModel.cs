using System;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.Printer;

namespace EmpTech.Camera.App.Settings.Print;

public partial class PrintSettingModel : SettingModelBase<PrintOption>
{
    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));

    [ObservableProperty] private bool _a4Enabled;

    [ObservableProperty] private PeripheralDeviceRuntime _a4Runtime;

    [ObservableProperty] private string _a4Station;

    [ObservableProperty] private bool _entrySlipEnabled;

    [ObservableProperty] private PeripheralDeviceRuntime _entrySlipRuntime;

    [ObservableProperty] private string _entrySlipStation;

    [ObservableProperty] private bool _nameEncrypted;

    [ObservableProperty] private bool _photoPrintEnabled;

    [ObservableProperty] private PeripheralDeviceRuntime _photoRuntime;

    [ObservableProperty] private string _photoStation;

    [ObservableProperty] private bool _chargeOrNot;

    [ObservableProperty] private bool _needAdminConfirm;

    public PrintSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}