using System.Net.Http.Json;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.HuNanTemp;

/// <summary>
/// 湖南Temp质检平台（上传接口同步返回质检结果，无需额外轮询查询）
/// </summary>
[PluginMetadata(
    name: "HuNanTempPlugin",
    version: "1.25.1230.1",
    description: "湖南Temp质检平台",
    functions: [PluginConstants.UploadPhotoFunc, PluginConstants.QueryPhotoFunc],
    photoTypes: ["ExitAndEntry", "ExitAndEntry_Blue", "ExitAndEntry_Reentry", "ExitAndEntry_Foreigner"])]
public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;

    /// <summary>
    /// 上传后的质检结果（同步返回，存储供 Query 使用）
    /// </summary>
    private DetectModel? _lastDetectResult;

    /// <param name="logger"></param>
    /// <param name="factory"></param>
    /// <param name="option"></param>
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
            PluginConstants.QueryPhotoFunc => await QueryPhoto(),
            _ => throw new NotImplementedException($"{this.PluginMetadata.Description}不支持{func}"),
        };
    }

    public async Task<EmpTechResult> UploadPhotoAsync(UploadPhotoArgs? args)
    {
        _lastDetectResult = null;
        try
        {
            var photoTypeMap = new Dictionary<string, string>
            {
                { "ExitAndEntry", "3" },
                { "ExitAndEntry_Blue", "3" },
                { "ExitAndEntry_Reentry", "3" },
                { "ExitAndEntry_Foreigner", "3" },
            };

            if (!photoTypeMap.TryGetValue(args!.PhotoType, out var xplx))
                return new EmpTechResult(false, $"不支持的照片类型：{args.PhotoType}");

            var xpbh = GenerateXpbh(this._option.CurrentValue.Ip);
            var xp = PluginConstants.ConvertImageToBase64(args.PhotoPath);
            var scrq = DateTime.Now.ToString("yyyyMMddHHmmss");

            string mp;
            if (!string.IsNullOrEmpty(args.PhotoMPPath) && File.Exists(args.PhotoMPPath))
            {
                Logger.LogInformation("{PluginDescription}使用母片替代原图", this.PluginMetadata.Description);
                mp = PluginConstants.ConvertImageToBase64(args.PhotoMPPath);
            }
            else
            {
                mp = PluginConstants.ConvertImageToBase64(args.OrigPhotoPath);
            }

            var requestObj = new JObject
            {
                ["xpbh"] = xpbh,
                ["sfzh"] = args.IdCardNo,
                ["xm"] = args.IdCardName ?? "",
                ["xp"] = xp,
                ["yXp"] = mp,
                ["scrq"] = scrq,
                ["deptId"] = this._option.CurrentValue.DeptId,
                ["xplx"] = xplx,
                ["licenseId"] = this._option.CurrentValue.LicenseId,
                ["bz"] = "",
                ["code"] = xpbh
            };

            Logger.LogInformation("{PluginDescription}照片上传参数：xpbh={xpbh}", this.PluginMetadata.Description, xpbh);

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var response = await client.PostAsJsonAsync(this._option.CurrentValue.UploadUrl, requestObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}照片上传返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            var responseObj = JObject.Parse(responseStr);
            var dataObj = JObject.Parse(responseObj["data"]!.ToString());
            var rescode = dataObj["code"]?.ToString() ?? "";

            if (rescode != "1")
            {
                var resdesc = dataObj["message"]?.ToString() ?? "上传失败";
                var message = $"{this.PluginMetadata.Description}照片上传失败：{resdesc}";
                this.Logger.LogWarning(message);
                return new EmpTechResult(false, message);
            }

            // 上传成功，解析同步返回的质检结果
            var infoObj = JObject.Parse(dataObj["info"]!.ToString());
            var detectResult = new DetectModel();

            if (infoObj["flag_code"]?.ToString() == "1")
            {
                // 质检通过
                detectResult.DetectType = DetectType.OK;
                detectResult.PhotoReceiveNumber = infoObj["xpbh"]?.ToString() ?? xpbh;
            }
            else
            {
                // 质检不通过
                detectResult.DetectType = DetectType.NG;
                detectResult.Message = infoObj["ac_info"]?.ToString() ?? "质检不通过";
            }

            _lastDetectResult = detectResult;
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
    /// 查询质检结果（直接返回上传时同步缓存的结果）
    /// </summary>
    public Task<EmpTechResult> QueryPhoto()
    {
        if (_lastDetectResult is null)
            return Task.FromResult<EmpTechResult>(new EmpTechResult(false, "未查询到照片检测结果，请先上传照片"));

        var isSuccess = _lastDetectResult.DetectType == DetectType.OK;
        return Task.FromResult<EmpTechResult>(
            new EmpTechGenericityResult<DetectModel>(isSuccess, _lastDetectResult.Message, _lastDetectResult));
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
}
