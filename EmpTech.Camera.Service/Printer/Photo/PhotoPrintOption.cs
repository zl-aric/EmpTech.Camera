using System.Runtime.CompilerServices;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Core;

namespace EmpTech.Camera.Service.Printer.Photo;

public class PhotoPrintOption : BaseOption<PhotoPrintOption>
{
    /// <summary>
    /// 是否开启照片打印
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// 照片打印机运行时
    /// </summary>
    public PeripheralDeviceRuntime Runtime { get; set; }

    /// <summary>
    /// 照片打印机工位号
    /// </summary>
    public string Station { get; set; }
    
    /// <summary>
    /// 照片打印机重试次数
    /// </summary>
    public int RetryTimes { get; set; }

    /// <summary>
    /// 是否需要收费
    /// </summary>
    public bool ChargeOrNot { get; set; }

    /// <summary>
    /// 不收费时,是否需要管理员确认,那么需要提供跳过按钮
    /// </summary>
    public bool NeedAdminConfirm { get; set; }

    /// <summary>
    /// 打印所需要的时间
    /// </summary>
    public int PrintTime { get; set; }

    public PhotoPrintOption()
    {
        Enabled = true;
        Runtime = PeripheralDeviceRuntime.Mock;
        Station = "01";
        RetryTimes = 2;
        ChargeOrNot = false;
        NeedAdminConfirm = false;
        PrintTime = 10;
    }
}