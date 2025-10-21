using EmpTech.Core.Option;
using EmpTech.DisService;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EmpTech.DisIDCardReader;

public static class IDCardExtension
{
    public static void AddDisIdCardReader(this IServiceCollection services)
    {

        // === 核心配置加载逻辑 ===
        var option = IdCardOption.LoadFromFile();

        services.Configure<IdCardOption>(opt =>
        {
            OptionExtension.CopyProperties(option, opt);
        });

        // === 配置热更新监听 ===
        var tokenSource = new FileChangeTokenSource<IdCardOption>(option.ConfigFilePath);
        services.AddSingleton<IOptionsChangeTokenSource<IdCardOption>>(tokenSource);

        //依赖于DIS服务
        services.AddDisService();

        services.AddKeyedSingleton<IIdCardReader, IdCardMockReader>(IdCardConstants.MockKey);
        services.AddKeyedSingleton<IIdCardReader, IdCardReader>(IdCardConstants.RealKey);
    }
}