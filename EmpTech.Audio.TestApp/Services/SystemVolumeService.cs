using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Timers;
using Microsoft.Extensions.Logging;

namespace EmpTech.Audio.TestApp.Services;

/// <summary>
/// 跨平台系统音量检测服务 (Windows Core Audio / Linux PulseAudio)
/// </summary>
public class SystemVolumeService : ISystemVolumeService, IDisposable
{
    private readonly ILogger<SystemVolumeService> _logger;
    private readonly System.Timers.Timer _timer;
    private float _lastVolume = -1;
    private bool _lastIsMuted;
    private bool _isMonitoring;

    #region Windows Core Audio API COM Interfaces

    [ComImport]
    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDeviceEnumerator
    {
        [PreserveSig]
        int NotImpl1();

        [PreserveSig]
        int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppDevice);
    }

    [ComImport]
    [Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDevice
    {
        [PreserveSig]
        int Activate([MarshalAs(UnmanagedType.LPStruct)] Guid iid, int clsCtx, IntPtr activationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);

        [PreserveSig]
        int OpenPropertyStore(int stgmAccess, out IntPtr ppProperties);

        [PreserveSig]
        int GetId([MarshalAs(UnmanagedType.LPWStr)] out string ppstrId);

        [PreserveSig]
        int GetState(out int pdwState);
    }

    [ComImport]
    [Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioEndpointVolume
    {
        [PreserveSig]
        int RegisterControlChangeNotify(IntPtr pNotify);

        [PreserveSig]
        int UnregisterControlChangeNotify(IntPtr pNotify);

        [PreserveSig]
        int GetChannelCount(out uint pnChannelCount);

        [PreserveSig]
        int SetMasterVolumeLevel(float fLevelDB, Guid pguidEventContext);

        [PreserveSig]
        int SetMasterVolumeLevelScalar(float fLevel, Guid pguidEventContext);

        [PreserveSig]
        int GetMasterVolumeLevel(out float pfLevelDB);

        [PreserveSig]
        int GetMasterVolumeLevelScalar(out float pfLevel);

        [PreserveSig]
        int SetChannelVolumeLevel(uint nChannel, float fLevelDB, Guid pguidEventContext);

        [PreserveSig]
        int SetChannelVolumeLevelScalar(uint nChannel, float fLevel, Guid pguidEventContext);

        [PreserveSig]
        int GetChannelVolumeLevel(uint nChannel, out float pfLevelDB);

        [PreserveSig]
        int GetChannelVolumeLevelScalar(uint nChannel, out float pfLevel);

        [PreserveSig]
        int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, Guid pguidEventContext);

        [PreserveSig]
        int GetMute(out bool pbMute);

        [PreserveSig]
        int GetVolumeStepInfo(out uint pnStep, out uint pnStepCount);

        [PreserveSig]
        int VolumeStepUp(Guid pguidEventContext);

        [PreserveSig]
        int VolumeStepDown(Guid pguidEventContext);

        [PreserveSig]
        int QueryHardwareSupport(out uint pdwHardwareSupportMask);

        [PreserveSig]
        int GetVolumeRange(out float pflVolumeMindB, out float pflVolumeMaxdB, out float pflVolumeIncrementdB);
    }

    private const int EDataFlowRender = 0;
    private const int ERoleMultimedia = 1;
    private static readonly Guid CLSID_MMDeviceEnumerator = new("BCDE0395-E52F-467C-8E3D-C4579291692E");
    private static readonly Guid IID_IAudioEndpointVolume = new("5CDF2C82-841E-4546-9722-0CF74078229A");

    #endregion

    public float CurrentVolume { get; private set; }
    public bool IsMuted { get; private set; }

    public event EventHandler<VolumeChangedEventArgs>? VolumeChanged;

    public SystemVolumeService(ILogger<SystemVolumeService> logger)
    {
        _logger = logger;
        _timer = new System.Timers.Timer(100); // 100ms 轮询
        _timer.Elapsed += OnTimerElapsed;
        _timer.AutoReset = true;
    }

    public void StartMonitoring()
    {
        if (_isMonitoring) return;

        _isMonitoring = true;
        _timer.Start();

        // 立即获取一次当前音量
        UpdateVolume();

        _logger.LogDebug("系统音量监控已启动");
    }

    public void StopMonitoring()
    {
        if (!_isMonitoring) return;

        _isMonitoring = false;
        _timer.Stop();

        _logger.LogDebug("系统音量监控已停止");
    }

    private void OnTimerElapsed(object? sender, ElapsedEventArgs e)
    {
        UpdateVolume();
    }

    private void UpdateVolume()
    {
        try
        {
            var (volume, isMuted) = GetSystemVolume();

            CurrentVolume = volume;
            IsMuted = isMuted;

            // 只有当音量或静音状态发生变化时才触发事件
            if (Math.Abs(volume - _lastVolume) > 0.01 || isMuted != _lastIsMuted)
            {
                _lastVolume = volume;
                _lastIsMuted = isMuted;

                VolumeChanged?.Invoke(this, new VolumeChangedEventArgs(volume, isMuted));
                _logger.LogDebug("系统音量变化: {Volume:F0}%, 静音: {IsMuted}", volume * 100, isMuted);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "获取系统音量失败");
        }
    }

    private (float volume, bool isMuted) GetSystemVolume()
    {
        if (OperatingSystem.IsWindows())
        {
            return GetWindowsVolume();
        }

        if (OperatingSystem.IsLinux())
        {
            return GetLinuxVolume();
        }

        // 其他系统返回默认值
        return (1.0f, false);
    }

    private (float volume, bool isMuted) GetWindowsVolume()
    {
        var enumeratorType = Type.GetTypeFromCLSID(CLSID_MMDeviceEnumerator);
        var enumerator = (IMMDeviceEnumerator?)Activator.CreateInstance(enumeratorType!);

        if (enumerator == null)
        {
            throw new InvalidOperationException("无法创建 MMDeviceEnumerator");
        }

        try
        {
            enumerator.GetDefaultAudioEndpoint(EDataFlowRender, ERoleMultimedia, out var device);

            try
            {
                device.Activate(IID_IAudioEndpointVolume, 0, IntPtr.Zero, out var endpointVolumeObj);
                var endpointVolume = (IAudioEndpointVolume)endpointVolumeObj;

                try
                {
                    endpointVolume.GetMasterVolumeLevelScalar(out var volume);
                    endpointVolume.GetMute(out var isMuted);

                    return (volume, isMuted);
                }
                finally
                {
                    Marshal.ReleaseComObject(endpointVolume);
                }
            }
            finally
            {
                Marshal.ReleaseComObject(device);
            }
        }
        finally
        {
            Marshal.ReleaseComObject(enumerator);
        }
    }

    /// <summary>
    /// 通过 PulseAudio pactl 命令获取 Linux 系统音量
    /// </summary>
    private (float volume, bool isMuted) GetLinuxVolume()
    {
        try
        {
            // 使用 pactl get-sink-volume @DEFAULT_SINK@ 获取音量
            var volume = GetPactlVolume();
            var isMuted = GetPactlMute();

            return (volume, isMuted);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "获取 Linux 音量失败");
            return (1.0f, false);
        }
    }

    private float GetPactlVolume()
    {
        // pactl get-sink-volume @DEFAULT_SINK@
        // 输出示例: Volume: front-left: 65536 / 100% / 0.00 dB, front-right: 65536 / 100% / 0.00 dB
        var output = RunCommand("pactl", "get-sink-volume @DEFAULT_SINK@");

        if (string.IsNullOrEmpty(output))
            return 1.0f;

        // 匹配百分比，取第一个通道的值
        var match = Regex.Match(output, @"(\d+)%");
        if (match.Success && int.TryParse(match.Groups[1].Value, out var percent))
        {
            return percent / 100f;
        }

        return 1.0f;
    }

    private bool GetPactlMute()
    {
        // pactl get-sink-mute @DEFAULT_SINK@
        // 输出示例: Mute: no 或 Mute: yes
        var output = RunCommand("pactl", "get-sink-mute @DEFAULT_SINK@");

        if (string.IsNullOrEmpty(output))
            return false;

        return output.Contains("yes", StringComparison.OrdinalIgnoreCase);
    }

    private static string RunCommand(string command, string args)
    {
        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = command,
                    Arguments = args,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit(1000); // 1秒超时

            return output;
        }
        catch
        {
            return string.Empty;
        }
    }

    public void Dispose()
    {
        StopMonitoring();
        _timer.Dispose();
    }
}
