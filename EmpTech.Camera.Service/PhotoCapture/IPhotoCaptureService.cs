using EmpTech.Camera.Service.DISWrapper;

namespace EmpTech.Camera.Service.PhotoCapture;

public interface IPhotoCaptureService
{
    /// <summary>
    /// 相机初始化
    /// </summary>
    /// <returns></returns>
    Task<bool> InitAsync(int? timeout = null);

    /// <summary>
    /// 链接相机
    /// </summary>
    /// <returns></returns>
    Task<string> OpenAsync(int? timeout = null);

    /// <summary>
    /// 开始拍照
    /// </summary>
    /// <returns></returns>
    IAsyncEnumerable<DisResponseModel> StartCaptureAsync(StartCaptureParam startCaptureParam, int? timeout = null);

    /// <summary>
    /// 终止拍照
    /// </summary>
    /// <returns></returns>
    Task<bool> StopCaptureAsync(int? timeout = null);

    /// <summary>
    /// 抓拍
    /// </summary>
    /// <returns></returns>
    Task<bool> TakePhotoAsync(int? timeout = null);
}