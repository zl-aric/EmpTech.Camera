using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Settings;
using EmpTech.Camera.App.Settings.A4Print;
using EmpTech.Core.Enums;
using EmpTech.Printer.DisA4Print;
using System;

namespace EmpTech.Camera.App.Settings.A4Print;

[Menu(6, GroupName = "外设配置")]
public partial class A4PrintSettingModel : SettingModelBase<A4PrinterOption, A4PrinterExtenOption>
{
    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));

    /// <summary>
    /// 打印机是否可用
    /// </summary>
    [ObservableProperty] private bool _enabled;

    /// <summary>
    /// 打印机运行时
    /// </summary>
    [ObservableProperty] private PeripheralDeviceRuntime _runtime;

    /// <summary>
    /// 打印机工位号
    /// </summary>
    [ObservableProperty] private string _station;

    /// <summary>
    /// 打印机重试次数 0表示不能重试
    /// </summary>
    [ObservableProperty] private int _retryTimes;

    /// <summary>
    /// 打印所需要的时间
    /// </summary>
    [ObservableProperty] private int _printTime;
    
    [ObservableProperty] private int _ledIndex;

    public A4PrintSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}