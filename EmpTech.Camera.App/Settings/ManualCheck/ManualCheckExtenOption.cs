using System;
using System.IO;
using System.Runtime.InteropServices;
using EmpTech.Core.Enums;
using EmpTech.Core.Option;

namespace EmpTech.Camera.App.Settings.ManualCheck;

public class ManualCheckExtenOption : BaseOption<ManualCheckExtenOption>
{
    /// <summary>
    /// 是否开启人检
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// 人检运行时
    /// </summary>
    public PeripheralDeviceRuntime Runtime { get; set; }

    /// <summary>
    /// 人检图片，存储路径
    /// </summary>
    public string StoragePath { get; set; }

    public ManualCheckExtenOption()
    {
        Enabled = true;
        Runtime = PeripheralDeviceRuntime.Mock;
        StoragePath = Path.Combine(AppContext.BaseDirectory, "ManualCheckStorage");
    }
}