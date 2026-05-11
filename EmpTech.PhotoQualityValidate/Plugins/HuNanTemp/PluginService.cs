using System.Net.Http.Json;
using EmpTech.Core;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.QualityValidate.Plugins.HuNanTemp;

/// <summary>
/// 湖南Temp质检平台（上传接口同步返回质检结果，无需额外轮询查询）
/// </summary>
[PluginMetadata(
    name: PluginConstants.HuNanTempPlugin,
    version: "1.25.1230.1",
    description: "湖南Temp质检平台",
    photoTypes: ["ExitAndEntry", "ExitAndEntry_Blue", "ExitAndEntry_Reentry", "ExitAndEntry_Foreigner"])]
public class PluginService : IPhotoQualityValidate
{
    private readonly IOptionsMonitor<PluginOption> _option;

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
        var result = await UploadPhotoAsync(args);
        return result;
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
        try
        {
            var photoTypeMap = new Dictionary<string, string>
            {
                { "ExitAndEntry", "3" },
                { "ExitAndEntry_Blue", "3" },
                { "ExitAndEntry_Reentry", "3" },
                { "ExitAndEntry_Foreigner", "3" },
            };

            if (!photoTypeMap.TryGetValue(args.PhotoType, out var xplx))
                return new EmpTechGenericityResult<DetectModel>(false, $"不支持的照片类型：{args.PhotoType}");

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
            var dataObj = JObject.Parse(responseObj["data"]!.ToString());
            var rescode = dataObj["code"]?.ToString() ?? "";

            if (rescode != "1")
            {
                var resdesc = dataObj["message"]?.ToString() ?? "上传失败";
                var message = $"{PluginMetadata.Description}照片上传失败：{resdesc}";
                Logger.LogWarning(message);
                return new EmpTechGenericityResult<DetectModel>(false, message);
            }

            // 上传成功，解析同步返回的质检结果
            var infoObj = JObject.Parse(dataObj["info"]!.ToString());
            var detectResult = new DetectModel();

            if (infoObj["flag_code"]?.ToString() == "1")
            {
                detectResult.DetectType = DetectType.OK;
                detectResult.PhotoReceiveNumber = infoObj["xpbh"]?.ToString() ?? xpbh;
            }
            else
            {
                detectResult.DetectType = DetectType.NG;
            }

            return new EmpTechGenericityResult<DetectModel>(true, "", detectResult);
        }
        catch (Exception ex)
        {
            var message = $"{PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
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
}

