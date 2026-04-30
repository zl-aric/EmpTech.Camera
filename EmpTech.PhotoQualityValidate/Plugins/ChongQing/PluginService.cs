using System.Text;
using EmpTech.Core;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Polly;
using Polly.Retry;

namespace EmpTech.QualityValidate.Plugins.ChongQing;

[PluginMetadata(
    name: PluginConstants.ChongQingPlugin,
    version: "1.21.0628.1",
    description: "重庆质检平台",
    photoTypes: [])]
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

    /// <summary>
    /// 返回对象 Data为int
    /// -1照片不合格、人工坐席繁忙合格
    /// -99 请求返回结果不符合要
    /// -999 一般是发生未知的异
    /// 其他错误码是未知错误
    /// </summary>
    /// <returns></returns>
    public async Task<EmpTechGenericityResult<DetectModel>> QueryPhotoAsync()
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
            return await retryPolicy.ExecuteAsync(async token => await DoQueryPhotoAsync(), CancellationToken.None);
        }
        catch (Exception e)
        {
            var message = $"{this.PluginMetadata.Description}照片查询失败,,错误明细:{e}";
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
    private async Task<EmpTechGenericityResult<DetectModel>> DoQueryPhotoAsync()
    {
        var joArgs = new JObject
        {
            ["ACTION"] = "QUERY_STATE",
            ["USER"] = option.CurrentValue.LoginUserName,
            ["PASSWORD"] = option.CurrentValue.LoginPassWord
        };

        var joParams = new JObject
        {
            ["FILE_ID"] = _fileId
        };

        joArgs["DATA"] = joParams;
        var Args = new JObject
        {
            ["json"] = joArgs.ToString()
        };

        var strArgs = JsonConvert.SerializeObject(Args);

        var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
        using var content = new StringContent(strArgs, Encoding.UTF8, "application/json");

        using var response = await client.PostAsync(option.CurrentValue.QueryUrl, content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadAsStringAsync();
        Logger.LogDebug("{PluginDescription}照片查询返回结果：{strCheckResult}", this.PluginMetadata.Description,
            result);

        var joRet = (JObject)JsonConvert.DeserializeObject(result);
        if (joRet["RESULT"].ToString() == "0") //成功
        {
            var FILE_STATE = joRet["DATA"]["FILE_STATE"].ToString();
            switch (FILE_STATE)
            {
                case "-1":
                    var errorMsg = joRet["DATA"]["ERROR_MSG"].ToString();
                    return new EmpTechGenericityResult<DetectModel>(false, errorMsg, new DetectModel()
                    {
                        DetectType = DetectType.NG,
                    });
                case "0":
                    return new EmpTechGenericityResult<DetectModel>(false, "人工坐席繁忙", new DetectModel()
                    {
                        DetectType = DetectType.Detecting,
                    });
                case "9":
                    return new EmpTechGenericityResult<DetectModel>(true, "照片检测通过", new DetectModel()
                    {
                        DetectType = DetectType.OK,
                    });
                default:
                    // 未知状态码，需要重试
                    return new EmpTechGenericityResult<DetectModel>(false, $"检测中", new DetectModel()
                    {
                        DetectType = DetectType.Detecting
                    });
            }
        }

        return new EmpTechGenericityResult<DetectModel>(false, joRet["MSG"]?.ToString() ?? "",
            new DetectModel()
            {
                DetectType = DetectType.NG,
            });
    }

    private async Task<EmpTechGenericityResult<DetectModel>> UploadPhotoAsync(ValidateArgs args)
    {
        try
        {
            var joArgs = new JObject
            {
                ["ACTION"] = "UPLOAD",
                ["USER"] = option.CurrentValue.LoginUserName, //自助设备接入全国系统的账
                ["PASSWORD"] = option.CurrentValue.LoginPassWord //自助设备接口全国系统账号的密
            };

            var joParams = new JObject
            {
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
                ["json"] = joArgs.ToString()
            };
            var strArgs = JsonConvert.SerializeObject(Args);
            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            // 创建请求内容
            using var content = new StringContent(strArgs, Encoding.UTF8, "application/json");

            // 发送请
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
            var message = $"{this.PluginMetadata.Description}照片上传失败,,错误明细:{ex}";
            this.Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }
}
