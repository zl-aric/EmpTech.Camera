using EmpTech.Core.Enums;
using EmpTech.Core.Option;

namespace EmpTech.Camera.App.Settings.OCR;

public class OCROption : BaseOption<OCROption>
{
    public OCROption()
    {
        Runtime = PeripheralDeviceRuntime.Mock;
        RetryTimes = 2;
        LedIndex = 9;
    }

    /// <summary>
    /// 运行时
    /// </summary>
    public PeripheralDeviceRuntime Runtime { get; set; }
    
    /// <summary>
    /// 最多重试次数
    /// </summary>
    public int RetryTimes { get; set; }

    /// <summary>
    /// LED灯位
    /// </summary>
    public int LedIndex { get; set; }
}