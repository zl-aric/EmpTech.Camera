using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Core.Enums;
using System;

namespace EmpTech.Camera.App.Settings.OCR;

public partial class OCRSettingModel : SettingModelBase<OCROption>
{
    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));

    [ObservableProperty] private PeripheralDeviceRuntime _runtime;

    [ObservableProperty] private int _mockTime;

    [ObservableProperty] private int _retryTimes;
    
    [ObservableProperty] private int _ledIndex;
    
    public OCRSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}