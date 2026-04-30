using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Plugins.Mock;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.PhotoStore.Implementations.Mock;

/// <summary>
/// 统一模拟上传插件，用于本地开发或无网络环境调试。
/// 延迟一段时间后随机返回上传成功或失败。
/// </summary>
[PluginMetadata(
    name: PluginConstants.MockPlugin,
    version: "1.0.0.0",
    description: "统一模拟上传插件",
    photoTypes: [])]
public class PluginService : IPhotoStorePlugin
{
    public PluginService(ILogger<PluginService> logger, IHttpClientFactory factory, IOptionsMonitor<PluginOption> options)
    {
        Logger = logger;
        HttpClientFactory = factory;
        Options = options;
    }

    public IHttpClientFactory HttpClientFactory { get; init; }
    public ILogger Logger { get; init; }
    public IOptionsMonitor<PluginOption> Options { get; init; }
    public PluginMetadata PluginMetadata => IPhotoStorePlugin.GetMetadata<PluginService>();

    public async Task<EmpTechResult> UploadAsync(UploadArgs args)
    {
        var option = Options.CurrentValue;
        Logger.LogDebug("[MockPlugin] 开始模拟上传，DocumentNo={DocumentNo}, PhotoPath={PhotoPath}", args.DocumentNo, args.PhotoPath);
        await Task.Delay(option.DelayMs);

        var random = new Random();
        if (random.Next(0, 100) >= option.ErrorRate)
        {
            Logger.LogDebug("[MockPlugin] 模拟上传成功");
            return new EmpTechResult(true, "模拟上传成功");
        }
        else
        {
            Logger.LogDebug("[MockPlugin] 模拟上传失败");
            return new EmpTechResult(false, "模拟上传失败");
        }
    }
}

