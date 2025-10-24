using System.ComponentModel;

namespace EmpTech.Core.Enums;

/// <summary>
/// 外设运行时
/// </summary>
public enum PeripheralDeviceRuntime
{
    /// <summary>
    /// 模拟
    /// </summary>
    [Description("模拟设备")]
    Mock,

    /// <summary>
    /// 真实
    /// </summary>
    [Description("真实设备")]
    Real
}