using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Settings;
using EmpTech.Core.Enums;
using EmpTech.Printer.DisPhotoPrint;
using System;

namespace EmpTech.Camera.App.Settings.PhotoPrint;

[Menu(7, GroupName = "外设配置")]
public partial class PhotoPrintSettingModel : SettingModelBase<PhotoPrinterOption, PhotoPrinterExtenOption>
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
    /// 是否需要收费
    /// </summary>
    [ObservableProperty] private bool _chargeOrNot;

    /// <summary>
    /// 不收费时,是否需要管理员确认,那么需要提供跳过按钮
    /// </summary>
    [ObservableProperty] private bool _needAdminConfirm;

    /// <summary>
    /// 打印所需要的时间
    /// </summary>
    [ObservableProperty] private int _printTime;
    
    [ObservableProperty] private int _ledIndex;

    public PhotoPrintSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}