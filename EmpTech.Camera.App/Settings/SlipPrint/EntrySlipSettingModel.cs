using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Settings;
using EmpTech.Core.Enums;
using EmpTech.Printer.DisEntrySlipPrint;
using System;

namespace EmpTech.Camera.App.Settings.SlipPrint;

[Menu(8, GroupName = "外设配置")]
public partial class EntrySlipSettingModel : SettingModelBase<EntrySlipOption, EntrySlipExtenOption>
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
    
    [ObservableProperty] private int _ledIndex;

    public EntrySlipSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}