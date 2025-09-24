using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using EmpTech.Camera.App.Settings;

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
}