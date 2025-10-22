using EmpTech.Core.Option;

namespace EmpTech.Printer.DisEntrySlipPrint;

public class EntrySlipOption : BaseOption<EntrySlipOption>
{
    /// <summary>
    /// 凭条打印机工位号
    /// </summary>
    public string Station { get; set; }

    public EntrySlipOption()
    {
        Station = "00";
    }
}