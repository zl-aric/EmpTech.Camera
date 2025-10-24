using System.ComponentModel;

namespace EmpTech.Core.Enums;

/// <summary>
/// 照片打印模板类型
/// </summary>
public enum PhotoTemplateType
{
    /// <summary>
    /// 小照片 4*3
    /// </summary>
    [Description("1寸照片")]
    SmallTemplate,

    /// <summary>
    /// 大照片 2*@
    /// </summary>
    [Description("2寸照片")]
    LargeTemplate
}