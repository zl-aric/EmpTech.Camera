using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.Utils;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class SysOutDialogModel : DialogModelBase
{
    private readonly ILogger? _logger;

    public SysOutDialogModel()
    {
        CanOk = false;
        CanShutDown = false;
    }

    public SysOutDialogModel(ILogger<SysOutDialogModel> logger)
    {
        _logger = logger;
        CanOk = false;
        CanShutDown = false;
    }

    [ObservableProperty] private bool? isValid;

    partial void OnIsValidChanged(bool? value)
    {
        EmpTechUnity.RunOnUIThread(() =>
        {
            if (value.HasValue && value.Value)
            {
                CanOk = true;
                CanShutDown = true;
            }
            else
            {
                CanOk = false;
                CanShutDown = false;
            }
        });
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SysCloseCommand))]
    [NotifyCanExecuteChangedFor(nameof(SysRebootCommand))]
    private bool canShutDown = true;

    [RelayCommand(CanExecute = nameof(CanShutDown))]
    public void SysClose()
    {
        this._logger?.LogInformation("电脑关机");
        ShutdownSystem(false);
    }


    [RelayCommand(CanExecute = nameof(CanShutDown))]
    public void SysReboot()
    {
        this._logger?.LogInformation("电脑重启");
        ShutdownSystem(true);
    }


    private void ShutdownSystem(bool reboot)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            // Windows
            var args = reboot ? "/r /t 0" : "/s /t 0";
            Process.Start(new ProcessStartInfo
            {
                FileName = "shutdown",
                Arguments = args,
                CreateNoWindow = true,
                UseShellExecute = false
            });
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            // Linux
            var args = reboot ? "-r now" : "-h now";
            Process.Start(new ProcessStartInfo
            {
                FileName = "shutdown",
                Arguments = args,
                CreateNoWindow = true,
                UseShellExecute = false
            });
        }
        else
        {
            throw new PlatformNotSupportedException("当前系统不支持关机或重启操作。");
        }
    }
}