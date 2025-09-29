using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.PhotoCapture;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.Printer.A4;

public static class A4PrinterExtension
{
    public static void AddA4Printer(this IServiceCollection services)
    {
        services.AddKeyedSingleton<IA4Printer, A4MockPrinter>(PrinterConstants.A4MockKey);
        services.AddKeyedSingleton<IA4Printer, A4Printer>(PrinterConstants.A4RealKey);
    }
}