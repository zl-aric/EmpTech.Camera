using System.Net.Http.Headers;
using System.Text;
using System.Web;
using System.Xml;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.PhotoStore.Implementations.JC;

/// <summary>
/// 金诚上传插件
/// POST form-urlencoded，返回 XML，解析 //fhjg 和 //fhms
/// </summary>
[PluginMetadata(
    name: "JCUploader",
    version: "1.21.0601.1",
    description: "金诚上传插件",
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
            var option = this._option.CurrentValue;

            var base64Photo = PluginConstants.ConvertImageToBase64(args!.PhotoPath);
            // URL 编码 Base64 字符串（对应旧代码 Util.UrlEncode）
            var urlEncodedPhoto = Uri.EscapeDataString(base64Photo);

            // form body
            var formBody = new StringBuilder();
            formBody.Append($"appKey={Uri.EscapeDataString(option.AppKey)}");
            formBody.Append("&method=processEdzzpSave");
            formBody.Append("&v=1.0");
            formBody.Append($"&ckyhdlm={Uri.EscapeDataString(option.LoginName)}");
            formBody.Append($"&gmsfhm={Uri.EscapeDataString(args.IdCardNo)}");
            formBody.Append($"&base64zp={urlEncodedPhoto}");

            Logger.LogInformation("{PluginDescription}开始上传，IdCardNo={id}", this.PluginMetadata.Description, args.IdCardNo);

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            client.Timeout = TimeSpan.FromSeconds(60);

            var content = new StringContent(formBody.ToString(), Encoding.UTF8, "application/x-www-form-urlencoded");
            using var response = await client.PostAsync(option.Url, content);
            response.EnsureSuccessStatusCode();
            var ret = await response.Content.ReadAsStringAsync();

            Logger.LogInformation("{PluginDescription}返回结果：{ret}", this.PluginMetadata.Description, ret);

            if (string.IsNullOrEmpty(ret))
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}照片上传接口无返回，请检查网络连接");

            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(ret);

            var fhjg = xmlDoc.SelectSingleNode("//fhjg")?.InnerText ?? "";
            var fhms = xmlDoc.SelectSingleNode("//fhms")?.InnerText ?? "";

            if (fhjg == "1")
                return new EmpTechResult(true, "照片上传接口调用成功");

            var message = $"{this.PluginMetadata.Description}照片上传接口失败：{fhms}";
            this.Logger.LogWarning(message);
            return new EmpTechResult(false, message);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}接口上传异常，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, $"{this.PluginMetadata.Description}接口上传异常，请重试或者联系窗口工作人员");
        }
    }
}
