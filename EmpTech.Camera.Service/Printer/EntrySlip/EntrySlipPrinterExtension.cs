using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.Printer.EntrySlip;

public static class EntrySlipPrinterExtension
{
    public static void AddEntrySlipPrinter(this IServiceCollection services)
    {
        var configuration = services.BuildServiceProvider().GetRequiredService<IConfiguration>();
        var printerSetting = new EntrySlipPrinterSetting();
        var section = configuration.GetSection("EntrySlipPrinterProvider");
        section.Bind(printerSetting);
        services.Configure<EntrySlipPrinterSetting>(section);
        if (!printerSetting.IsReal)
        {
            services.AddSingleton<IEntrySlipPrinter, EntrySlipMockPrinter>();
        }
        else
        {
            services.AddSingleton<IEntrySlipPrinter, EntrySlipPrinter>();
        }
    }
}