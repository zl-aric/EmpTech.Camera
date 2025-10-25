using System.ComponentModel;

namespace EmpTech.DisIOControl
{
    public enum LedStatusType
    {
        [Description("灭灯")]
        Closed = 0,

        [Description("亮灯")]
        Opened = 1,

        [Description("闪烁")]
        Blinking = 2
    }
}
