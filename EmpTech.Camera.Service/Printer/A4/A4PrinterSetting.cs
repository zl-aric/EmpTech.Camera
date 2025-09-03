namespace EmpTech.Camera.Service.Printer.A4;

public class A4PrinterSetting
{
    /// <summary>
    /// A4打印机，true 真实，false 模拟 
    /// </summary>
    public bool IsReal { get; set; }

    /// <summary>
    /// A4打印机工位
    /// </summary>
    public string Station { get; set; } = "01";
}