namespace EmpTech.Audio;

public interface IAudioService
{
    /// <summary>
    /// 单线程语音播报
    /// </summary>
    /// <param name="key">音频文件名称（不含扩展名）</param>
    /// <param name="delayTime">延迟播放时间 ms，默认500ms</param>
    /// <param name="audioDirectory">语音文件目录，默认"Audio"</param>
    Task PlayAsync(string key, int delayTime = 500, string audioDirectory = "Audio");

    /// <summary>
    /// 停止播报
    /// </summary>
    Task StopAsync();
}