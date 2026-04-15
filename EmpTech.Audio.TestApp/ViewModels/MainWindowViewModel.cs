using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Audio.TestApp.Services;
using Microsoft.Extensions.Logging;

namespace EmpTech.Audio.TestApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IAudioService _audioService;
    private readonly ISystemVolumeService _volumeService;
    private readonly ILogger<MainWindowViewModel> _logger;
    private CancellationTokenSource? _loopCts;
    private List<string> _audioFiles = new();
    private int _currentIndex;

    private const string AudioBaseDirectory = "Audio";
    private const string AudioLanguageDirectory = "Audio/zh";
    private const int SwitchIntervalMs = 3000;

    [ObservableProperty]
    private float _currentVolumePercent;

    [ObservableProperty]
    private bool _isMuted;

    [ObservableProperty]
    private bool _isPlaying;

    [ObservableProperty]
    private string _statusMessage = "准备就绪";

    [ObservableProperty]
    private string _currentAudioName = "无";

    [ObservableProperty]
    private int _audioFileCount;

    [ObservableProperty]
    private int _currentIndexDisplay;

    [ObservableProperty]
    private ObservableCollection<string> _logMessages = new();

    public MainWindowViewModel(
        IAudioService audioService,
        ISystemVolumeService volumeService,
        ILogger<MainWindowViewModel> logger)
    {
        _audioService = audioService;
        _volumeService = volumeService;
        _logger = logger;

        // 扫描音频文件
        ScanAudioFiles();

        // 订阅音量变化事件
        _volumeService.VolumeChanged += OnVolumeChanged;

        // 启动音量监控
        _volumeService.StartMonitoring();

        // 初始化音量显示
        CurrentVolumePercent = _volumeService.CurrentVolume * 100;
        IsMuted = _volumeService.IsMuted;

        AddLog($"应用程序启动，发现 {AudioFileCount} 个音频文件");
    }

    private void ScanAudioFiles()
    {
        try
        {
            var audioPath = Path.Combine(AppContext.BaseDirectory, AudioLanguageDirectory);

            if (Directory.Exists(audioPath))
            {
                _audioFiles = Directory.GetFiles(audioPath, "*.wav")
                    .OrderBy(f => f)
                    .ToList();

                AudioFileCount = _audioFiles.Count;
                AddLog($"扫描目录 {AudioLanguageDirectory}，找到 {AudioFileCount} 个音频文件");
            }
            else
            {
                AddLog($"音频目录不存在: {audioPath}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "扫描音频文件失败");
            AddLog($"扫描音频文件失败: {ex.Message}");
        }
    }

    private void OnVolumeChanged(object? sender, VolumeChangedEventArgs e)
    {
        // 在 UI 线程更新属性
        CurrentVolumePercent = e.Volume * 100;
        IsMuted = e.IsMuted;
    }

    [RelayCommand]
    private async Task StartLoopAsync()
    {
        if (IsPlaying) return;

        if (_audioFiles.Count == 0)
        {
            StatusMessage = "没有可播放的音频文件";
            AddLog("错误: 没有可播放的音频文件");
            return;
        }

        IsPlaying = true;
        _loopCts = new CancellationTokenSource();
        _currentIndex = 0;
        StatusMessage = $"正在循环播放 Audio/zh 目录 ({AudioFileCount} 个文件，每 {SwitchIntervalMs / 1000} 秒切换)";
        AddLog($"开始循环播放，共 {AudioFileCount} 个文件，每 {SwitchIntervalMs / 1000} 秒切换");

        try
        {
            while (!_loopCts.Token.IsCancellationRequested)
            {
                var audioFile = _audioFiles[_currentIndex];
                var fileName = Path.GetFileNameWithoutExtension(audioFile);
                CurrentAudioName = fileName;
                CurrentIndexDisplay = _currentIndex + 1;

                AddLog($"[{CurrentIndexDisplay}/{AudioFileCount}] 播放: {fileName}，系统音量: {CurrentVolumePercent:F0}%");
                // AudioService 会在 AudioBaseDirectory 下自动拼接语言子目录（如 zh）查找文件
                await _audioService.PlayAsync(fileName, 0, AudioBaseDirectory);

                // 等待切换间隔
                try
                {
                    await Task.Delay(SwitchIntervalMs, _loopCts.Token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                // 切换到下一个文件
                _currentIndex = (_currentIndex + 1) % _audioFiles.Count;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "循环播放出错");
            AddLog($"播放出错: {ex.Message}");
        }
        finally
        {
            IsPlaying = false;
            CurrentAudioName = "无";
            StatusMessage = "播放已停止";
            AddLog("循环播放已停止");
        }
    }

    [RelayCommand]
    private async Task StopLoopAsync()
    {
        if (!IsPlaying) return;

        _loopCts?.Cancel();
        await _audioService.StopAsync();
    }

    [RelayCommand]
    private void ClearLog()
    {
        LogMessages.Clear();
    }

    private void AddLog(string message)
    {
        var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
        var logEntry = $"[{timestamp}] {message}";

        // 限制日志条数，防止内存无限增长
        if (LogMessages.Count > 100)
        {
            LogMessages.RemoveAt(0);
        }

        LogMessages.Add(logEntry);
        _logger.LogInformation(logEntry);
    }

    public void Dispose()
    {
        _volumeService.VolumeChanged -= OnVolumeChanged;
        _volumeService.StopMonitoring();
        _loopCts?.Cancel();
        _loopCts?.Dispose();
    }
}