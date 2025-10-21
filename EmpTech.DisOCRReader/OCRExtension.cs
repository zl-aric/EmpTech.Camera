using EmpTech.Core.Option;
using EmpTech.DisOCRReader;
using EmpTech.DisService;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.Service.OCR;

public static class OCRExtension
{
    public static void AddDisOCRReader(this IServiceCollection services)
    {
        // === 核心配置加载逻辑 ===
        var option = OCROption.LoadFromFile();

        services.Configure<OCROption>(opt =>
        {
            OptionExtension.CopyProperties(option, opt);
        });

        // === 配置热更新监听 ===
        var tokenSource = new FileChangeTokenSource<OCROption>(option.ConfigFilePath);
        services.AddSingleton<IOptionsChangeTokenSource<OCROption>>(tokenSource);

        //依赖于DIS服务
        services.AddDisService();

        services.AddKeyedSingleton<IOCRReader, OCRMockReader>(OCRConstants.MockKey);
        services.AddKeyedSingleton<IOCRReader, OCRReader>(OCRConstants.RealKey);
    }
}