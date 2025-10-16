using System.Globalization;
using System.Threading.Tasks;

namespace EmpTech.Camera.App.Audio;

public interface IAudioService
{
    /// <summary>
    /// 单线程语音播报
    /// </summary>
    /// <param name="key"></param>
    /// <param name="delayTime">延迟播放时间 ms</param>
    Task PlayAsync(string key, int delayTime = 500);

    /// <summary>
    /// 停止播报
    /// </summary>
    Task StopAsync();
}