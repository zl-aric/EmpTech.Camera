using EmpTech.Core.Option;

namespace EmpTech.Printer.DisPhotoPrint;

public class PhotoPrinterOption : BaseOption<PhotoPrinterOption>
{
    /// <summary>
    /// 照片打印机工位号
    /// </summary>
    public string Station { get; set; }

    public PhotoPrinterOption()
    {
        Station = "01";
    }
}