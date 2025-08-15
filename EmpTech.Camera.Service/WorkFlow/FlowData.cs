using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.Lifetime;

namespace EmpTech.Camera.Service.WorkFlow;

/// <summary>
/// 数据流
/// </summary>
public class FlowData : IScopedService
{
    public FlowData()
    {
        this.BusinessNo = Guid.NewGuid();
    }

    /// <summary>
    /// 业务编号
    /// </summary>
    public Guid BusinessNo { get; private set; }

    /// <summary>
    /// 认证方式
    /// </summary>
    public AuthType AuthType { get; set; }

    /// <summary>
    /// 认证主体
    /// </summary>
    public AuthObjectType AuthObjectType { get; set; }

    /// <summary>
    /// 业务类型
    /// </summary>
    public BusinessType BusinessType { get; set; }

    /// <summary>
    /// 身份证号码
    /// </summary>
    public string IdCardNo { get; set; }
}