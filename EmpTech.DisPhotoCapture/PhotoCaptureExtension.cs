using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.DisPhotoCapture;

public static class PhotoCaptureExtension
{
    public static void AddPhotoCapture(this IServiceCollection services)
    {
        services.AddKeyedSingleton<IPhotoCaptureService, PhotoCaptureMockService>(PhotoCaptureConstants.MockKey);
        services.AddKeyedSingleton<IPhotoCaptureService, PhotoCaptureService>(PhotoCaptureConstants.RealKey);
    }
}