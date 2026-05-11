using System.Net.Http.Json;
using EmpTech.Core;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using Polly;
using Polly.Retry;

namespace EmpTech.QualityValidate.Plugins.HuBei;

/// <summary>
/// 湖北天创照片检测
/// 上传 /sysuser/user_uploadphotojk.action，查询 /sysuser/user_getjieguojk.action
/// </summary>
[PluginMetadata(
    name: PluginConstants.HuBeiPlugin,
    version: "1.24.0301.1",
    description: "湖北天创照片检测",
    photoTypes: [])]
public class PluginService : IPhotoQualityValidate
{
    private readonly IOptionsMonitor<PluginOption> _option;
    private string _lastIdentityId = "";
    private string _lastIdCardNo = "";

    public PluginService(ILogger<PluginService> logger, IHttpClientFactory factory,
        IOptionsMonitor<PluginOption> option)
    {
        Logger = logger;
        HttpClientFactory = factory;
        _option = option;
    }

    public IHttpClientFactory HttpClientFactory { get; init; }
    public ILogger Logger { get; init; }
    public PluginMetadata PluginMetadata => IPhotoQualityValidate.GetMetadata<PluginService>();

    public async Task<EmpTechGenericityResult<DetectModel>> ValidateAsync(ValidateArgs args)
    {
        var uploadResult = await UploadPhotoAsync(args);
        if (!uploadResult.Successed)
            return uploadResult;

        var queryResult = await QueryPhotoAsync();
        return queryResult;
    }

    public async Task<EmpTechResult> ForceThroughAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<EmpTechResult> ConfirmAsync()
    {
        throw new NotImplementedException();
    }

    private async Task<EmpTechGenericityResult<DetectModel>> UploadPhotoAsync(ValidateArgs args)
    {
        _lastIdentityId = "";
        _lastIdCardNo = "";
        try
        {
            var requestObj = new JObject
            {
                ["username"] = _option.CurrentValue.User,
                ["password"] = _option.CurrentValue.Password,
                ["image"] = PluginConstants.ConvertImageToBase64(args.PhotoPath),
                ["sfzh"] = args.DocumentNo
            };

            Logger.LogDebug("{PluginDescription}照片上传参数：idCardNo={idCardNo}", PluginMetadata.Description, args.DocumentNo);

            var uploadUrl = _option.CurrentValue.Ip.TrimEnd('/') + "/sysuser/user_uploadphotojk.action";
            var client = HttpClientFactory.CreateClient(PluginMetadata.Name);
            using var response = await client.PostAsJsonAsync(uploadUrl, requestObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogDebug("{PluginDescription}照片上传返回：{responseStr}", PluginMetadata.Description, responseStr);

            var responseObj = JObject.Parse(responseStr);
            var result = responseObj["result"]?.ToString();
            if (result == "00")
            {
                _lastIdentityId = responseObj["identityid"]?.ToString() ?? "";
                _lastIdCardNo = args.DocumentNo;
                return new EmpTechGenericityResult<DetectModel>(true);
            }

            var errorMsg = result switch
            {
                "01" => "用户名或密码输入有误或身份证号为空",
                "02" => "传入图片为空",
                "03" => "图片格式异常或不是图片",
                "04" => "图片不能大于10M",
                _ => $"照片上传异常，错误码：{result}"
            };
            var message = $"{PluginMetadata.Description}{errorMsg}";
            Logger.LogWarning(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
        catch (Exception ex)
        {
            var message = $"{PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }

    private async Task<EmpTechGenericityResult<DetectModel>> QueryPhotoAsync()
    {
        var retryPolicy = new ResiliencePipelineBuilder<EmpTechGenericityResult<DetectModel>>()
            .AddRetry(new RetryStrategyOptions<EmpTechGenericityResult<DetectModel>>
            {
                MaxRetryAttempts = _option.CurrentValue.QueryMaxTimes,
                Delay = TimeSpan.FromMilliseconds(_option.CurrentValue.Interval),
                BackoffType = DelayBackoffType.Constant,
                ShouldHandle = new PredicateBuilder<EmpTechGenericityResult<DetectModel>>()
                    .HandleResult(r => ShouldRetry(r)),
                OnRetry = retryArguments =>
                {
                    Logger.LogDebug("{PluginDescription}照片查询第 {Attempt} 次重试",
                        PluginMetadata.Description, retryArguments.AttemptNumber + 1);
                    return ValueTask.CompletedTask;
                }
            })
            .Build();

        try
        {
            return await retryPolicy.ExecuteAsync(async _ => await DoQueryPhotoAsync(), CancellationToken.None);
        }
        catch (Exception e)
        {
            var message = $"{PluginMetadata.Description}查询检测结果异常：{e}";
            Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }

    private static bool ShouldRetry(EmpTechGenericityResult<DetectModel> result)
    {
        if (result.Successed)
            return false;
        return result.Data?.DetectType == DetectType.Detecting;
    }

    private async Task<EmpTechGenericityResult<DetectModel>> DoQueryPhotoAsync()
    {
        if (string.IsNullOrEmpty(_lastIdentityId))
            return new EmpTechGenericityResult<DetectModel>(false, "未查询到照片检测结果，请先上传照片");

        var requestObj = new JObject
        {
            ["username"] = _option.CurrentValue.User,
            ["password"] = _option.CurrentValue.Password,
            ["identityid"] = _lastIdentityId
        };

        var queryUrl = _option.CurrentValue.Ip.TrimEnd('/') + "/sysuser/user_getjieguojk.action";
        var client = HttpClientFactory.CreateClient(PluginMetadata.Name);
        using var response = await client.PostAsJsonAsync(queryUrl, requestObj);
        response.EnsureSuccessStatusCode();
        var responseStr = await response.Content.ReadAsStringAsync();
        Logger.LogDebug("{PluginDescription}照片查询返回：{responseStr}", PluginMetadata.Description, responseStr);

        var responseObj = JObject.Parse(responseStr);
        var result = responseObj["result"]?.ToString();
        var detectResult = new DetectModel();

        switch (result)
        {
            case "00":
                detectResult.DetectType = DetectType.OK;
                detectResult.PhotoReceiveNumber = _lastIdentityId;

                if (_option.CurrentValue.DownloadPSPhoto == "1" &&
                    !string.IsNullOrEmpty(_option.CurrentValue.DownloadSavePath))
                {
                    var downloadPath = await TryDownloadPhotoAsync(_lastIdentityId, _lastIdCardNo);
                    if (!string.IsNullOrEmpty(downloadPath))
                    {
                        detectResult.UsePltPhoto = true;
                        detectResult.PhotoReceivePath = downloadPath;
                    }
                }

                return new EmpTechGenericityResult<DetectModel>(true, "照片检测合格", detectResult);

            case "03":
            case "04":
                detectResult.DetectType = DetectType.Detecting;
                return new EmpTechGenericityResult<DetectModel>(false, "检测中", detectResult);

            case "05":
                detectResult.DetectType = DetectType.NG;
                return new EmpTechGenericityResult<DetectModel>(false, responseObj["reason"]?.ToString() ?? "照片质量检测不合格", detectResult);

            case "01":
                detectResult.DetectType = DetectType.NG;
                return new EmpTechGenericityResult<DetectModel>(false, "用户名或密码有误", detectResult);

            case "02":
                detectResult.DetectType = DetectType.NG;
                return new EmpTechGenericityResult<DetectModel>(false, "传入受理号为空或受理号有误", detectResult);

            default:
                detectResult.DetectType = DetectType.NG;
                return new EmpTechGenericityResult<DetectModel>(false, $"未知结果码：{result}", detectResult);
        }
    }

    private async Task<string> TryDownloadPhotoAsync(string identityId, string idCardNo)
    {
        try
        {
            var requestObj = new JObject
            {
                ["username"] = _option.CurrentValue.User,
                ["password"] = _option.CurrentValue.Password,
                ["identityid"] = identityId
            };

            var downloadUrl = _option.CurrentValue.Ip.TrimEnd('/') + "/sysuser/user_getphotojk.action";
            var client = HttpClientFactory.CreateClient(PluginMetadata.Name);
            using var response = await client.PostAsJsonAsync(downloadUrl, requestObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();

            var responseObj = JObject.Parse(responseStr);
            if (responseObj["result"]?.ToString() == "00")
            {
                var imageBase64 = responseObj["image"]?.ToString();
                if (!string.IsNullOrEmpty(imageBase64))
                {
                    var savePath = Path.Combine(_option.CurrentValue.DownloadSavePath, idCardNo + ".jpg");
                    PluginConstants.SaveBase64AsImage(imageBase64, savePath);
                    Logger.LogDebug("{PluginDescription}质检照片下载成功：{savePath}", PluginMetadata.Description, savePath);
                    return savePath;
                }
            }
        }
        catch (Exception ex)
        {
            Logger.LogWarning("{PluginDescription}质检照片下载失败：{ex}", PluginMetadata.Description, ex.Message);
        }

        return "";
    }
}

