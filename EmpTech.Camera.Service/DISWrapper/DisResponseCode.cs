namespace EmpTech.Camera.Service.DISWrapper;

/// <summary>
/// DIS系统响应码常量定义
/// </summary>
public static class DisResponseCode
{
    /// <summary>
    /// 成功响应码
    /// </summary>
    public const string Success = "0";
    
    /// <summary>
    /// 任务被强制取消响应码
    /// </summary>
    public const string Cancelled = "1030";
    
    /// <summary>
    /// 处理中/Trace消息响应码
    /// </summary>
    public const string Processing = "1031";
}