using System;
using System.Collections.Generic;
using System.IO;
using EmpTech.Camera.App.Navigation;
using Newtonsoft.Json;
using EmpTech.Camera.App.Settings;
using EmpTech.Camera.App.ViewModels;

namespace EmpTech.Camera.App.Settings.WorkTime;

public class WorkTimeOption : BaseOption<WorkTimeOption>
{
    public bool Enable { get; set; }

    public List<WorkTimePeriod> Periods { get; set; }
    
    public WorkTimeOption()
    {
        // 设置默认值
        Enable = true;
        Periods =
        [
            new WorkTimePeriod
            {
                StartTime = new System.TimeSpan(9, 0, 0),
                EndTime = new System.TimeSpan(10, 0, 0)
            }
        ];
    }
    
    
    // 检查当前时间是否在工作时间内
    public bool IsInWorkTime()
    {
        if (!this.Enable)
            return false;
        var now = DateTime.Now;
        var currentTime = now.TimeOfDay;

        foreach (var period in this.Periods)
        {
            if (currentTime >= period.StartTime && currentTime <= period.EndTime)
            {
                return true;
            }
        }

        return false;
    }
}