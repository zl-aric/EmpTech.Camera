namespace EmpTech.Camera.Service.Printer.Photo;

public class PhotoPrinterSetting
{
    /// <summary>
    /// 照片打印机，true 模拟，false 真实 
    /// </summary>
    public bool IsReal { get; set; }

    /// <summary>
    /// 照片打印机工位
    /// </summary>
    public string Station { get; set; } = "01";
}