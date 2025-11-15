using System.ComponentModel;

namespace EmpTech.Camera.Data.Enums;

/// <summary>
/// 认证方式的类型
/// </summary>
public enum AuthType
{
    /// <summary>
    /// 未知的
    /// </summary>
    [Description("未知的")]
    None,

    /// <summary>
    /// 通过扫描身份证
    /// </summary>
    [Description("读取身份证")]
    AuthByScanIdCard,

    /// <summary>
    /// 通过输入身份证
    /// </summary>
    [Description("输入身份证")]
    AuthByInputIdCard,

    /// <summary>
    /// 通过扫描护照
    /// </summary>
    [Description("读取护照")]
    AuthByScanPassport,

    /// <summary>
    /// 通过输入护照
    /// </summary>
    [Description("输入护照号")]
    AuthByInputPassport,

    /// <summary>
    /// 通过输入台胞证
    /// </summary>
    [Description("输入台胞证")]
    AuthByInputTWPermit,

    /// <summary>
    /// 通过输入回乡证（香港，澳门）
    /// </summary>
    [Description("输入回乡证")]
    AuthByInputHKPermit
}