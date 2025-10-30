using EmpTech.Core.Option;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EmpTech.HXWebService;

public static class HXWebServiceExtension
{
    public static void AddHXWebService(this IServiceCollection collection)
    {
        // === 核心配置加载逻辑 ===
        var option = HXWebServiceOption.LoadFromFile();
        
        collection.Configure<HXWebServiceOption>(opt =>
        {
            OptionExtension.CopyProperties(opt, HXWebServiceOption.LoadFromFile());
        });
        
        // === 配置热更新监听 ===
        var tokenSource = new FileChangeTokenSource<HXWebServiceOption>(option.ConfigFilePath);
        collection.AddSingleton<IOptionsChangeTokenSource<HXWebServiceOption>>(tokenSource);
        
        collection.AddMemoryCache();
        collection.AddHttpClient();
        
        collection.AddKeyedSingleton<IHXWebService, HXWebServiceWrapper>(HXWebServiceConstants.MockKey);
        collection.AddKeyedSingleton<IHXWebService, HXMockWebService>(HXWebServiceConstants.RealKey);
    }
}