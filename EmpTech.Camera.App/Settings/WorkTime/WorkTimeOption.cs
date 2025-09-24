using System.Collections.Generic;

namespace EmpTech.Camera.App.Settings;

public class WorkTimeOption
{
    public bool Enable { get; set; }

    public List<WorkTimePeriod> Periods { get; set; }
}