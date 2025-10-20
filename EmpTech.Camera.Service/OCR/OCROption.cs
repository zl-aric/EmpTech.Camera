using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Core;

namespace EmpTech.Camera.Service.OCR;

public class OCROption : BaseOption<OCROption>
{
    public OCROption()
    {
        this.Runtime = PeripheralDeviceRuntime.Mock;
        this.MockTime = 10;
        this.Retryable = true;
        this.RetryTimes = 2;
    }

    /// <summary>
    /// 运行时
    /// </summary>
    public PeripheralDeviceRuntime Runtime { get; set; }

    /// <summary>
    /// 运行时为模拟时才生效 秒
    /// </summary>
    public int MockTime { get; set; }

    /// <summary>
    /// 失败时是否重试
    /// </summary>
    public bool Retryable { get; set; }

    /// <summary>
    /// 最多重试次数
    /// </summary>
    public int RetryTimes { get; set; }
}