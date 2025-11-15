using EmpTech.Camera.Data.Base;
using EmpTech.Camera.Data.Enums;

namespace EmpTech.Camera.Data.Entities;

public class PageEvent : BaseEntity
{
    /// <summary>
    /// 事件名称
    /// </summary>
    public string EventName { get; set; }
    
    /// <summary>
    /// 事件开始时间
    /// </summary>
    public DateTime EventStartTime { get; set; }

    /// <summary>
    /// 事件结束时间
    /// </summary>
    public DateTime EventEndTime { get; set; }

    /// <summary>
    /// 事件状态
    /// </summary>
    public EventState EventState { get; set; }

    public double Duration { get; set; }
    
    /// <summary>
    /// 错误编码
    /// </summary>
    public string? ErrorCode { get; set; }

    /// <summary>
    /// 异常信息
    /// </summary>
    public string? ErrorMessage { get; set; }
    
    /// <summary>
    /// 页面ID
    /// </summary>
    public long PageId { get; set; }

    public PageVisit PageVisit { get; set; }
}