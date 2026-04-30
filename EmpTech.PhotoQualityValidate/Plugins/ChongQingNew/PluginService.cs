using System.Text;
using System.Web;
using EmpTech.Core;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Polly;
using Polly.Retry;

namespace EmpTech.QualityValidate.Plugins.ChongQingNew;

[PluginMetadata(
    name: PluginConstants.ChongQingNewPlugin,
    version: "1.22.0110.1",
    description: "重庆新质检平台",
    photoTypes: ["ExitAndEntry", "ExitAndEntry_Blue", "IDCard", "ExitAndEntry_Reentry", "ExitAndEntry_Foreigner"])]
public class PluginService(
    ILogger<PluginService> logger,
    IHttpClientFactory factory,
    IOptionsMonitor<PluginOption> option)
    : IPhotoQualityValidate
{
    private string _fileId;

    public IHttpClientFactory HttpClientFactory { get; init; } = factory;
    public ILogger Logger { get; init; } = logger;
    public PluginMetadata PluginMetadata => IPhotoQualityValidate.GetMetadata<PluginService>();

    public async Task<EmpTechGenericityResult<DetectModel>> ValidateAsync(ValidateArgs args)
    {
        var uploadResult = await UploadPhotoAsync(args);
        if (!uploadResult.Successed)
            return uploadResult;

        var queryResult = await QueryPhotoAsync(args);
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

    /// <summary>
    /// 查询照片状态，带重试策略
    /// </summary>
    public async Task<EmpTechGenericityResult<DetectModel>> QueryPhotoAsync(ValidateArgs args)
    {
        // 配置 Polly 重试策略
        var retryPolicy = new ResiliencePipelineBuilder<EmpTechGenericityResult<DetectModel>>()
            .AddRetry(new RetryStrategyOptions<EmpTechGenericityResult<DetectModel>>
            {
                MaxRetryAttempts = option.CurrentValue.QueryMaxTimes,
                Delay = TimeSpan.FromMilliseconds(option.CurrentValue.Interval),
                BackoffType = DelayBackoffType.Constant,
                ShouldHandle = new PredicateBuilder<EmpTechGenericityResult<DetectModel>>()
                    .HandleResult(r => ShouldRetry(r)),
                OnRetry = retryArguments =>
                {
                    Logger.LogDebug("{PluginDescription}照片查询第 {Attempt} 次重试", this.PluginMetadata.Description,
                        retryArguments.AttemptNumber + 1);
                    return ValueTask.CompletedTask;
                }
            })
            .Build();

        try
        {
            return await retryPolicy.ExecuteAsync(async token => await DoQueryPhotoAsync(args), CancellationToken.None);
        }
        catch (Exception e)
        {
            var message = $"{this.PluginMetadata.Description}照片查询失败,错误明细:{e}";
            this.Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }

    /// <summary>
    /// 判断是否需要重试：当结果为 -1 或 9 时不需要重试，其他情况需要重试
    /// </summary>
    private static bool ShouldRetry(EmpTechGenericityResult<DetectModel> result)
    {
        // 如果执行成功，不需要重试
        if (result.Successed)
            return false;

        // 不是照片检测中状态，不需要重试
        return result.Data!.DetectType != DetectType.Detecting;
    }

    /// <summary>
    /// 实际执行查询操作
    /// </summary>
    private async Task<EmpTechGenericityResult<DetectModel>> DoQueryPhotoAsync(ValidateArgs args)
    {
        var joArgs = new JObject
        {
            ["ACTION"] = "QUERY_STATE"
        };

        var joParams = new JObject
        {
            ["UID"] = option.CurrentValue.UID,
            ["DID"] = option.CurrentValue.DID,
            ["PWD"] = option.CurrentValue.PWD,
            ["FILE_ID"] = _fileId
        };

        joArgs["DATA"] = joParams;
        var Args = new JObject
        {
            ["json"] = HttpUtility.UrlEncode(joArgs.ToString())
        };

        var strArgs = JsonConvert.SerializeObject(Args);

        var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
        using var content = new StringContent(strArgs, Encoding.UTF8, "application/x-www-form-urlencoded");

        using var response = await client.PostAsync(option.CurrentValue.QueryUrl, content);
        response.EnsureSuccessStatusCode();
        var responseResult = await response.Content.ReadAsStringAsync();
        Logger.LogDebug("{PluginDescription}照片查询返回结果：{responseResult}", this.PluginMetadata.Description,
            responseResult);

        var joRet = (JObject)JsonConvert.DeserializeObject(responseResult);

        var result = new DetectModel();

        if (joRet["RESULT"].ToString() == "0") //成功
        {
            var FILE_STATE = joRet["DATA"]["FILE_STATE"].ToString();
            var errMsg = joRet["DATA"]["ERROR_MSG"].ToString();
            var sMsg = joRet["DATA"]["S_MSG"].ToString();
            switch (FILE_STATE)
            {
                case "-1":
                    result.DetectType = DetectType.NG;
                    return new EmpTechGenericityResult<DetectModel>(false, errMsg, result);
                case "5":
                    result.DetectType = DetectType.NG;
                    return new EmpTechGenericityResult<DetectModel>(false, $"机检不合格 {sMsg}", result);
                case "0":
                    result.DetectType = DetectType.Detecting;
                    return new EmpTechGenericityResult<DetectModel>(false, "检测中", result);
                case "9":
                    result.DetectType = DetectType.OK;
                    result.UsePltCode = true;
                    result.PhotoReceiveNumber = "";
                    if (option.CurrentValue.EnableDownloadPhoto)
                    {
                        var downloadResult = await DownloadPhotoAsync(args, joArgs);
                        if (!downloadResult.Successed)
                            return downloadResult;
                    }
                    else
                    {
                        result.UsePltPhoto = false;
                    }
                    return new EmpTechGenericityResult<DetectModel>(true, "照片检测通过", result);
                default:
                    result.DetectType = DetectType.Detecting;
                    return new EmpTechGenericityResult<DetectModel>(false, errMsg, result);
            }
        }

        var msg = joRet["MSG"].ToString();
        return new EmpTechGenericityResult<DetectModel>(false, msg, result);
    }

    /// <summary>
    /// 下载照片
    /// </summary>
    private async Task<EmpTechGenericityResult<DetectModel>> DownloadPhotoAsync(ValidateArgs args, JObject joArgs)
    {
        var result = new DetectModel { DetectType = DetectType.OK };
        
        joArgs["ACTION"] = "DOWN_LOAD_RESULT_IMAGE";
        var argsStr = JsonConvert.SerializeObject(joArgs);
        var downloadStr = $"json={HttpUtility.UrlEncode(argsStr)}";
        var downLoadPath = Path.Combine(option.CurrentValue.DownloadPhotoPath, args.DocumentNo + ".jpg");
        
        Logger.LogDebug("{PluginDescription}照片下载参数：{downloadStr},下载完整路径:{fullPath}",
            this.PluginMetadata.Description, downloadStr, downLoadPath);

        var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
        using var downLoadContent = new StringContent(downloadStr, Encoding.UTF8, "application/x-www-form-urlencoded");
        using var downLoadResponse = await client.PostAsync(option.CurrentValue.QueryUrl, downLoadContent);
        downLoadResponse.EnsureSuccessStatusCode();
        var downLoadResponseStr = await downLoadResponse.Content.ReadAsStringAsync();

        var downLoadObj = (JObject)JsonConvert.DeserializeObject(downLoadResponseStr);
        if (downLoadObj["RESULT"].ToString() == "0")//成功
        {
            var FILE_STATE = downLoadObj["DATA"]["FILE_STATE"].ToString();
            switch (FILE_STATE)
            {
                case "9":
                    var base64Img = downLoadObj["DATA"]["FILE_BASE_INFOR"].ToString();
                    PluginConstants.SaveBase64AsImage(base64Img, downLoadPath);
                    return new EmpTechGenericityResult<DetectModel>(true, "", result);
                default:
                    return new EmpTechGenericityResult<DetectModel>(false, 
                        $"下载照片出错:{downLoadObj["DATA"]["ERROR_MSG"]}", result);
            }
        }
        else
        {
            return new EmpTechGenericityResult<DetectModel>(false, 
                $"下载照片出错:{downLoadObj["MSG"]}", result);
        }
    }

    private async Task<EmpTechGenericityResult<DetectModel>> UploadPhotoAsync(ValidateArgs args)
    {
        try
        {
            var joArgs = new JObject
            {
                ["ACTION"] = "UPLOAD"
            };

            var joParams = new JObject
            {
                ["UID"] = option.CurrentValue.UID,
                ["DID"] = option.CurrentValue.DID,
                ["PWD"] = option.CurrentValue.PWD,
                ["USE_TYPE"] = args!.PhotoType switch
                {
                    "IDCard" => "0",
                    "ExitAndEntry" or "ExitAndEntry_Reentry" or "ExitAndEntry_Foreigner" => "2",
                    _ => "1"
                },
                ["SFZHM"] = args.DocumentNo,
                ["PHONE"] = "",
                ["FILE_NAME"] = args.DocumentNo + ".jpg",
                ["FILE_BASE_INFOR"] = PluginConstants.ConvertImageToJpegBase64(args.PhotoPath),
                ["FILE_RESULT_BASE_INFOR"] = PluginConstants.ConvertImageToBase64(args.PhotoPath),
            };
            joArgs["DATA"] = joParams;

            var Args = new JObject
            {
                ["json"] = HttpUtility.UrlEncode(joArgs.ToString())
            };
            var strArgs = JsonConvert.SerializeObject(Args);
            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            // 创建请求内容
            using var content = new StringContent(strArgs, Encoding.UTF8, "application/x-www-form-urlencoded");

            // 发送请求
            using var response = await client.PostAsync(option.CurrentValue.Url, content);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            Logger.LogDebug("{PluginDescription}照片上传返回结果：{strCheckResult}", this.PluginMetadata.Description,
                result);

            var joRet = (JObject)JsonConvert.DeserializeObject(result);
            if (joRet?["RESULT"].ToString() == "0") //成功
            {
                _fileId = joRet["DATA"]["FILE_ID"].ToString();
                return new EmpTechGenericityResult<DetectModel>(true);
            }

            var message = $"{this.PluginMetadata.Description}照片上传失败,错误{joRet["RESULT"]},错误明细:{joRet["MSG"]}";
            this.Logger.LogWarning(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败,错误明细:{ex}";
            this.Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }
}

