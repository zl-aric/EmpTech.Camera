using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Audio;

public static class AudioExtensions
{
    public static void AddAudio(this IServiceCollection services)
    {
        services.AddSingleton<IAudioService, AudioService>();
    }
}