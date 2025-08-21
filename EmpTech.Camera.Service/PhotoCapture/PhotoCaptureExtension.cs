using EmpTech.Camera.Service.IDCard;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.PhotoCapture;

public static class PhotoCaptureExtension
{
    public static void AddPhotoCapture(this IServiceCollection services)
    {
        var configuration = services.BuildServiceProvider().GetRequiredService<IConfiguration>();
        var providerType = configuration["PhotoCaptureProvider"];
        if (providerType != null && providerType.Equals("mock", StringComparison.CurrentCultureIgnoreCase))
        {
            services.AddSingleton<IPhotoCaptureService, PhotoCaptureMockService>();
        }
        else
        {
            services.AddSingleton<IPhotoCaptureService, PhotoCaptureService>();
        }
    }
}