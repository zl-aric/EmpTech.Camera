using System.Net.Http.Json;
using EmpTech.Core;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.QualityValidate.Plugins.HNHZ;

/// <summary>
/// 海南户政照片检测平台
/// 上传后立即返回检测结果，无需单独查询
/// </summary>
[PluginMetadata(
    name: PluginConstants.HNHZPlugin,
    version: "1.21.0113.1",
    description: "海南户政照片检测平台",
    photoTypes: ["ExitAndEntry", "ExitAndEntry_Blue", "IDCard"])]
public class PluginService : IPhotoQualityValidate
{
    private readonly IOptionsMonitor<PluginOption> _option;

    public PluginService(ILogger<PluginService> logger, IHttpClientFactory factory,
        IOptionsMonitor<PluginOption> option)
    {
        this.Logger = logger;
        this.HttpClientFactory = factory;
        this._option = option;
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

        var uploadResult = await UploadPhotoAsync(args);
        if (!uploadResult.Successed)
            return new EmpTechGenericityResult<DetectModel>(false, uploadResult.ErrorMessage);

        return ParseCheckResult(uploadResult.Data ?? "");
    }

    public Task<EmpTechResult> ForceThroughAsync()
    {
        return Task.FromResult(new EmpTechResult(false, "海南户政平台不支持强制通过"));
    }

    public Task<EmpTechResult> ConfirmAsync()
    {
        return Task.FromResult(new EmpTechResult(false, "海南户政平台不支持确认操作"));
    }

    /// <summary>
    /// 上传照片到海南户政质检平台并获取响应
    /// </summary>
    private async Task<EmpTechGenericityResult<string>> UploadPhotoAsync(ValidateArgs args)
    {
        try
        {
            // IDCard 使用 templateFile=3，其他使用 templateFile=2
            var templateFile = args.PhotoType == "IDCard" ? "3" : "2";

            var fileInfos = new JArray
            {
                new JObject
                {
                    ["base64"] = PluginConstants.ConvertImageToBase64(args.PhotoPath!),
                    ["name"] = args.DocumentNo + ".jpg"
                }
            };

            var requestObj = new JObject
            {
                ["user"] = _option.CurrentValue.UserName,
                ["passwd"] = _option.CurrentValue.Password,
                ["templateFile"] = templateFile,
                ["fileInfos"] = fileInfos
            };

            Logger.LogDebug("{PluginDescription}照片上传参数：idCardNo={idCardNo}, photoType={photoType}",
                PluginMetadata.Description, args.DocumentNo, args.PhotoType);

            var client = HttpClientFactory.CreateClient(PluginMetadata.Name);
            using var response = await client.PostAsJsonAsync(_option.CurrentValue.CheckUrl, requestObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogDebug("{PluginDescription}照片上传返回：{responseStr}", PluginMetadata.Description, responseStr);

            if (string.IsNullOrEmpty(responseStr))
                return new EmpTechGenericityResult<string>(false, "质检平台上传异常，未获取到响应");

            var responseObj = JObject.Parse(responseStr);
            if (responseObj["code"]?.ToString() != "200")
            {
                var desc = responseObj["desc"]?.ToString() ?? "未知错误";
                var message = $"质检平台上传异常，代码{responseObj["code"]}，内容：{desc}";
                Logger.LogWarning(message);
                return new EmpTechGenericityResult<string>(false, message);
            }

            return new EmpTechGenericityResult<string>(true, "", responseStr);
        }
        catch (Exception ex)
        {
            var message = $"{PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            Logger.LogError(message);
            return new EmpTechGenericityResult<string>(false, message);
        }
    }

    /// <summary>
    /// 解析上传接口返回的检测结果
    /// </summary>
    private EmpTechGenericityResult<DetectModel> ParseCheckResult(string responseStr)
    {
        try
        {
            var responseObj = JObject.Parse(responseStr);
            var detectResult = new DetectModel();

            var stateCode = responseObj["result"]?[0]?["stateCode"]?.ToString()?.ToLower();
            if (stateCode == "true")
            {
                detectResult.DetectType = DetectType.OK;
                return new EmpTechGenericityResult<DetectModel>(true, "照片检测合格", detectResult);
            }
            else
            {
                detectResult.DetectType = DetectType.NG;
                var info = responseObj["result"]?[0]?["info"]?.ToString() ?? "照片质量检测不合格";
                return new EmpTechGenericityResult<DetectModel>(true, info, detectResult);
            }
        }
        catch (Exception ex)
        {
            var message = $"{PluginMetadata.Description}解析检测结果异常：{ex}";
            Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }
}

