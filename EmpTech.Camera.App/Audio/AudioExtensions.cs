using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Audio;

public static class AudioExtensions
{
    public static void AddAudio(this IServiceCollection services)
    {
        services.AddSingleton<IAudioService, AudioService>();
    }
}