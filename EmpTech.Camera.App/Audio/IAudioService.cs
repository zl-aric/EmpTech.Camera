using System.Globalization;

namespace EmpTech.Camera.App.Audio;

public interface IAudioService
{
    /// <summary>
    /// 单线程语音播报
    /// </summary>
    /// <param name="key"></param>
    void Play(string key);
}