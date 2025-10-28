using EmpTech.Core.Option;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EmpTech.DisService
{
    public static class DisServiceExtension
    {
        public static void AddDisService(this IServiceCollection collection)
        {
            // === 核心配置加载逻辑 ===
            var option = DisWebSocketOption.LoadFromFile();
            
            collection.Configure<DisWebSocketOption>(opt =>
            {
                OptionExtension.CopyProperties(opt, option);
            });
            
            // === 配置热更新监听 ===
            var tokenSource = new FileChangeTokenSource<DisWebSocketOption>(option.ConfigFilePath);
            collection.AddSingleton<IOptionsChangeTokenSource<DisWebSocketOption>>(tokenSource);

            collection.AddSingleton<DisWebSocketWrapper>();
        }
    }
}
