using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.Printer.A4;

public static class A4PrinterExtension
{
    public static void AddA4Printer(this IServiceCollection services)
    {
        var configuration = services.BuildServiceProvider().GetRequiredService<IConfiguration>();
        var printerSetting = new A4PrinterSetting();
        var section = configuration.GetSection("A4PrinterProvider");
        section.Bind(printerSetting);
        services.Configure<A4PrinterSetting>(section);
        if (!printerSetting.IsReal)
        {
            services.AddSingleton<IA4Printer, A4MockPrinter>();
        }
        else
        {
            services.AddSingleton<IA4Printer, A4Printer>();
        }
    }
}