using EmpTech.Camera.Service.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.Printer.EntrySlip;

public static class EntrySlipPrinterExtension
{
    public static void AddEntrySlipPrinter(this IServiceCollection services)
    {
        services.AddKeyedSingleton<IEntrySlipPrinter, EntrySlipMockPrinter>(PrinterConstants.EntrySlipMockKey);
        services.AddKeyedSingleton<IEntrySlipPrinter, EntrySlipPrinter>(PrinterConstants.EntrySlipRealKey);
    }
}