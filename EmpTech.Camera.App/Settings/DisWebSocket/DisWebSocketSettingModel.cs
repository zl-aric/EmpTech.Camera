using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.Settings.DisWebSocket;

public partial class DisWebSocketSettingModel : SettingModelBase<DisWebSocketOption>
{
    [ObservableProperty] private string _DisAppName;
    [ObservableProperty] private string _disAddress;
    [ObservableProperty] private int _restartDelayMs;
    [ObservableProperty] private int _bufferSize;
    [ObservableProperty] private int _retryDelayMs;
    [ObservableProperty] private int _timeoutMarginMs;

    public DisWebSocketSettingModel() : base()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}