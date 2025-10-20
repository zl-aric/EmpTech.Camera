using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Core;

namespace EmpTech.Camera.Service.Printer.EntrySlip;

public class EntrySlipOption : BaseOption<EntrySlipOption>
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
    /// 凭条打印机工位号
    /// </summary>
    public string Station { get; set; }
    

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

    public EntrySlipOption()
    {
        Enabled = true;
        NameEncrypted = true;
        Runtime = PeripheralDeviceRuntime.Mock;
        Station = "00";
        RetryTimes = 2;
        PrintTime = 6;
    }
}