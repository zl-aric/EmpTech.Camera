using System.ComponentModel;

namespace EmpTech.Core.Enums;

/// <summary>
/// 性别
/// </summary>
public enum SexType
{
    [Description("男")] Man = 1,
    [Description("女")] Women = 2,
    [Description("其他")] Unknown = 9
}