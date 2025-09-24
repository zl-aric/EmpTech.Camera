using System.Collections.Generic;

namespace EmpTech.Camera.App.Settings.WorkTime;

public class WorkTimeOption
{
    public bool Enable { get; set; }

    public List<WorkTimePeriod> Periods { get; set; }
}