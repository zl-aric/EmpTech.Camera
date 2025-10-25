using EmpTech.Core.Enums;
using EmpTech.Core.Option;

namespace EmpTech.Camera.App.Settings.SlipPrint;

public class EntrySlipExtenOption : BaseOption<EntrySlipExtenOption>
{
    /// <summary>
    /// 凭条打印机是否可用
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// 凭条打印机运行时
    /// </summary>
    public PeripheralDeviceRuntime Runtime { get; set; }

    /// <summary>
    /// 凭条打印机重试次数
    /// </summary>
    public int RetryTimes { get; set; }

    /// <summary>
    /// 凭条打印机姓名是否脱敏打印
    /// </summary>
    public bool NameEncrypted { get; set; }
    
    /// <summary>
    /// 打印所需要的时间
    /// </summary>
    public int PrintTime { get; set; }

    /// <summary>
    /// LED灯位
    /// </summary>
    public int LedIndex { get; set; }

    public EntrySlipExtenOption()
    {
        Enabled = true;
        NameEncrypted = true;
        Runtime = PeripheralDeviceRuntime.Mock;
        RetryTimes = 2;
        PrintTime = 6;
        LedIndex = 7;
    }
}