using System.Net.Http.Json;
using EmpTech.Core;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using Polly;
using Polly.Retry;

namespace EmpTech.QualityValidate.Plugins.HuNan;

/// <summary>
/// 湖南新质检平台
/// </summary>
[PluginMetadata(
    name: PluginConstants.HuNanPlugin,
    version: "1.25.1230.1",
    description: "湖南新质检平台",
    photoTypes: ["ExitAndEntry", "ExitAndEntry_Blue", "ExitAndEntry_Reentry", "ExitAndEntry_Foreigner"])]
public class PluginService : IPhotoQualityValidate
{
    private readonly IOptionsMonitor<PluginOption> _option;
    private string _xpbh = "";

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
        _xpbh = "";
        try
        {
            var photoTypeMap = new Dictionary<string, string>
            {
                { "ExitAndEntry", "3" },
                { "ExitAndEntry_Blue", "3" },
                { "ExitAndEntry_Reentry", "3" },
                { "ExitAndEntry_Foreigner", "3" },
                { "IDCard", "0" }
            };

            if (!photoTypeMap.TryGetValue(args.PhotoType, out var xplx))
                return new EmpTechGenericityResult<DetectModel>(false, $"不支持的照片类型：{args.PhotoType}");

            if (xplx == "0")
                return new EmpTechGenericityResult<DetectModel>(false, "不支持的照片类型");

            var xpbh = GenerateXpbh(_option.CurrentValue.Ip);
            var xp = PluginConstants.ConvertImageToBase64(args.PhotoPath);
            var scrq = DateTime.Now.ToString("yyyyMMddHHmmss");

            string mp;
            if (!string.IsNullOrEmpty(args.OrigPhotoPath) && File.Exists(args.OrigPhotoPath))
            {
                mp = PluginConstants.ConvertImageToBase64(args.OrigPhotoPath);
            }
            else
            {
                mp = PluginConstants.ConvertImageToBase64(args.PhotoPath);
            }

            var requestObj = new JObject
            {
                ["xpbh"] = xpbh,
                ["sfzh"] = args.DocumentNo,
                ["xm"] = args.IdCardName ?? "",
                ["xp"] = xp,
                ["yXp"] = mp,
                ["scrq"] = scrq,
                ["deptId"] = _option.CurrentValue.DeptId,
                ["xplx"] = xplx,
                ["licenseId"] = _option.CurrentValue.LicenseId,
                ["bz"] = "",
                ["code"] = xpbh
            };

            Logger.LogDebug("{PluginDescription}照片上传参数：xpbh={xpbh}", PluginMetadata.Description, xpbh);

            var client = HttpClientFactory.CreateClient(PluginMetadata.Name);
            using var response = await client.PostAsJsonAsync(_option.CurrentValue.UploadUrl, requestObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogDebug("{PluginDescription}照片上传返回：{responseStr}", PluginMetadata.Description, responseStr);

            var responseObj = JObject.Parse(responseStr);
            var rescode = responseObj["rescode"]?.ToString() ?? "";

            if (rescode != "90")
            {
                var resdesc = GetUploadErrorDesc(rescode);
                var message = $"{PluginMetadata.Description}照片上传失败：{resdesc}（错误码：{rescode}）";
                Logger.LogWarning(message);
                return new EmpTechGenericityResult<DetectModel>(false, message);
            }

            _xpbh = xpbh;
            return new EmpTechGenericityResult<DetectModel>(true);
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
            var message = $"{PluginMetadata.Description}照片查询失败，错误明细：{e}";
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
        var queryObj = new JObject
        {
            ["xpbh"] = _xpbh,
            ["license"] = _option.CurrentValue.LicenseId
        };

        Logger.LogDebug("{PluginDescription}照片查询参数：{queryObj}", PluginMetadata.Description, queryObj.ToString());

        var client = HttpClientFactory.CreateClient(PluginMetadata.Name);
        using var response = await client.PostAsJsonAsync(_option.CurrentValue.QueryUrl, queryObj);
        response.EnsureSuccessStatusCode();
        var responseStr = await response.Content.ReadAsStringAsync();
        Logger.LogDebug("{PluginDescription}照片查询返回：{responseStr}", PluginMetadata.Description, responseStr);

        var responseObj = JObject.Parse(responseStr);
        var querycode = responseObj["rescode"]?.ToString() ?? "";
        var detectResult = new DetectModel();

        switch (querycode)
        {
            case "3000":
                detectResult.DetectType = DetectType.OK;
                detectResult.UsePltCode = false;
                detectResult.PhotoReceiveNumber = _xpbh;
                return new EmpTechGenericityResult<DetectModel>(true, "", detectResult);

            case "3005":
                detectResult.DetectType = DetectType.Detecting;
                return new EmpTechGenericityResult<DetectModel>(false, "检测中", detectResult);

            case "3090":
                detectResult.DetectType = DetectType.NG;
                return new EmpTechGenericityResult<DetectModel>(false, responseObj["resmsg"]?.ToString() ?? "照片质检不合格", detectResult);

            case "3001":
                detectResult.DetectType = DetectType.NG;
                return new EmpTechGenericityResult<DetectModel>(false, "请求参数为空", detectResult);

            case "3002":
                detectResult.DetectType = DetectType.NG;
                return new EmpTechGenericityResult<DetectModel>(false, "请求参数[相片编号]为空", detectResult);

            case "3004":
                detectResult.DetectType = DetectType.NG;
                return new EmpTechGenericityResult<DetectModel>(false, "未查询到相片检测记录", detectResult);

            default:
                var message = $"{PluginMetadata.Description}照片检测失败，错误代码：{querycode}";
                Logger.LogWarning(message);
                detectResult.DetectType = DetectType.NG;
                return new EmpTechGenericityResult<DetectModel>(false, message, detectResult);
        }
    }

    private static string GenerateXpbh(string ip)
    {
        var ipPart = ip.Replace(".", "");
        long i = 1;
        foreach (var b in Guid.NewGuid().ToByteArray())
        {
            i *= b + 1;
        }
        var guidStr = string.Format("{0:x}", i - DateTime.Now.Ticks);
        ipPart = ipPart.PadRight(32 - guidStr.Length, '0');
        return ipPart + guidStr;
    }

    private static string GetUploadErrorDesc(string rescode) => rescode switch
    {
        "2001" => "请求参数为空",
        "2002" => "请求参数[相片编号]为空",
        "2003" => "请求参数[相片编号]长度错误",
        "2004" => "请求参数[制证相片]为空",
        "2005" => "请求参数[公民身份号码]为空",
        "2006" => "请求参数[公民身份号码]无效",
        "2007" => "请求参数[部门ID]为空",
        "2008" => "参数的授权文件为空",
        "2010" => "请求参数[上传时间]为空",
        "2011" => "参数的相片条码为空",
        "1008" => "请求参数[授权文件ID号]为空",
        "2012" => "请求参数[相片类型]为空",
        "2014" => "请求参数[母片]为空",
        _ => $"未知的错误代码：{rescode}"
    };
}

