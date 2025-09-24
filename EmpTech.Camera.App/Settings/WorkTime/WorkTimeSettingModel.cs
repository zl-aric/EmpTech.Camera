using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using EmpTech.Camera.Utils.Extension;

namespace EmpTech.Camera.App.Settings.WorkTime;

public partial class WorkTimeSettingModel : SettingModelBase
{
    [ObservableProperty] private bool enabled;

    [ObservableProperty] private ObservableCollection<WorkTimePeriod> periods = new();

    private WorkTimeOption _workTimeOption;

    public WorkTimeSettingModel()
    {
        // 初始化默认值
        _workTimeOption = WorkTimeOption.LoadFromFile();
        LoadSettings();
    }
    
    private void LoadSettings()
    {
        Enabled = _workTimeOption.Enable;
        Periods = new ObservableCollection<WorkTimePeriod>(_workTimeOption.Periods ?? new List<WorkTimePeriod>());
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

    [RelayCommand]
    private void SaveSettings()
    {
        // 更新 WorkTimeOption 对象
        _workTimeOption.Enable = this.Enabled;
        _workTimeOption.Periods = new List<WorkTimePeriod>(this.Periods);
        
        // 保存到独立的配置文件
        _workTimeOption.SaveToFile();
    }
}