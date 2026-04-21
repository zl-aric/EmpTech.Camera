using System;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Core.Enums;
using EmpTech.QualityValidate.Plugins.ChengDu;

namespace EmpTech.Camera.App.Settings.ManualCheck;

public partial class ManualCheckSettingModel : SettingModelBase<PluginOption, ManualCheckExtenOption>
{
    public Array Runtimes { get; } = Enum.GetValues(typeof(PeripheralDeviceRuntime));


    /// <summary>
    /// 是否开启人检
    /// </summary>
    [ObservableProperty] private bool _enabled;

    /// <summary>
    /// 人检运行时
    /// </summary>
    [ObservableProperty] private PeripheralDeviceRuntime _runtime;

    /// <summary>
    /// 最大查询次数
    /// </summary>
    [ObservableProperty] private int _maxQueryAttempts;

    /// <summary>
    /// 查询间隔时间秒
    /// </summary>
    [ObservableProperty] private int _queryIntervalSeconds;


    /// <summary>
    /// 人检接口地址
    /// </summary>
    [ObservableProperty] private string _url;

    /// <summary>
    /// 人检平台的用户ID
    /// </summary>
    [ObservableProperty] private string _userId;

    /// <summary>
    /// 人检平台的密码
    /// </summary>
    [ObservableProperty] private string _password;

    /// <summary>
    /// 人检平台的设备ID
    /// </summary>
    [ObservableProperty] private string _deviceId;

    /// <summary>
    /// 人检图片，存储路径
    /// </summary>
    [ObservableProperty] private string _storagePath;


    public ManualCheckSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}