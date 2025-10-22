using EmpTech.DisOCRReader;
using EmpTech.DisService;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.OCR;

public static class OCRExtension
{
    public static void AddDisOCRReader(this IServiceCollection services)
    {
        //依赖于DIS服务
        services.AddDisService();

        services.AddKeyedSingleton<IOCRReader, OCRMockReader>(OCRConstants.MockKey);
        services.AddKeyedSingleton<IOCRReader, OCRReader>(OCRConstants.RealKey);
    }
}