namespace EmpTech.Camera.Service.Enums;

/// <summary>
/// 认证方式的类型
/// </summary>
public enum AuthType
{
    /// <summary>
    /// 未知的
    /// </summary>
    None,
    
    /// <summary>
    /// 通过扫描身份证
    /// </summary>
    AuthByScanIdCard,
    
    /// <summary>
    /// 通过输入身份证
    /// </summary>
    AuthByInputIdCard,
    
    /// <summary>
    /// 通过扫描护照
    /// </summary>
    AuthByScanPassport,
    
    /// <summary>
    /// 通过输入身份证
    /// </summary>
    AuthByInputPassport,
    
    /// <summary>
    /// 通过扫描港澳台通行证
    /// </summary>
    AuthByScanPermit,
    
    /// <summary>
    /// 通过输入港澳台通行证
    /// </summary>
    AuthByInputPermit,
    
    /// <summary>
    /// 通过输入回乡证
    /// </summary>
    AuthByInputReentryPermit
}