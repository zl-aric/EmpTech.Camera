using System;

namespace EmpTech.Audio.TestApp.Services;

/// <summary>
/// 系统音量服务接口
/// </summary>
public interface ISystemVolumeService
{
    /// <summary>
    /// 当前系统主音量 (0-100)
    /// </summary>
    float CurrentVolume { get; }

    /// <summary>
    /// 是否静音
    /// </summary>
    bool IsMuted { get; }

    /// <summary>
    /// 音量变化事件
    /// </summary>
    event EventHandler<VolumeChangedEventArgs>? VolumeChanged;

    /// <summary>
    /// 开始监听音量变化
    /// </summary>
    void StartMonitoring();

    /// <summary>
    /// 停止监听音量变化
    /// </summary>
    void StopMonitoring();
}

/// <summary>
/// 音量变化事件参数
/// </summary>
public class VolumeChangedEventArgs : EventArgs
{
    public float Volume { get; }
    public bool IsMuted { get; }

    public VolumeChangedEventArgs(float volume, bool isMuted)
    {
        Volume = volume;
        IsMuted = isMuted;
    }
}
