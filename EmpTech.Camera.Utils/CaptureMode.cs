using System.ComponentModel;

namespace EmpTech.Camera.Utils;

public enum CaptureMode
{
    /// <summary>
    /// 单功能拍照
    /// </summary>
    [Description("单功能拍照")]
    Single,
    
    /// <summary>
    /// 多功能拍照
    /// </summary>
    [Description("多功能拍照")]
    Multi
}