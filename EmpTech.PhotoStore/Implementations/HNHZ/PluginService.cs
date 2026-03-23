using System.Net.Http.Json;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.HNHZ;

/// <summary>
/// 海南户政照片检测平台
/// 上传后将响应结果缓存，查询时从缓存中读取检测结果
/// </summary>
[PluginMetadata(
    name: "HNHZPlugin",
    version: "1.21.0113.1",
    description: "海南户政照片检测平台",
    functions: [PluginConstants.UploadPhotoFunc, PluginConstants.QueryPhotoFunc],
    photoTypes: ["ExitAndEntry", "ExitAndEntry_Blue", "IDCard"])]
public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;

    /// <summary>
    /// 上传后缓存的接口响应（用于后续查询）
    /// </summary>
    private string _lastCheckResult = "";

    public PluginService(ILogger<PluginService> logger, IHttpClientFactory factory,
        IOptionsMonitor<PluginOption> option)
    {
        this.Logger = logger;
        this.HttpClientFactory = factory;
        this._option = option;
    }

    public IHttpClientFactory HttpClientFactory { get; init; }
    public ILogger Logger { get; init; }
    public PluginMetadata PluginMetadata => IPhotoStorePlugin.GetMetadata<PluginService>();

    public async Task<EmpTechResult> InvokeAsync(string func, object args)
    {
        return func switch
        {
            PluginConstants.UploadPhotoFunc => await UploadPhotoAsync(args as UploadPhotoArgs),
            PluginConstants.QueryPhotoFunc => await Task.FromResult(QueryPhoto()),
            _ => throw new NotImplementedException($"{this.PluginMetadata.Description}不支持{func}"),
        };
    }

    public async Task<EmpTechResult> UploadPhotoAsync(UploadPhotoArgs? args)
    {
        _lastCheckResult = "";
        try
        {
            // IDCard 使用 templateFile=3，其他使用 templateFile=2
            var templateFile = args!.PhotoType == "IDCard" ? "3" : "2";

            var fileInfos = new JArray
            {
                new JObject
                {
                    ["base64"] = PluginConstants.ConvertImageToBase64(args.PhotoPath),
                    ["name"] = args.IdCardNo + ".jpg"
                }
            };

            var requestObj = new JObject
            {
                ["user"] = this._option.CurrentValue.UserName,
                ["passwd"] = this._option.CurrentValue.Password,
                ["templateFile"] = templateFile,
                ["fileInfos"] = fileInfos
            };

            Logger.LogDebug("{PluginDescription}照片上传参数：idCardNo={idCardNo}, photoType={photoType}",
                this.PluginMetadata.Description, args.IdCardNo, args.PhotoType);

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var response = await client.PostAsJsonAsync(this._option.CurrentValue.CheckUrl, requestObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogDebug("{PluginDescription}照片上传返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            if (string.IsNullOrEmpty(responseStr))
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}质检平台上传异常，未获取到响应");

            var responseObj = JObject.Parse(responseStr);
            if (responseObj["code"]?.ToString() != "200")
            {
                var desc = responseObj["desc"]?.ToString() ?? "未知错误";
                var message = $"{this.PluginMetadata.Description}质检平台上传异常，代码{responseObj["code"]}，内容：{desc}";
                this.Logger.LogWarning(message);
                return new EmpTechResult(false, message);
            }

            _lastCheckResult = responseStr;
            return new EmpTechResult(true);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    /// <summary>
    /// 查询质检结果（从上传时缓存的响应中解析）
    /// </summary>
    public EmpTechResult QueryPhoto()
    {
        try
        {
            if (string.IsNullOrEmpty(_lastCheckResult))
                return new EmpTechResult(false, "未查询到照片检测结果，请先上传照片");

            var responseObj = JObject.Parse(_lastCheckResult);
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
                detectResult.Message = responseObj["result"]?[0]?["info"]?.ToString() ?? "照片质量检测不合格";
                return new EmpTechGenericityResult<DetectModel>(true, detectResult.Message, detectResult);
            }
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}查询检测结果异常：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }
}
