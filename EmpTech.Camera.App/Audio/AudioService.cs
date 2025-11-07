using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EmpTech.Camera.App.Localization;
using ManagedBass;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.App.Audio;

public class AudioService(
    ILogger<AudioService> logger,
    ILocalizationService localizationService,
    IOptionsMonitor<LocalizationSetting> setting)
    : IAudioService
{
    private int _currentStream; // 保存当前播放的音频流

    public async Task PlayAsync(string key, int delayTime = 100)
    {
        try
        {
            Bass.Free();
        }
        catch (Exception e)
        {
            logger.LogWarning("音频播放器释放异常：{LastError}", Bass.LastError);
        }

        if (!Bass.Init())
        {
            logger.LogWarning("音频播放器初始化失败：{LastError}", Bass.LastError);
            return;
        }

        var enableDirectories = GetLanguageFolderCandidates(localizationService.CurrentCulture);
        var path = string.Empty;
        foreach (var tempPath in enableDirectories.Select(subDirectory =>
                     Path.Combine(AppContext.BaseDirectory, "Audio", subDirectory, $"{key}.wav")))
        {
            if (!File.Exists(tempPath))
                continue;
            path = tempPath;
            break;
        }

        if (string.IsNullOrEmpty(path))
        {
            logger.LogWarning("加载音频不存在：{Key}", key);
            return;
        }

        // 异步加载音频流
        var _currentStream = Bass.CreateStream(path, 0, 0, BassFlags.Default | BassFlags.Prescan);
        if (_currentStream == 0)
        {
            logger.LogWarning("加载音频失败：{LastError}", Bass.LastError);
            return;
        }

        // 注册播放结束事件
        Bass.ChannelSetSync(_currentStream, SyncFlags.End, 0, (handle, channel, data, user) =>
        {
            Bass.ChannelStop(_currentStream);
            Bass.StreamFree(_currentStream);
            Bass.Free();
        });

        // 播放音频
        if (delayTime > 0)
            await Task.Delay(delayTime);
        Bass.ChannelPlay(_currentStream);
    }

    public Task StopAsync()
    {
        try
        {
            if (_currentStream != 0)
            {
                Bass.ChannelStop(_currentStream);
                Bass.StreamFree(_currentStream);
                _currentStream = 0;
            }

            Bass.Free();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "停止音频播放时发生错误。");
        }
        
        return Task.CompletedTask;
    }

    private List<string> GetLanguageFolderCandidates(CultureInfo culture)
    {
        var candidates = new List<string>();
        var cultureName = culture.Name.ToLowerInvariant();

        // 1. 尝试完整文化名称
        candidates.Add(cultureName);

        // 2. 如果是复合文化名称，尝试基础语言
        if (cultureName.Contains('-'))
        {
            var baseLang = cultureName.Split('-')[0];
            candidates.Add(baseLang);
        }

        // 3. 回退到配置中的默认语言
        if (!setting.CurrentValue.FallbackToDefault) return candidates.Distinct().ToList();
        var defaultCultureName = setting.CurrentValue.DefaultCulture;
        var defaultFileName = defaultCultureName.ToLowerInvariant();

        // 只有当当前语言不是默认语言时才添加回退
        if (!cultureName.StartsWith(defaultCultureName, StringComparison.InvariantCultureIgnoreCase))
        {
            candidates.Add(defaultFileName);
        }

        return candidates.Distinct().ToList();
    }
}