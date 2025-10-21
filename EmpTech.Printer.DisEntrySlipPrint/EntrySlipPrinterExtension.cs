using EmpTech.Core.Option;
using EmpTech.DisService;
using EmpTech.Printer.Abstractions;
using EmpTech.Printer.DisEntrySlipPrint;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.Service.Printer.EntrySlip;

public static class EntrySlipPrinterExtension
{
    public static void AddEntrySlipPrinter(this IServiceCollection services)
    {


        // === 核心配置加载逻辑 ===
        var option = EntrySlipOption.LoadFromFile();

        services.Configure<EntrySlipOption>(opt =>
        {
            OptionExtension.CopyProperties(option, opt);
        });

        // === 配置热更新监听 ===
        var tokenSource = new FileChangeTokenSource<EntrySlipOption>(option.ConfigFilePath);
        services.AddSingleton<IOptionsChangeTokenSource<EntrySlipOption>>(tokenSource);

        //依赖于DIS服务
        services.AddDisService();

        services.AddKeyedSingleton<IPrinter, EntrySlipMockPrinter>(EntrySlipPrinterConstants.EntrySlipMockKey);
        services.AddKeyedSingleton<IPrinter, EntrySlipPrinter>(EntrySlipPrinterConstants.EntrySlipRealKey);
    }
}