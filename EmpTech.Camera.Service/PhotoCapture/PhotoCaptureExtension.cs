using EmpTech.Camera.Service.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.PhotoCapture;

public static class PhotoCaptureExtension
{
    public static void AddPhotoCapture(this IServiceCollection services)
    {
        services.AddKeyedSingleton<IPhotoCaptureService, PhotoCaptureMockService>(PhotoCaptureConstants.MockKey);
        services.AddKeyedSingleton<IPhotoCaptureService, PhotoCaptureService>(PhotoCaptureConstants.RealKey);
    }
}