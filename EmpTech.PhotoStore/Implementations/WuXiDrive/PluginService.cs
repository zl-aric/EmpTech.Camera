using System.Text;
using System.Xml.Linq;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.PhotoStore.Implementations.WuXiDrive;

/// <summary>
/// 无锡驾驶证上传插件
/// 通过 SOAP 调用 PhotoTransferWebService.writeimage 方法
/// XML 消息体使用 GBK 编码，URL Header 格式：PCName|PCIP|PCMAC|IdCardNo|LoginName|AppKey
/// 响应：返回 "WriteSuccessed" 表示成功
/// </summary>
[PluginMetadata(
    name: "WuXiAiFeiXunUploader",
    version: "1.22.0118.1",
    description: "无锡驾驶证上传插件",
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

            var photoBase64 = PluginConstants.ConvertImageToBase64(args!.PhotoPath);
            var dateStr = DateTime.Now.ToString("yyyyMMddHHmmss");

            // URL Header：PCName|PCIP|PCMAC|IdCardNo|LoginName|AppKey
            var urlHeadStr = $"{option.PCName}|{option.PCIP}|{option.PCMAC}|{args.IdCardNo}|{option.LoginName}|{option.AppKey}";

            // XML 消息体（GBK 编码声明，但实际发送时用 UTF-8，服务端以字符串形式接收）
            var xmlInfo = $"<?xml version=\"1.0\" encoding=\"GBK\"?><root><drvphoto><sfzmhm>{args.IdCardNo}</sfzmhm><zp>{photoBase64}</zp><gxsj>{dateStr}</gxsj></drvphoto></root>";

            Logger.LogInformation("{PluginDescription}开始上传，IdCardNo={id}", this.PluginMetadata.Description, args.IdCardNo);

            var res = await CallWriteImageAsync(option.SN, urlHeadStr, xmlInfo);

            Logger.LogInformation("{PluginDescription}接口返回：{res}", this.PluginMetadata.Description, res);

            if (res == "WriteSuccessed")
                return new EmpTechResult(true, "照片上传接口调用成功");

            var message = $"{this.PluginMetadata.Description}照片上传接口失败：{res}";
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

    /// <summary>
    /// 通过 SOAP 调用 PhotoTransferWebService.writeimage
    /// </summary>
    private async Task<string> CallWriteImageAsync(string sn, string urlHeadStr, string xmlInfo)
    {
        var option = this._option.CurrentValue;

        var soapBody = $"""
            <?xml version="1.0" encoding="utf-8"?>
            <soap:Envelope xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                           xmlns:xsd="http://www.w3.org/2001/XMLSchema"
                           xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
              <soap:Body>
                <writeimage xmlns="http://tempuri.org/">
                  <sn>{SecurityEncode(sn)}</sn>
                  <urlheadstr>{SecurityEncode(urlHeadStr)}</urlheadstr>
                  <xmlinfo>{SecurityEncode(xmlInfo)}</xmlinfo>
                </writeimage>
              </soap:Body>
            </soap:Envelope>
            """;

        var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
        client.Timeout = TimeSpan.FromSeconds(60);

        var content = new StringContent(soapBody, Encoding.UTF8, "text/xml");
        content.Headers.Add("SOAPAction", "http://tempuri.org/writeimage");

        using var response = await client.PostAsync(option.Url, content);
        response.EnsureSuccessStatusCode();
        var responseStr = await response.Content.ReadAsStringAsync();

        var doc = XDocument.Parse(responseStr);
        XNamespace ns = "http://tempuri.org/";
        var resultNode = doc.Descendants(ns + "writeimageResult").FirstOrDefault();
        return resultNode?.Value ?? "";
    }

    private static string SecurityEncode(string value)
    {
        return value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;");
    }
}
