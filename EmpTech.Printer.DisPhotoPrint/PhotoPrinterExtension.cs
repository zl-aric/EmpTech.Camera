using EmpTech.Core.Option;
using EmpTech.DisService;
using EmpTech.Printer.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EmpTech.Printer.DisPhotoPrint;

public static class PhotoPrinterExtension
{
    public static void AddPhotoPrinter(this IServiceCollection services)
    {
        // === 核心配置加载逻辑 ===
        var option = PhotoPrinterOption.LoadFromFile();

        services.Configure<PhotoPrinterOption>(opt =>
        {
            OptionExtension.CopyProperties(opt, PhotoPrinterOption.LoadFromFile());
        });

        // === 配置热更新监听 ===
        var tokenSource = new FileChangeTokenSource<PhotoPrinterOption>(option.ConfigFilePath);
        services.AddSingleton<IOptionsChangeTokenSource<PhotoPrinterOption>>(tokenSource);

        //依赖于DIS服务
        services.AddDisService();

        services.AddKeyedSingleton<IPrinter, PhotoMockPrinter>(PhotoPrinterConstants.PhotoMockKey);
        services.AddKeyedSingleton<IPrinter, PhotoPrinter>(PhotoPrinterConstants.PhotoRealKey);
    }
}