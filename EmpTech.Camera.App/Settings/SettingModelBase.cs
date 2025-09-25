using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Settings.WorkTime;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.Settings;

public partial class SettingModelBase<T> : ObservableObject
    where T : BaseOption<T>, new()
{
    protected T Option { get; set; }

    public SettingModelBase()
    {
        Option = BaseOption<T>.LoadFromFile();
    }

    protected virtual void OnSaveSettings()
    {
    }

    [RelayCommand]
    private void SaveSettings()
    {
        OnSaveSettings();
        Option.SaveToFile();
    }
}