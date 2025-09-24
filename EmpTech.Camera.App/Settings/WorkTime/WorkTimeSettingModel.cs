using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;

namespace EmpTech.Camera.App.Settings.WorkTime;

public partial class WorkTimeSettingModel : SettingModelBase
{
    [ObservableProperty] private bool enabled;

    [ObservableProperty] private ObservableCollection<WorkTimePeriod> periods = new();

    private IConfiguration _configuration;

    public WorkTimeSettingModel()
    {
        // 初始化默认值
        Enabled = true;
        Periods =
        [
            new WorkTimePeriod
            {
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(12, 0, 0)
            },
            new WorkTimePeriod
            {
                StartTime = new TimeSpan(14, 0, 0),
                EndTime = new TimeSpan(18, 0, 0)
            }
        ];
    }

    public WorkTimeSettingModel(IConfiguration configuration)
    {
        _configuration = configuration;
        LoadSettings();
    }

    private void LoadSettings()
    {
        var workTimeOption = new WorkTimeOption();
        _configuration.GetSection("WorkTimeOption").Bind(workTimeOption);

        Enabled = workTimeOption.Enable;
        Periods = new ObservableCollection<WorkTimePeriod>(workTimeOption.Periods);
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
        // 创建 WorkTimeOption 对象用于保存
        var workTimeOption = new WorkTimeOption
        {
            Enable = this.Enabled,
            Periods = new List<WorkTimePeriod>(this.Periods)
        };

        // 注意：直接修改 appsettings.json 在运行时是不推荐的
        // 通常我们会使用其他持久化机制，如本地配置文件、注册表或数据库
        // 这里只是演示如何构建要保存的数据结构
    }
}