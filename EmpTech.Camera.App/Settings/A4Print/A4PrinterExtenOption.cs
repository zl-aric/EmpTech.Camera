using EmpTech.Core.Enums;
using EmpTech.Core.Option;

namespace EmpTech.Camera.App.Settings.A4Print;

public class A4PrinterExtenOption : BaseOption<A4PrinterExtenOption>
{
    /// <summary>
    /// A4打印机是否可用
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// A4打印机运行时
    /// </summary>
    public PeripheralDeviceRuntime Runtime { get; set; }

    /// <summary>
    /// A4打印机重试次数 0表示不能重试
    /// </summary>
    public int RetryTimes { get; set; }
    
    /// <summary>
    /// 打印所需要的时间
    /// </summary>
    public int PrintTime { get; set; }

    /// <summary>
    /// LED灯位
    /// </summary>
    public int LedIndex { get; set; }

    public A4PrinterExtenOption()
    {
        Enabled = false;
        Runtime = PeripheralDeviceRuntime.Mock;
        RetryTimes = 2;
        PrintTime = 15;
        LedIndex = 7;
    }
}