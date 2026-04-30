using EmpTech.Core;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;

namespace EmpTech.QualityValidate.Plugins.JiangXi;

/// <summary>
/// 在原本的旧的逻辑中,包含上传雄帝质检平台的逻辑，最新版本已经删除
/// </summary>
[PluginMetadata(
    name: PluginConstants.XDJiangXiPlugin,
    version: "1.25.0121.1",
    description: "江西一窗通拍(YCTP)照片检测平台",
    photoTypes: [])]
public class PluginService : IPhotoQualityValidate
{
    private readonly YCTPServiceWrapper _yctpWrapper;
    private readonly IOptionsMonitor<PluginOption> _option;
    private string _photoserial = "";

    public PluginService(ILogger<PluginService> logger, IHttpClientFactory factory,
        IOptionsMonitor<PluginOption> option)
    {
        this.Logger = logger;
        this.HttpClientFactory = factory;
        this._option = option;
        this._yctpWrapper = new YCTPServiceWrapper(
            this.HttpClientFactory,
            this._option.CurrentValue.YctpPublicKey ?? "",
            this._option.CurrentValue.YctpPrivateKey ?? "");
    }

    public IHttpClientFactory HttpClientFactory { get; init; }
    public ILogger Logger { get; init; }
    public PluginMetadata PluginMetadata => IPhotoQualityValidate.GetMetadata<PluginService>();

    public async Task<EmpTechGenericityResult<DetectModel>> ValidateAsync(ValidateArgs args)
    {
        var photoPath = args.PhotoPath;

        if (photoPath == null || (!photoPath.EndsWith("jpg") && !photoPath.EndsWith("jpeg")))
            return new EmpTechGenericityResult<DetectModel>(false, $"{photoPath}错误的图片格式，只支持jpg,jpeg格式");

        if (!File.Exists(photoPath))
            return new EmpTechGenericityResult<DetectModel>(false, $"{photoPath}图片不存在");

        var uploadResult = await UploadToYctpAsync(args, photoPath);
        if (!uploadResult.Successed)
            return new EmpTechGenericityResult<DetectModel>(false,
                $"一窗通拍接口上传异常：{uploadResult.ErrorMessage}");

        _photoserial = uploadResult.Data ?? "";

        var queryResult = await QueryYctpAsync();
        return queryResult;
    }

    public Task<EmpTechResult> ForceThroughAsync()
    {
        return Task.FromResult(new EmpTechResult(false, "一窗通拍平台不支持强制通过"));
    }

    public Task<EmpTechResult> ConfirmAsync()
    {
        return Task.FromResult(new EmpTechResult(false, "一窗通拍平台不支持确认操作"));
    }

    /// <summary>
    /// 上传照片到一窗通拍(YCTP)，带Polly重试
    /// </summary>
    private async Task<EmpTechGenericityResult<string>> UploadToYctpAsync(ValidateArgs args, string photoPath)
    {
        var retryPolicy = new ResiliencePipelineBuilder<EmpTechGenericityResult<string>>()
            .AddRetry(new RetryStrategyOptions<EmpTechGenericityResult<string>>
            {
                MaxRetryAttempts = _option.CurrentValue.YctpMaxRetryCount,
                Delay = TimeSpan.FromMilliseconds(_option.CurrentValue.YctpUploadInterval),
                BackoffType = DelayBackoffType.Constant,
                ShouldHandle = new PredicateBuilder<EmpTechGenericityResult<string>>()
                    .HandleResult(r => !r.Successed),
                OnRetry = retryArguments =>
                {
                    Logger.LogDebug("{PluginDescription}一窗通拍上传第 {Attempt} 次重试，原因：{Reason}",
                        PluginMetadata.Description, retryArguments.AttemptNumber + 1,
                        retryArguments.Outcome.Result?.ErrorMessage);
                    return ValueTask.CompletedTask;
                }
            })
            .Build();

        try
        {
            return await retryPolicy.ExecuteAsync(
                async _ => await DoUploadToYctpAsync(args, photoPath), CancellationToken.None);
        }
        catch (Exception ex)
        {
            var message = $"{PluginMetadata.Description}一窗通拍上传异常：{ex}";
            Logger.LogError(message);
            return new EmpTechGenericityResult<string>(false, message);
        }
    }

    /// <summary>
    /// 执行一次一窗通拍上传
    /// </summary>
    private async Task<EmpTechGenericityResult<string>> DoUploadToYctpAsync(ValidateArgs args, string photoPath)
    {
        var mpContent = string.Empty;
        var picType = args.PhotoType switch
        {
            "IDCard" => 1,
            "ExitAndEntry" or "ExitAndEntry_Blue" or "ExitAndEntry_Foreigner" or "ExitAndEntry_Reentry" => 2,
            "DriverLicense" => 5,
            _ => 1
        };

        var photoBase64 = PluginConstants.ConvertImageToBase64(photoPath);

        return await _yctpWrapper.UploadAsync(
            _option.CurrentValue.YctpUploadUrl,
            _option.CurrentValue.YctpUserSecretCode ?? "",
            args.DocumentNo,
            args.IdCardName ?? "",
            photoBase64,
            mpContent,
            picType);
    }

    /// <summary>
    /// 查询一窗通拍(YCTP)检测结果，带Polly重试
    /// </summary>
    private async Task<EmpTechGenericityResult<DetectModel>> QueryYctpAsync()
    {
        var retryPolicy = new ResiliencePipelineBuilder<EmpTechGenericityResult<DetectModel>>()
            .AddRetry(new RetryStrategyOptions<EmpTechGenericityResult<DetectModel>>
            {
                MaxRetryAttempts = _option.CurrentValue.YctpQueryMaxTimes,
                Delay = TimeSpan.FromMilliseconds(_option.CurrentValue.YctpQueryInterval),
                BackoffType = DelayBackoffType.Constant,
                ShouldHandle = new PredicateBuilder<EmpTechGenericityResult<DetectModel>>()
                    .HandleResult(r => ShouldRetryQuery(r)),
                OnRetry = retryArguments =>
                {
                    Logger.LogDebug("{PluginDescription}一窗通拍查询第 {Attempt} 次重试",
                        PluginMetadata.Description, retryArguments.AttemptNumber + 1);
                    return ValueTask.CompletedTask;
                }
            })
            .Build();

        try
        {
            return await retryPolicy.ExecuteAsync(
                async _ => await DoQueryYctpAsync(), CancellationToken.None);
        }
        catch (Exception ex)
        {
            var message = $"{PluginMetadata.Description}一窗通拍查询异常：{ex}";
            Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }

    /// <summary>
    /// 执行一次一窗通拍查询
    /// </summary>
    private async Task<EmpTechGenericityResult<DetectModel>> DoQueryYctpAsync()
    {
        var queryResult = await _yctpWrapper.QueryAsync(
            _option.CurrentValue.YctpQueryUrl,
            _option.CurrentValue.YctpIpAddress,
            _photoserial);

        var detectResult = new DetectModel();

        switch (queryResult.Status)
        {
            case YctpQueryStatus.Success:
                detectResult.DetectType = DetectType.OK;
                detectResult.PhotoReceiveNumber = _photoserial;
                return new EmpTechGenericityResult<DetectModel>(true, "照片检测合格", detectResult);

            case YctpQueryStatus.Waiting:
            case YctpQueryStatus.NoResult:
                detectResult.DetectType = DetectType.Detecting;
                return new EmpTechGenericityResult<DetectModel>(false, "检测中", detectResult);

            case YctpQueryStatus.Failed:
                detectResult.DetectType = DetectType.NG;
                return new EmpTechGenericityResult<DetectModel>(false,
                    $"一窗通拍检测：{queryResult.Message}", detectResult);

            default:
                detectResult.DetectType = DetectType.NG;
                return new EmpTechGenericityResult<DetectModel>(false, "未知检测结果", detectResult);
        }
    }

    /// <summary>
    /// 判断一窗通拍查询是否需要重试（检测中状态需重试）
    /// </summary>
    private static bool ShouldRetryQuery(EmpTechGenericityResult<DetectModel> result)
    {
        if (result.Successed)
            return false;
        return result.Data?.DetectType == DetectType.Detecting;
    }
}

