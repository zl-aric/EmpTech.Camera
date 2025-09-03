namespace EmpTech.Camera.Service.Printer.A4;

public interface IA4Printer : IPrinter
{
    Task<bool> PrintAsync(A4PrinterDto printerDto, int? timeout = null);
}