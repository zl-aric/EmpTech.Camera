using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.JXYCTP;

/// <summary>
/// 江西一窗通拍照片平台上传插件
/// 旧版通过 CSJPlatform.CSJ.ZPHJ(json) DLL 调用；新版改为直接 HTTP POST JSON
/// 上传参数包含 RXBD/SFHY/ZPXX 三段标准 JSON，加 Data（机构信息）、cjfs、ssckyw
/// 响应 IsSuccess=="1" 表示成功
/// </summary>
[PluginMetadata(
    name: "JXYCTPPhotoUploaderPlugin",
    version: "1.24.0927.1",
    description: "江西一窗通拍照片平台上传接口",
    functions: [PluginConstants.UploadPhotoFunc],
    photoTypes: ["ExitAndEntry", "ExitAndEntry_Foreigner", "IDCard", "DriverLicense", "CSJOrgPhoto"])]
public class PluginService : IPhotoStorePlugin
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
    public PluginMetadata PluginMetadata => IPhotoStorePlugin.GetMetadata<PluginService>();

    public async Task<EmpTechResult> InvokeAsync(string func, object args)
    {
        return func switch
        {
            PluginConstants.UploadPhotoFunc => await UploadPhotoAsync(args as UploadPhotoArgs),
            _ => throw new NotImplementedException($"{this.PluginMetadata.Description}不支持{func}"),
        };
    }

    public async Task<EmpTechResult> UploadPhotoAsync(UploadPhotoArgs? args)
    {
        try
        {
            var option = _option.CurrentValue;

            // 解析照片路径（逗号分隔4个）
            var imgArr = args!.PhotoPath?.Split(',');
            if (imgArr == null || imgArr.Length < 4)
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}照片数量不足，需提供4个路径（出入境,身份证,交管,母片）");

            // 解析上传类型（逗号分隔3个）
            var upTypeArr = args.PhotoUploadTypes?.Split(',');
            if (upTypeArr == null || upTypeArr.Length < 3)
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}上传类型不足，需提供3个（isHX,isHZ,isJG）");

            string isHX = upTypeArr[0];
            string isHZ = upTypeArr[1];
            string isJG = upTypeArr[2];

            // Base64 编码各照片
            var cropbase64_hx = Convert.ToBase64String(File.ReadAllBytes(imgArr[0]));
            var cropbase64_sfz = Convert.ToBase64String(File.ReadAllBytes(imgArr[1]));
            var cropbase64_jg = Convert.ToBase64String(File.ReadAllBytes(imgArr[2]));
            var origbase64 = Convert.ToBase64String(File.ReadAllBytes(imgArr[3]));

            // 身份证号（外国人用护照号）
            var sfzh = !string.IsNullOrEmpty(args.IdCardNo) ? args.IdCardNo : (args.PassportNumber ?? "");
            var sfzhName = !string.IsNullOrEmpty(args.IdCardName) ? args.IdCardName : "佚名";

            // 国家信息
            var gjdm = !string.IsNullOrEmpty(args.CountryCode) ? args.CountryCode : "CHN";
            var gjmc = !string.IsNullOrEmpty(args.CountryName) ? args.CountryName : "中国";

            // 证件类型代码
            var zjzl = args.IdCardBackImage switch
            {
                "inputhz" => "14",
                "inputga" => "21",
                _ => "10"
            };

            // 业务类型根据上传组合
            var bzlx = CalcBzlx(isHX, isHZ, isJG);
            var ywbllxdm = bzlx switch
            {
                1 or 4 or 5 or 7 => "10",
                2 or 6 or 8 => "20",
                3 => "30",
                _ => "10"
            };

            var sendtime = args.SendTime ?? DateTime.Now;
            var yxsj = sendtime.AddDays(1798).ToString("yyyy-MM-dd");

            // 构造 Data（机构信息）
            var dataObj = new JObject
            {
                ["jgdmmc"] = option.JgdmMc,
                ["zdbs"] = option.Zdbs,
                ["xm"] = option.Name,
                ["gmsfhm"] = option.GmsfhM,
                ["requestId"] = option.RequestId,
                ["appName"] = option.AppName,
                ["jgdm"] = option.Jgdm,
                ["xzqxdm"] = option.Xzqxdm,
                ["xzqxmc"] = option.Xzqxmc,
                ["sbxh"] = option.Cjsbxh,
                ["sbdwbh"] = option.Sbdwbh,
                ["cjrjbbh"] = option.Cjrjbbh,
                ["sbdwdz"] = option.Cjddz,
                ["cjfs"] = option.Cjfs,
                ["sbdwmc"] = option.Cjsbmc,
                ["ssckyw"] = option.Ssckyw,
                ["sfzhm"] = sfzh,
                ["name"] = sfzhName
            };

            // 构造 RXBD（人像比对）
            var rxbd = new JObject
            {
                ["rxbdbz"] = "",
                ["rxbdjgbsdm"] = "1",
                ["rxbdrq"] = DateTime.Now.ToString("yyyyMMdd"),
                ["sdbdfz"] = "",
                ["sjrxbdz"] = ""
            };

            // 构造 SFHY（身份核验）
            var sfhy = new JObject
            {
                ["sfhybs"] = "K",
                ["sfhyjgbsdm"] = "T",
                ["sfhylbdm"] = "21",
                ["sfhyrq"] = DateTime.Now.ToString("yyyyMMdd"),
                ["sfyzxxbz"] = ""
            };

            // 构造 ZPXX（照片信息）
            var bzlxMc = GetBzlxMc(bzlx);
            var zpxx = new JObject
            {
                ["bz1"] = "",
                ["bz2"] = "",
                ["bz3"] = "",
                ["cjmpBase64"] = origbase64,
                ["cjsj"] = sendtime.ToString("yyyyMMddHHmmss"),
                ["crjxpBase64"] = cropbase64_hx,
                ["gjdm"] = gjdm,
                ["gjmc"] = gjmc,
                ["jszxpBase64"] = cropbase64_jg,
                ["pzblzjlbdm"] = bzlx.ToString(),
                ["pzblzjlbmc"] = bzlxMc,
                ["qtxpBase64"] = "",
                ["qtxplb"] = "",
                ["qtxplbmc"] = "",
                ["sfzxpBase64"] = cropbase64_sfz,
                ["xpgs"] = "jpg",
                ["xpyxq"] = yxsj,
                ["yt"] = bzlxMc,
                ["zjhm"] = sfzh,
                ["zjxm"] = sfzhName,
                ["zjzl"] = zjzl,
                ["zply"] = "1",
                ["ywbllxdm"] = ywbllxdm,
                ["ywbllxmc"] = GetYwbllxmc(ywbllxdm),
                ["cjzpsfrgqztg"] = "0",
                ["mpsfrgqztg"] = "0"
            };

            var requestObj = new JObject
            {
                ["RXBD"] = rxbd.ToString(Formatting.None),
                ["SFHY"] = sfhy.ToString(Formatting.None),
                ["ZPXX"] = zpxx.ToString(Formatting.None),
                ["Data"] = dataObj,
                ["cjfs"] = option.Cjfs,
                ["ssckyw"] = option.Ssckyw
            };

            var requestStr = requestObj.ToString(Formatting.None);
            Logger.LogInformation("{PluginDescription}上传请求（截断）：{requestStr}",
                this.PluginMetadata.Description,
                requestStr.Length > 512 ? requestStr[..512] + "..." : requestStr);

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var content = new StringContent(requestStr, System.Text.Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(option.Url, content);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}上传返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            if (string.IsNullOrEmpty(responseStr))
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}接口未响应");

            var jo = JObject.Parse(responseStr);
            if (jo["IsSuccess"]?.ToString() == "1")
            {
                Logger.LogInformation("{PluginDescription}上传成功", this.PluginMetadata.Description);
                return new EmpTechResult(true, "一窗通拍照片库提交成功");
            }

            var errMsg = jo["Msg"]?.ToString() ?? "未知错误";
            Logger.LogWarning("{PluginDescription}上传失败：{errMsg}", this.PluginMetadata.Description, errMsg);
            return new EmpTechResult(false, $"{this.PluginMetadata.Description}上传失败：{errMsg}");
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    /// <summary>
    /// 根据 isHX/isHZ/isJG 组合计算 bzlx 编号（对应旧版 BZLB）
    /// </summary>
    private static int CalcBzlx(string isHX, string isHZ, string isJG)
    {
        bool hx = isHX == "1", hz = isHZ == "1", jg = isJG == "1";
        if (hx && !hz && !jg) return 1;
        if (!hx && hz && !jg) return 2;
        if (!hx && !hz && jg) return 3;
        if (hx && hz && !jg) return 4;
        if (hx && !hz && jg) return 5;
        if (!hx && hz && jg) return 6;
        if (hx && hz && jg) return 7;
        return 9;
    }

    private static string GetBzlxMc(int bzlx) => bzlx switch
    {
        1 => "出入境",
        2 => "户政",
        3 => "交管",
        4 => "出入境+户政",
        5 => "出入境+交管",
        6 => "户政+交管",
        7 => "出入境+户政+交管",
        _ => "其它"
    };

    private static string GetYwbllxmc(string code) => code switch
    {
        "10" => "出入境业务",
        "20" => "户籍业务",
        "30" => "交管业务",
        _ => "其它业务"
    };
}
