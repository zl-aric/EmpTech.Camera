using EmpTech.Printer.Abstractions;
using System;
using System.IO;

namespace EmpTech.Camera.App.Print;

/// <summary>
/// 打印模型
/// </summary>
public class EntrySlipPrinterModel : ECLPrinterModel
{
    /// <summary>
    /// 照片编号 未加密
    /// </summary>
    public string PhotoBusinessNo { get; set; }

    /// <summary>
    /// 照片编号
    /// </summary>
    public string PhotoSerialNumber { get; set; }

    /// <summary>
    /// 照片地址路径
    /// </summary>
    public string PicPath { get; set; }

    /// <summary>
    /// 设备编号
    /// </summary>
    public string DeviceID { get; set; }

    /// <summary>
    /// 照片类型
    /// </summary>
    public string PhotoTypeName { get; set; }

    /// <summary>
    /// 拍照人
    /// </summary>
    public string Name4Print { get; set; } = "佚名";

    /// <summary>
    /// 拍照机构
    /// </summary>
    public string Organization { get; set; }


    public override string CfgName => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Print", "EntrySlipPrinter.ecl");
}