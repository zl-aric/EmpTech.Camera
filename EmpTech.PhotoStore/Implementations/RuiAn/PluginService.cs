using System.Text;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.RuiAn;

/// <summary>
/// 瑞安照片上传插件
/// JSON POST，含 bizType 照片类型映射
/// 出入境类 → "0"，身份证 → "1"，驾驶证 → "2"
/// </summary>
[PluginMetadata(
    name: "RuiAnPhotoUploader",
    version: "1.22.1012.1",
    description: "瑞安照片上传插件",
    functions: [PluginConstants.UploadPhotoFunc],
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
            Logger.LogInformation("{PluginDescription}开始上传，idCard={id}", this.PluginMetadata.Description, args!.IdCardNo);

            var option = this._option.CurrentValue;
            var base64Photo = PluginConstants.ConvertImageToBase64(args.PhotoPath);

            var inParam = new JObject
            {
                ["deviceNo"] = option.DeviceNo,
                ["deviceType"] = option.DeviceType,
                ["dwbh"] = option.Dwbh,
                ["idCardNo"] = args.IdCardNo,
                ["photo"] = args.PhotoPath,
                ["img"] = "",
                ["name"] = args.Name ?? "",
                ["photoCode"] = args.SerialNumber,
                ["prompt"] = "",
                ["bizType"] = TransPhotoType(args.PhotoType)
            };

            var inStr = JsonConvert.SerializeObject(inParam);

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            client.Timeout = TimeSpan.FromSeconds(60);

            var content = new StringContent(inStr, Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(option.Url, content);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();

            Logger.LogInformation("{PluginDescription}接口返回：{ret}", this.PluginMetadata.Description, result);

            var outParam = (JObject)JsonConvert.DeserializeObject(result)!;
            var code = outParam["code"]?.Value<int>() ?? 0;
            var success = outParam["success"]?.Value<bool>() ?? false;

            if (code == 200 && success)
                return new EmpTechGenericityResult<object>(true, "", outParam["data"]);

            var msg = outParam["msg"]?.ToString() ?? "上传失败";
            var message = $"{this.PluginMetadata.Description}{msg}";
            this.Logger.LogWarning(message);
            return new EmpTechResult(false, message);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    /// <summary>
    /// 照片类型映射：出入境 → "0"，身份证 → "1"，驾驶证 → "2"
    /// </summary>
    private static string TransPhotoType(string photoType)
    {
        return photoType switch
        {
            "ExitAndEntry" or "ExitAndEntry_Blue" or "ExitAndEntry_Reentry" or "ExitAndEntry_Foreigner" => "0",
            "IDCard" => "1",
            "DriverLicense" => "2",
            _ => ""
        };
    }
}
