using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Settings;
using EmpTech.DisService;

namespace EmpTech.Camera.App.Settings.DisWebSocket;

[Menu(2, Name = "DisWebSocket")]
public partial class DisWebSocketSettingModel : SettingModelBase<DisWebSocketOption, DisWebSocketExtenOption>
{
    [ObservableProperty] private string _DisAppName;
    [ObservableProperty] private int _restartDelayMs;
    [ObservableProperty] private string _disAddress;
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