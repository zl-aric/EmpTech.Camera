using System;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.Service.Enums;

namespace EmpTech.Camera.App.Settings.TakePhoto;

public partial class TakePhotoSettingModel : SettingModelBase<TakePhotoOption>
{
    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));

    [ObservableProperty] private int _tipReadTime;

    [ObservableProperty] private bool _autoSkipEnabled;

    [ObservableProperty] private PeripheralDeviceRuntime _runtime;

    [ObservableProperty] private bool _restrictionEnable;

    [ObservableProperty] private int _takePhotoTimes;

    [ObservableProperty] private int _intervalTime;

    [ObservableProperty] private bool _showReTakeButton;

    [ObservableProperty] private bool _forcepassEnable;

    [ObservableProperty] private int _autoSelectPhotoTime;

    public TakePhotoSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}