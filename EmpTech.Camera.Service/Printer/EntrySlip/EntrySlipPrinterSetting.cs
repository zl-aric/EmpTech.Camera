namespace EmpTech.Camera.Service.Printer.EntrySlip;

public class EntrySlipPrinterSetting
{
    /// <summary>
    /// 凭条打印机，true 真实 ，false 模拟
    /// </summary>
    public bool IsReal { get; set; }

    /// <summary>
    /// 凭条打印机工位
    /// </summary>
    public string Station { get; set; } = "00";
}