using EmpTech.Core.Enums;
using EmpTech.Printer.Abstractions;
using System.Text.Json.Serialization;

namespace EmpTech.Camera.Service.Printer.Photo;

public class PhotoPrinterModel : BasePrinterModel
{
    /// <summary>
    ///要打印的照片尺寸
    /// </summary>
    [JsonIgnore]
    public PhotoTemplateType PhotoTemplateType { get; set; }

    /// <summary>
    /// 照片地址路径
    /// </summary>
    public string PicPath { get; set; }
}