using EmpTech.Camera.Data.Base;
using EmpTech.Camera.Data.Enums;

namespace EmpTech.Camera.Data.Entities;

/// <summary>
/// 业务数据记录
/// </summary>
public class BusinessFlow : BaseEntity
{
    /// <summary>
    /// 认证方式
    /// </summary>
    public AuthType AuthType { get; set; }

    /// <summary>
    /// 业务类型
    /// </summary>
    public BusinessType BusinessType { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    public DateTime EndTime { get; set; }

    /// <summary>
    /// 持续时长
    /// </summary>
    public double Duration { get; set; }

    /// <summary>
    /// 流程状态
    /// </summary>
    public FlowStates FlowState { get; set; }

    /// <summary>
    /// 错误编码
    /// </summary>
    public string? ErrorCode { get; set; }

    /// <summary>
    /// 异常信息
    /// </summary>
    public string? ErrorMessage { get; set; }
    
    /// <summary>
    /// 页面访问记录
    /// </summary>
    public List<PageVisit> PageVisits { get; set; } = [];
}