using CommunityToolkit.Mvvm.ComponentModel;

namespace EmpTech.Camera.App.Settings.WorkTime;

public partial class WorkTimeSettingModel : SettingModelBase
{
    [ObservableProperty] private bool enabled;
}