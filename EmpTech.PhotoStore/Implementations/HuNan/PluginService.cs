using System.Net.Http.Json;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.HuNan;

/// <summary>
/// 湖南新质检平台
/// </summary>
[PluginMetadata(
    name: "HuNanPlugin",
    version: "1.25.1230.1",
    description: "湖南新质检平台",
    functions: [PluginConstants.UploadPhotoFunc, PluginConstants.QueryPhotoFunc],
    photoTypes: ["ExitAndEntry", "ExitAndEntry_Blue", "ExitAndEntry_Reentry", "ExitAndEntry_Foreigner"])]
public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;

    /// <summary>
    /// 上传后的照片编号，用于后续查询
    /// </summary>
    private string _xpbh = "";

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
            PluginConstants.QueryPhotoFunc => await QueryPhotoAsync(args as QueryPhotoArgs),
            _ => throw new NotImplementedException($"{this.PluginMetadata.Description}不支持{func}"),
        };
    }

    public async Task<EmpTechResult> UploadPhotoAsync(UploadPhotoArgs? args)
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

            if (!photoTypeMap.TryGetValue(args!.PhotoType, out var xplx))
                return new EmpTechResult(false, $"不支持的照片类型：{args.PhotoType}");

            if (xplx == "0")
                return new EmpTechResult(false, "不支持的照片类型");

            var xpbh = GenerateXpbh(this._option.CurrentValue.Ip);
            var xp = PluginConstants.ConvertImageToBase64(args.PhotoPath);
            var scrq = DateTime.Now.ToString("yyyyMMddHHmmss");

            // 母片优先使用 PhotoMPPath，其次使用原始照片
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
            var rescode = responseObj["rescode"]?.ToString() ?? "";

            if (rescode != "90")
            {
                var resdesc = GetUploadErrorDesc(rescode);
                var message = $"{this.PluginMetadata.Description}照片上传失败：{resdesc}（错误码：{rescode}）";
                this.Logger.LogWarning(message);
                return new EmpTechResult(false, message);
            }

            _xpbh = xpbh;
            return new EmpTechResult(true);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    public async Task<EmpTechResult> QueryPhotoAsync(QueryPhotoArgs? args)
    {
        try
        {
            var queryObj = new JObject
            {
                ["xpbh"] = _xpbh,
                ["license"] = this._option.CurrentValue.LicenseId
            };

            Logger.LogInformation("{PluginDescription}照片查询参数：{queryObj}", this.PluginMetadata.Description,
                queryObj.ToString());

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var response = await client.PostAsJsonAsync(this._option.CurrentValue.QueryUrl, queryObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}照片查询返回：{responseStr}", this.PluginMetadata.Description,
                responseStr);

            var responseObj = JObject.Parse(responseStr);
            var querycode = responseObj["rescode"]?.ToString() ?? "";

            var detectResult = new DetectModel();

            switch (querycode)
            {
                case "3000":
                    // 检测成功
                    detectResult.DetectType = DetectType.OK;
                    detectResult.UsePltCode = false;
                    detectResult.PhotoReceiveNumber = _xpbh;
                    return new EmpTechGenericityResult<DetectModel>(true, "", detectResult);

                case "3005":
                    // 检测中
                    detectResult.DetectType = DetectType.Detecting;
                    return new EmpTechGenericityResult<DetectModel>(true, "", detectResult);

                case "3090":
                    // 不合格（有详细描述）
                    detectResult.DetectType = DetectType.NG;
                    detectResult.Message = responseObj["resmsg"]?.ToString() ?? "照片质检不合格";
                    return new EmpTechGenericityResult<DetectModel>(false, "", detectResult);

                case "3001":
                    detectResult.DetectType = DetectType.NG;
                    detectResult.Message = "请求参数为空";
                    return new EmpTechGenericityResult<DetectModel>(false, "", detectResult);

                case "3002":
                    detectResult.DetectType = DetectType.NG;
                    detectResult.Message = "请求参数[相片编号]为空";
                    return new EmpTechGenericityResult<DetectModel>(false, detectResult.Message, detectResult);

                case "3004":
                    detectResult.DetectType = DetectType.NG;
                    detectResult.Message = "未查询到相片检测记录";
                    return new EmpTechGenericityResult<DetectModel>(false, detectResult.Message, detectResult);

                default:
                    var message = $"{this.PluginMetadata.Description}照片检测失败，错误代码：{querycode}";
                    this.Logger.LogWarning(message);
                    return new EmpTechResult(false, message);
            }
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片查询失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    /// <summary>
    /// 生成照片编号（基于设备IP + GUID）
    /// </summary>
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

    /// <summary>
    /// 获取上传接口错误描述
    /// </summary>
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
