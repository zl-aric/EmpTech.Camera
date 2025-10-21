using EmpTech.Core.Enums;
using EmpTech.Core.Option;

namespace EmpTech.DisOCRReader;

public class OCROption : BaseOption<OCROption>
{
    public OCROption()
    {
        Runtime = PeripheralDeviceRuntime.Mock;
        MockTime = 10;
        Retryable = true;
        RetryTimes = 2;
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