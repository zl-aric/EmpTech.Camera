namespace EmpTech.Audio;

public interface IAudioService
{
    /// <summary>
    /// 单线程语音播报
    /// </summary>
    /// <param name="key"></param>
    /// <param name="delayTime">延迟播放时间 ms</param>
    /// <param name="AudioDirectory">语音文件目录</param>
    Task PlayAsync(string key, int delayTime = 500, string AudioDirectory = "Audio");

    /// <summary>
    /// 停止播报
    /// </summary>
    Task StopAsync();
}