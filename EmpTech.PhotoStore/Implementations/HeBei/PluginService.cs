using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.HeBei;

/// <summary>
/// 河北出入境照片上传插件
/// 旧版通过 CrjWsDllWrapper DLL 包装调用，新版改为直接 HTTP POST JSON 数组
/// 上传参数：JSON 数组 [{"sfzh":"...","zjzp":"..."}]，调用 PIYW 函数
/// 响应中不含 error 字段表示成功
/// </summary>
[PluginMetadata(
    name: "HBUploader",
    version: "1.21.0607.1",
    description: "河北出入境照片上传插件",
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
            var option = _option.CurrentValue;
            if (string.IsNullOrWhiteSpace(args?.IdCardNo))
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}缺少参数IdCardNo");
            if (string.IsNullOrWhiteSpace(args.PhotoPath))
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}缺少参数PhotoPath");

            var base64Photo = PluginConstants.ConvertImageToBase64(args.PhotoPath);

            // 构造 JSON 数组参数：[{"sfzh":"...","zjzp":"..."}]
            var jaParam = new JArray
            {
                new JObject
                {
                    ["sfzh"] = args.IdCardNo,
                    ["zjzp"] = base64Photo
                }
            };
            var strParam = jaParam.ToString(Newtonsoft.Json.Formatting.None);

            // 封装为调用参数：{"func":"PIYW","param":...}
            var joBody = new JObject
            {
                ["func"] = "PIYW",
                ["param"] = strParam,
                ["key"] = option.Key
            };

            Logger.LogInformation("{PluginDescription}照片上传，身份证号={IdCardNo}", this.PluginMetadata.Description, args.IdCardNo);

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var content = new StringContent(joBody.ToString(Newtonsoft.Json.Formatting.None),
                System.Text.Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(option.Url, content);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}照片上传返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            var joRet = JObject.Parse(responseStr);
            if (joRet.ContainsKey("error"))
            {
                var errMsg = joRet["error"]?.ToString() ?? "未知错误";
                var message = $"{this.PluginMetadata.Description}照片上传失败：{errMsg}";
                this.Logger.LogWarning(message);
                return new EmpTechResult(false, message);
            }

            Logger.LogInformation("{PluginDescription}照片上传成功", this.PluginMetadata.Description);
            return new EmpTechResult(true);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }
}
