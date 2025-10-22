using EmpTech.Core.Enums;
using EmpTech.Core.Option;

namespace EmpTech.Camera.App.Settings.OCR;

public class OCROption : BaseOption<OCROption>
{
    public OCROption()
    {
        Runtime = PeripheralDeviceRuntime.Mock;
        Retryable = true;
        RetryTimes = 2;
    }

    /// <summary>
    /// 运行时
    /// </summary>
    public PeripheralDeviceRuntime Runtime { get; set; }

    /// <summary>
    /// 失败时是否重试
    /// </summary>
    public bool Retryable { get; set; }

    /// <summary>
    /// 最多重试次数
    /// </summary>
    public int RetryTimes { get; set; }
}