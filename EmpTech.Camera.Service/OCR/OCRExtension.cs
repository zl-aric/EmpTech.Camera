using EmpTech.Camera.Service.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.OCR;

public static class OCRExtension
{
    public static void AddOCRReader(this IServiceCollection services)
    {
        services.AddKeyedSingleton<IOCRReader, OCRMockReader>(OCRConstants.MockKey);
        services.AddKeyedSingleton<IOCRReader, OCRReader>(OCRConstants.RealKey);
    }
}