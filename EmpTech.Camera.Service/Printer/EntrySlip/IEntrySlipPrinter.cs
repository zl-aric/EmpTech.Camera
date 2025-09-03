namespace EmpTech.Camera.Service.Printer.EntrySlip;

public interface IEntrySlipPrinter : IPrinter
{
    Task<bool> PrintAsync(EntrySlipPrinterDto printerDto, int? timeout = null);
}