using System.Runtime.InteropServices;
using EmpTech.Core.Enums;
using EmpTech.Core.Option;

namespace EmpTech.Camera.App.Settings.TakePhoto;

public class TakePhotoOption : BaseOption<TakePhotoOption>
{
    #region 拍照须知页面限制

    /// <summary>
    /// 拍照提示阅读时间
    /// </summary>
    public int TipReadTime { get; set; }

    /// <summary>
    /// 是否可以自动跳转到拍照页面
    /// </summary>
    public bool AutoSkipEnabled { get; set; }

    #endregion 拍照须知页面限制

    #region 拍照相关限制

    /// <summary>
    /// 照相服务停止脚本路径
    /// </summary>
    public string PhotoServerStopPath { get; set; }

    /// <summary>
    /// 照相服务重启脚本路径
    /// </summary>
    public string PhotoServerStartPath { get; set; }

    /// <summary>
    /// 拍照背景颜色是否为蓝色
    /// </summary>
    public bool PhotoBackgroundIsBlue { get; set; }

    /// <summary>
    /// 照相服务运行时
    /// </summary>
    public PeripheralDeviceRuntime Runtime { get; set; }

    /// <summary>
    /// 是否开启拍照限制
    /// </summary>
    public bool RestrictionEnable { get; set; }

    /// <summary>
    /// 拍照次数限制
    /// </summary>
    public int TakePhotoTimes { get; set; }

    /// <summary>
    /// 拍照间隔时间（分）
    /// </summary>
    public int IntervalTime { get; set; }

    /// <summary>
    /// 当有合格照片时，是否展示重拍按钮
    /// </summary>
    public bool ShowReTakeButton { get; set; }

    /// <summary>
    /// 是否可以强制通过，当照片都不合格时
    /// </summary>
    public bool ForcepassEnable { get; set; }

    /// <summary>
    /// 自动选择照片的时间
    /// </summary>
    public int AutoSelectPhotoTime { get; set; }

    #endregion 拍照相关限制

    public TakePhotoOption()
    {
        this.PhotoBackgroundIsBlue = false;
        this.TipReadTime = 5;
        this.AutoSkipEnabled = true;
        this.RestrictionEnable = true;
        this.TakePhotoTimes = 3;
        this.IntervalTime = 10;
        this.ShowReTakeButton = true;
        this.ForcepassEnable = true;
        this.AutoSelectPhotoTime = 15;

        this.PhotoServerStartPath = RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
            ? @"/opt/Emperor/bin/EmpDIS/data/PhotoCaptureService/StartCaptureService.sh"
            : @"D:\EmpDIS_ToZhangLong\bin\EmpDIS.exe";

        this.PhotoServerStopPath = RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
            ? @"/opt/Emperor/bin/EmpDIS/data/PhotoCaptureService/StopCaptureService.sh"
            : @"D:\EmpDIS_ToZhangLong\bin\EmpDIS.exe";
    }
}