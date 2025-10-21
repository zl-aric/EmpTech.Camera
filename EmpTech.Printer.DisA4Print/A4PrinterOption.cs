using EmpTech.Core.Enums;
using EmpTech.Core.Option;

namespace EmpTech.Printer.DisA4Print;

public class A4PrinterOption : BaseOption<A4PrinterOption>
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
    /// A4打印机工位号
    /// </summary>
    public string Station { get; set; }

    /// <summary>
    /// A4打印机重试次数 0表示不能重试
    /// </summary>
    public int RetryTimes { get; set; }
    
    /// <summary>
    /// 打印所需要的时间
    /// </summary>
    public int PrintTime { get; set; }

    public A4PrinterOption()
    {
        Enabled = false;
        Runtime = PeripheralDeviceRuntime.Mock;
        Station = "00";
        RetryTimes = 2;
        PrintTime = 15;
    }
}