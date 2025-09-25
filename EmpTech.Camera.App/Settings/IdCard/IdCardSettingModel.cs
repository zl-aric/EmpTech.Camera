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

    [ObservableProperty] private bool _retryable;

    [ObservableProperty] private int _retryTimes;

    [ObservableProperty] private bool _expiryDateValidated;

    [ObservableProperty] private int _minAge;

    [ObservableProperty] private bool _enableInputName;

    public IdCardSettingModel() : base()
    {
        this.MockTime = Option.MockTime;
        this.Runtime = Option.Runtime;
        this.Retryable = Option.Retryable;
        this.RetryTimes = Option.RetryTimes;
        this.ExpiryDateValidated = Option.ExpiryDateValidated;
        this.MinAge = Option.MinAge;
        this.EnableInputName = Option.EnableInputName;
    }

    protected override void OnSaveSettings()
    {
        Option.MockTime = this.MockTime;
        Option.Runtime = this.Runtime;
        Option.Retryable = this.Retryable;
        Option.RetryTimes = this.RetryTimes;
        Option.ExpiryDateValidated = this.ExpiryDateValidated;
        Option.MinAge = this.MinAge;
        Option.EnableInputName = this.EnableInputName;
    }
}