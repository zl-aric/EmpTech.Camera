using System.ComponentModel;

namespace EmpTech.Camera.App.Enums;

/// <summary>
/// 身份认证方式
/// </summary>
public enum IdentityDeviceType
{
    [Description("身份证阅读器")] IdCardReader,

    [Description("护照阅读器")] OCRReader
}