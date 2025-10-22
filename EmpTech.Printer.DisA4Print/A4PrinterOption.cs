using EmpTech.Core.Option;

namespace EmpTech.Printer.DisA4Print;

public class A4PrinterOption : BaseOption<A4PrinterOption>
{
    /// <summary>
    /// A4打印机工位号
    /// </summary>
    public string Station { get; set; }

    public A4PrinterOption()
    {
        Station = "00";
    }
}