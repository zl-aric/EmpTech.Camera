using EmpTech.Core.Option;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EmpTech.ManualCheck.ChengDu;

public static class ManualCheckExtension
{
    public static void AddManualCheck(this IServiceCollection services)
    {
        // === 核心配置加载逻辑 ===
        var option = ManualCheckOption.LoadFromFile();

        services.Configure<ManualCheckOption>(opt =>
        {
            OptionExtension.CopyProperties(opt, ManualCheckOption.LoadFromFile());
        });

        // === 配置热更新监听 ===
        var tokenSource = new FileChangeTokenSource<ManualCheckOption>(option.ConfigFilePath);
        services.AddSingleton<IOptionsChangeTokenSource<ManualCheckOption>>(tokenSource);

        //依赖于DIS服务
        services.AddHttpClient();

        services.AddKeyedSingleton<IManualCheckService, ManualCheckMockService>(ManualCheckConstants.ManualCheckMockKey);
        services.AddKeyedSingleton<IManualCheckService, ManualCheckService>(ManualCheckConstants.ManualCheckRealKey);
    }
}