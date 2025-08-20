using EmpTech.Camera.Service.DISWrapper;

namespace EmpTech.Camera.Service.PhotoCapture;

public interface IPhotoCaptureService
{
    /// <summary>
    /// 相机初始化
    /// </summary>
    /// <returns></returns>
    Task<bool> InitAsync();
    
    /// <summary>
    /// 链接相机
    /// </summary>
    /// <returns></returns>
    Task<string> OpenAsync();
    
    /// <summary>
    /// 开始拍照
    /// </summary>
    /// <returns></returns>
    IAsyncEnumerable<DisResponseModel> StartCaptureAsync(StartCaptureParam  startCaptureParam);
    
    /// <summary>
    /// 终止拍照
    /// </summary>
    /// <returns></returns>
    Task<bool> StopCaptureAsync();
    
    /// <summary>
    /// 抓拍
    /// </summary>
    /// <returns></returns>
    Task<bool> TakePhotoAsync();
}