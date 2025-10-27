using EmpTech.DisService;

namespace EmpTech.DisPhotoCapture;

public interface IPhotoCaptureService
{
    /// <summary>
    /// 是否已经初始化过了
    /// </summary>
    public bool HasInit { get; set; }

    /// <summary>
    /// 相机初始化
    /// </summary>
    /// <returns></returns>
    Task<bool> InitAsync(int? timeout = null,CancellationToken cancellationToken = default);

    /// <summary>
    /// 链接相机
    /// </summary>
    /// <returns></returns>
    Task<string> OpenAsync(int? timeout = null,CancellationToken cancellationToken = default);

    /// <summary>
    /// 开始拍照
    /// </summary>
    /// <returns></returns>
    IAsyncEnumerable<DisResponseModel> StartCaptureAsync(StartCaptureParam startCaptureParam, int? timeout = null,CancellationToken cancellationToken = default);

    /// <summary>
    /// 终止拍照
    /// </summary>
    /// <returns></returns>
    Task<bool> StopCaptureAsync(int? timeout = null,CancellationToken cancellationToken = default);

    /// <summary>
    /// 抓拍
    /// </summary>
    /// <returns></returns>
    Task<bool> TakePhotoAsync(int? timeout = null,CancellationToken cancellationToken = default);
}