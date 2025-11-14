using EmpTech.Camera.Data.Base;

namespace EmpTech.Camera.Data.Entities;

public class PageVisit : BaseEntity
{
    /// <summary>
    /// 页面名称
    /// </summary>
    public string PageName { get; set; }
    
    /// <summary>
    /// 进入时间
    /// </summary>
    public DateTime EnterTime { get; set; }

    /// <summary>
    /// 离开时间
    /// </summary>
    public DateTime LeaveTime { get; set; }
    
    /// <summary>
    /// 持续时长
    /// </summary>
    public double Duration { get; set; }

    /// <summary>
    /// 流程ID
    /// </summary>
    public long FlowId { get; set; }
    public BusinessFlow BusinessFlow { get; set; }
    
    public List<PageEvent> PageEvents { get; set; } = [];
}