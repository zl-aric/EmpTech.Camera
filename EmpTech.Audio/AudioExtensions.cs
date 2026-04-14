using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Audio;

public static class AudioExtensions
{
    public static IServiceCollection AddAudio(this IServiceCollection services)
    {
        services.AddSingleton<IAudioService, AudioService>();
        return services;
    }
}