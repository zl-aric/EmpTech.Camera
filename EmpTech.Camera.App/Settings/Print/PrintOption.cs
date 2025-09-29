using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.Settings.Print;

/// <summary>
/// 照片打印配置项
/// </summary>
public class PrintOption : BaseOption<PrintOption>
{
    /// <summary>
    /// A4打印机是否可用
    /// </summary>
    public bool A4Enabled { get; set; }

    /// <summary>
    /// A4打印机运行时
    /// </summary>
    public PeripheralDeviceRuntime A4Runtime { get; set; }

    /// <summary>
    /// A4打印机工位号
    /// </summary>
    public string A4Station { get; set; }

    /// <summary>
    /// 凭条打印机是否可用
    /// </summary>
    public bool EntrySlipEnabled { get; set; }

    /// <summary>
    /// 凭条打印机运行时
    /// </summary>
    public PeripheralDeviceRuntime EntrySlipRuntime { get; set; }
    
    /// <summary>
    /// 凭条打印机工位号
    /// </summary>
    public string EntrySlipStation { get; set; }
    
    /// <summary>
    /// 凭条打印机姓名是否脱敏打印
    /// </summary>
    public bool NameEncrypted { get; set; }

    /// <summary>
    /// 是否开启照片打印
    /// </summary>
    public bool PhotoPrintEnabled { get; set; }

    /// <summary>
    /// 照片打印机运行时
    /// </summary>
    public PeripheralDeviceRuntime PhotoRuntime { get; set; }
    
    /// <summary>
    /// 照片打印机工位号
    /// </summary>
    public string PhotoStation { get; set; }
    
    /// <summary>
    /// 是否需要收费
    /// </summary>
    public bool ChargeOrNot { get; set; }

    /// <summary>
    /// 不收费时,是否需要管理员确认,那么需要提供跳过按钮
    /// </summary>
    public bool NeedAdminConfirm { get; set; }

    public PrintOption()
    {
        A4Enabled = false;
        A4Runtime = PeripheralDeviceRuntime.Mock;
        A4Station = "00";
        
        EntrySlipEnabled = false;
        NameEncrypted = true;
        EntrySlipRuntime = PeripheralDeviceRuntime.Mock;
        EntrySlipStation = "00";
        
        PhotoPrintEnabled = true;
        PhotoRuntime = PeripheralDeviceRuntime.Mock;
        PhotoStation = "00";
        ChargeOrNot = false;
        NeedAdminConfirm = true;
    }
}