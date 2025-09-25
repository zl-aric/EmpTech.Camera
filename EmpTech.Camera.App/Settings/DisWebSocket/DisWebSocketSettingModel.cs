using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.Settings.DisWebSocket;

public partial class DisWebSocketSettingModel : SettingModelBase<DisWebSocketOption>
{
    [ObservableProperty] private string _disAddress;
    [ObservableProperty] private int _bufferSize;
    [ObservableProperty] private int _retryDelayMs;
    [ObservableProperty] private int _timeoutMarginMs;

    public DisWebSocketSettingModel() : base()
    {
        this.DisAddress = Option.DisAddress;
        this.BufferSize = Option.BufferSize;
        this.RetryDelayMs = Option.RetryDelayMs;
        this.TimeoutMarginMs = Option.TimeoutMarginMs;
    }

    protected override void OnSaveSettings()
    {
        Option.DisAddress = this.DisAddress;
        Option.BufferSize = this.BufferSize;
        Option.RetryDelayMs = this.RetryDelayMs;
        Option.TimeoutMarginMs = this.TimeoutMarginMs;
    }
}