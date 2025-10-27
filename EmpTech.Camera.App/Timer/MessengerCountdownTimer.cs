using System;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Messaging;

namespace EmpTech.Camera.App.Timer;

/// <summary>
/// 支持 IMessenger 消息暂停/恢复的整数秒倒计时计时器。
/// 自动递减 Remaining 并在到期触发 Expired 事件。
/// </summary>
public sealed class MessengerCountdownTimer : IDisposable
{
    private readonly DispatcherTimer _timer;
    private readonly WeakReferenceMessenger _messenger;
    private bool _isPaused;

    /// <summary>
    /// 总倒计时时间（单位：秒）
    /// </summary>
    public int TotalDuration { get; }

    /// <summary>
    /// 当前剩余时间（单位：秒）
    /// </summary>
    public int Remaining { get; private set; }

    /// <summary>
    /// 每秒 Tick 触发（参数是当前剩余秒数）
    /// </summary>
    public event EventHandler<int>? Tick;

    /// <summary>
    /// 倒计时结束事件
    /// </summary>
    public event EventHandler? Expired;

    public bool IsRunning => _timer.IsEnabled;
    public bool IsPaused => _isPaused;

    public MessengerCountdownTimer(int totalSeconds)
    {
        if (totalSeconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(totalSeconds), "倒计时必须大于 0 秒");

        _messenger = WeakReferenceMessenger.Default;
        TotalDuration = totalSeconds;
        Remaining = totalSeconds;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTick;

        // 注册暂停/恢复消息
        _messenger.Register<PauseCountdownMessage>(this, (_, msg) => { Pause(); });

        _messenger.Register<ResumeCountdownMessage>(this, (_, msg) => { Resume(); });
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (_isPaused) return;

        Remaining--;
        if (Remaining <= 0)
        {
            Remaining = 0;
            _timer.Stop();
            Expired?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            Tick?.Invoke(this, Remaining);
        }
    }

    /// <summary>
    /// 开始计时（重置为初始值并启动）
    /// </summary>
    public void Start()
    {
        _isPaused = false;
        Remaining = TotalDuration;
        _timer.Start();
    }

    /// <summary>
    /// 暂停计时
    /// </summary>
    public void Pause()
    {
        if (!_timer.IsEnabled || _isPaused) return;
        _isPaused = true;
        _timer.Stop();
    }

    /// <summary>
    /// 恢复计时
    /// </summary>
    public void Resume()
    {
        if (!_isPaused) return;
        _isPaused = false;
        _timer.Start();
    }

    /// <summary>
    /// 停止计时并清零
    /// </summary>
    public void Stop()
    {
        _timer.Stop();
        _isPaused = false;
        Remaining = 0;
    }

    /// <summary>
    /// 重置计时（恢复初始值但不自动启动）
    /// </summary>
    public void Reset()
    {
        _timer.Stop();
        _isPaused = false;
        Remaining = TotalDuration;
    }

    public void Dispose()
    {
        _timer.Stop();
        _messenger.UnregisterAll(this);
    }
}

public sealed class PauseCountdownMessage
{
}

public sealed class ResumeCountdownMessage
{
}