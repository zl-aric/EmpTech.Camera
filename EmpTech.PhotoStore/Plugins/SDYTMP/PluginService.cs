using System.Net.Http.Json;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Plugins.SDYTMP;

/// <summary>
/// 山东一体化母片上传
/// 请求体为嵌套 JSON 结构：ssdm / ywblxx / blrxx / cjzdbm / mpxx / zpxx
/// 照片类型映射：户10，交20，出入境=30
/// </summary>
[PluginMetadata(
    name: PluginConstants.SDYTMPPlugin,
    version: "1.0.0.1",
    description: "山东一体化母片上传",
    photoTypes: [])]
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

    public async Task<EmpTechResult> UploadAsync(UploadArgs args)
    {
        return await UploadPhotoAsync(args);
    }

    public async Task<EmpTechResult> UploadPhotoAsync(UploadArgs? args)
    {
        try
        {
            var option = this._option.CurrentValue;
            var now = DateTime.Now.ToString("yyyyMMddHHmmss");
            var cropTypeCode = GetZPLX(int.Parse(args!.Extends["CropType"]));

            // 母片（mp）：优先使用 MPPath，否则使用 PhotoPath
            var mpBase64 = (!string.IsNullOrEmpty(args.MasterPhotoPath) && File.Exists(args.MasterPhotoPath))
                ? PluginConstants.ConvertImageToBase64(args.MasterPhotoPath)
                : PluginConstants.ConvertImageToBase64(args.PhotoPath);

            // 裁剪照（cropbase64）
            var cropBase64 = (!string.IsNullOrEmpty(args.PhotoPath) && File.Exists(args.PhotoPath))
                ? PluginConstants.ConvertImageToBase64(args.PhotoPath)
                : "";

            var ywblxx = new JObject { ["ywbldmc"] = option.YWBLDMC };

            var blrxx = new JObject
            {
                ["blrxm"] = args.IdCardName ?? "",
                ["blrzjlxdm"] = "10", // 居民身份
                ["blrzjhm"] = args!.DocumentNo
            };

            var mpxx = new JObject
            {
                ["zplxdm"] = "00",
                ["zpsj"] = mpBase64,
                ["pssj"] = now,
                ["sfrgqztg"] = "0"
            };

            var zpxx = new JArray();
            if (!string.IsNullOrEmpty(cropBase64))
            {
                zpxx.Add(new JObject
                {
                    ["zplxdm"] = cropTypeCode,
                    ["zpsj"] = cropBase64,
                    ["pssj"] = now,
                    ["sfrgqztg"] = "0"
                });
            }

            var requestObj = new JObject
            {
                ["ssdm"] = option.SSDM,
                ["ywblxx"] = ywblxx,
                ["blrxx"] = blrxx,
                ["cjzdbm"] = option.CJZDBM,
                ["mpxx"] = mpxx,
                ["zpxx"] = zpxx
            };

            Logger.LogDebug("{PluginDescription}照片上传参数：idCardNo={idCardNo}, cropType={ct}",
                this.PluginMetadata.Description, args!.DocumentNo, args.Extends["CropType"]);

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var response = await client.PostAsJsonAsync(option.Url, requestObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogDebug("{PluginDescription}照片上传返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            if (string.IsNullOrEmpty(responseStr))
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}上传失败，未收到接口响应");

            var responseObj = JObject.Parse(responseStr);
            if (responseObj["code"]?.ToString() == "0")
            {
                return new EmpTechResult(true, "上传成功");
            }
            else
            {
                var msg = responseObj["message"]?.ToString() ?? "上传失败";
                var message = $"{this.PluginMetadata.Description}照片上传失败：{msg}";
                this.Logger.LogWarning(message);
                return new EmpTechResult(false, message);
            }
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    /// <summary>
    /// 照片类型映射：1=户政(10), 2=出入境(30), 3=交管(20)
    /// </summary>
    private static string GetZPLX(int cropType) => cropType switch
    {
        1 => "10", // 户政
        2 => "30", // 出入境
        3 => "20", // 交管
        _ => "99"
    };
}
