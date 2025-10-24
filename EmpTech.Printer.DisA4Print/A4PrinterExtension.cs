using EmpTech.Camera.Service.Printer.A4;
using EmpTech.Core.Option;
using EmpTech.DisService;
using EmpTech.Printer.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EmpTech.Printer.DisA4Print;

public static class A4PrinterExtension
{
    public static void AddA4Printer(this IServiceCollection services)
    {
        // === 核心配置加载逻辑 ===
        var option = A4PrinterOption.LoadFromFile();

        services.Configure<A4PrinterOption>(opt =>
        {
            OptionExtension.CopyProperties(opt, option);
        });

        // === 配置热更新监听 ===
        var tokenSource = new FileChangeTokenSource<A4PrinterOption>(option.ConfigFilePath);
        services.AddSingleton<IOptionsChangeTokenSource<A4PrinterOption>>(tokenSource);

        //依赖于DIS服务
        services.AddDisService();

        services.AddKeyedSingleton<IPrinter, A4MockPrinter>(A4PrinterConstants.A4MockKey);
        services.AddKeyedSingleton<IPrinter, A4Printer>(A4PrinterConstants.A4RealKey);
    }
}