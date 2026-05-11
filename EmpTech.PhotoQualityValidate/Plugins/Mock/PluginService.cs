using EmpTech.Core;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.QualityValidate.Plugins.Mock;

/// <summary>
/// 统一模拟插件，用于本地开发或无网络环境调试。
/// 延迟一段时间后随机返回质检 OK 或 NG。
/// </summary>
[PluginMetadata(
    name: PluginConstants.MockPlugin,
    version: "1.0.0.0",
    description: "统一模拟质检插件",
    photoTypes: [])]
public class PluginService : IPhotoQualityValidate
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
    public PluginMetadata PluginMetadata => IPhotoQualityValidate.GetMetadata<PluginService>();

    public async Task<EmpTechGenericityResult<DetectModel>> ValidateAsync(ValidateArgs args)
    {
        var option = Options.CurrentValue;
        Logger.LogInformation("[MockPlugin] 开始模拟质检，PhotoPath={PhotoPath}", args.PhotoPath);
        await Task.Delay(option.DelayMs);

        var random = new Random();
        var detectResult = new DetectModel();

        if (random.Next(0, 100) >= option.ErrorRate)
        {
            detectResult.DetectType = DetectType.OK;
            Logger.LogInformation("[MockPlugin] 模拟质检通过");
            return new EmpTechGenericityResult<DetectModel>(true, "模拟质检通过", detectResult);
        }
        else
        {
            detectResult.DetectType = DetectType.NG;
            Logger.LogInformation("[MockPlugin] 模拟质检不通过");
            return new EmpTechGenericityResult<DetectModel>(true, "模拟质检不通过", detectResult);
        }
    }

    public Task<EmpTechResult> ForceThroughAsync()
    {
        Logger.LogInformation("[MockPlugin] 模拟强制通过");
        return Task.FromResult(new EmpTechResult(true));
    }

    public Task<EmpTechResult> ConfirmAsync()
    {
        Logger.LogInformation("[MockPlugin] 模拟确认");
        return Task.FromResult(new EmpTechResult(true));
    }
}

