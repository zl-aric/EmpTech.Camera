namespace EmpTech.Camera.Service.Enums;

/// <summary>
/// 身份认证的主体
/// </summary>
public enum AuthObjectType
{
    /// <summary>
    /// 未知的
    /// </summary>
    None,
    
    /// <summary>
    /// 内地居民
    /// </summary>
    MainlandResidents,
    
    /// <summary>
    /// 港澳台居民/华侨
    /// </summary>
    OtherResidents,
    
    /// <summary>
    /// 外国人
    /// </summary>
    Foreigner
}