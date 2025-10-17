using System;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.Printer.EntrySlip;

namespace EmpTech.Camera.App.Settings.Print;

public partial class EntrySlipSettingModel : SettingModelBase<EntrySlipOption>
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
    /// 凭条打印机姓名是否脱敏打印
    /// </summary>
    [ObservableProperty] private bool _nameEncrypted;

    /// <summary>
    /// 打印所需要的时间
    /// </summary>
    [ObservableProperty] private int _printTime;
    
    public EntrySlipSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}