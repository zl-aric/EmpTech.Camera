using EmpTech.Core.Enums;
using EmpTech.Core.Option;

namespace EmpTech.Camera.App.Settings.PhotoPrint;

public class PhotoPrinterExtenOption : BaseOption<PhotoPrinterExtenOption>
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

    /// <summary>
    /// LED灯位
    /// </summary>
    public int LedIndex { get; set; }

    public PhotoPrinterExtenOption()
    {
        Enabled = true;
        Runtime = PeripheralDeviceRuntime.Mock;
        RetryTimes = 2;
        ChargeOrNot = false;
        NeedAdminConfirm = false;
        PrintTime = 10;
        LedIndex = 12;
    }
}