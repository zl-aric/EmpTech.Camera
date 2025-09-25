using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using EmpTech.Camera.Utils.Extension;

namespace EmpTech.Camera.App.Settings.WorkTime;

public partial class WorkTimeSettingModel : SettingModelBase<WorkTimeOption>
{
    [ObservableProperty] private bool enabled;

    [ObservableProperty] private ObservableCollection<WorkTimePeriod> periods = new();


    public WorkTimeSettingModel() : base()
    {
        LoadSettings();
    }

    private void LoadSettings()
    {
        Enabled = Option.Enable;
        Periods = new ObservableCollection<WorkTimePeriod>(Option.Periods ?? []);
    }

    [RelayCommand]
    private void AddPeriod()
    {
        Periods.Add(new WorkTimePeriod { StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(17, 0, 0) });
    }

    [RelayCommand]
    private void RemovePeriod(WorkTimePeriod period)
    {
        if (Periods.Count > 1)
        {
            Periods.Remove(period);
        }
    }

    protected override void OnSaveSettings()
    {
        Option.Enable = this.Enabled;
        Option.Periods = new List<WorkTimePeriod>(this.Periods);
    }
}