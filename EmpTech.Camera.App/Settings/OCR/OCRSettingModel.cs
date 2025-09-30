using System;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.OCR;

namespace EmpTech.Camera.App.Settings.OCR;

public partial class OCRSettingModel : SettingModelBase<OCROption>
{
    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));

    [ObservableProperty] private PeripheralDeviceRuntime _runtime;

    [ObservableProperty] private int _mockTime;

    [ObservableProperty] private bool _retryable;

    [ObservableProperty] private int _retryTimes;
    
    public OCRSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}