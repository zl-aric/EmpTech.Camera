using ManagedBass;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace EmpTech.Audio;

public class AudioService : IAudioService, IDisposable
{
    private readonly ILogger<AudioService> _logger;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private int _currentStream;
    private bool _disposed;
    private bool _isInitialized;

    public AudioService(ILogger<AudioService> logger)
    {
        _logger = logger;
    }

    public async Task PlayAsync(string key, int delayTime = 500, string audioDirectory = "Audio")
    {
        await _semaphore.WaitAsync();
        try
        {
            if (_disposed) return;

            // 停止之前的播放
            StopCurrentStream();

            // 初始化Bass（只初始化一次）
            if (!_isInitialized)
            {
                if (!Bass.Init())
                {
                    _logger.LogWarning("音频播放器初始化失败：{LastError}", Bass.LastError);
                    return;
                }
                _isInitialized = true;
            }

            var enableDirectories = GetLanguageFolderCandidates();
            var path = string.Empty;
            foreach (var tempPath in enableDirectories.Select(subDirectory =>
                         Path.Combine(AppContext.BaseDirectory, audioDirectory, subDirectory, $"{key}.wav")))
            {
                if (!File.Exists(tempPath))
                    continue;
                path = tempPath;
                break;
            }

            if (string.IsNullOrEmpty(path))
            {
                _logger.LogWarning("加载音频不存在：{Key}", key);
                return;
            }

            // 创建音频流
            _currentStream = Bass.CreateStream(path, 0, 0, BassFlags.Default | BassFlags.Prescan);
            if (_currentStream == 0)
            {
                _logger.LogWarning("加载音频失败：{LastError}", Bass.LastError);
                return;
            }

            // 注册播放结束事件
            var streamCopy = _currentStream;
            Bass.ChannelSetSync(_currentStream, SyncFlags.End, 0, (handle, channel, data, user) =>
            {
                Bass.ChannelStop(streamCopy);
                Bass.StreamFree(streamCopy);
            });

            // 播放音频
            if (delayTime > 0)
                await Task.Delay(delayTime);
            Bass.ChannelPlay(_currentStream);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task StopAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            StopCurrentStream();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private void StopCurrentStream()
    {
        if (_currentStream != 0)
        {
            try
            {
                Bass.ChannelStop(_currentStream);
                Bass.StreamFree(_currentStream);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "停止音频流时发生错误。");
            }
            _currentStream = 0;
        }
    }

    private List<string> GetLanguageFolderCandidates()
    {
        var candidates = new List<string>();
        var cultureName = CultureInfo.DefaultThreadCurrentCulture?.Name.ToLowerInvariant() ??
                          CultureInfo.CurrentCulture.Name.ToLowerInvariant();

        // 1. 尝试完整文化名称
        candidates.Add(cultureName);

        // 2. 如果是复合文化名称，尝试基础语言
        if (cultureName.Contains('-'))
        {
            var baseLang = cultureName.Split('-')[0];
            candidates.Add(baseLang);
        }

        return candidates.Distinct().ToList();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _semaphore.Wait();
        try
        {
            StopCurrentStream();
            if (_isInitialized)
            {
                Bass.Free();
                _isInitialized = false;
            }
        }
        finally
        {
            _semaphore.Release();
            _semaphore.Dispose();
        }
    }
}