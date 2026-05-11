using System.ComponentModel;

namespace EmpTech.Camera.App.Enums;

public enum BusinessNoType
{
    /// <summary>
    /// 自定义
    /// </summary>
    [Description("自定义(X+四位设备编号+八位年月日+四位自增编号)")] Custom = 0,

    /// <summary>
    /// 证件号码
    /// </summary>
    [Description("证件号码")] DocumentNo = 1,
    //
    // /// <summary>
    // /// 通过航信生成
    // /// </summary>
    // [Description("通过航信接口生成")] GetByHx = 2,
}