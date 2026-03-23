using System.Text;
using System.Xml.Linq;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.PhotoStore.Implementations.NJ;

/// <summary>
/// 南京统一照片上传平台
/// 通过 SOAP 1.1 调用 ZpWebService.SavePhoto 方法
/// </summary>
[PluginMetadata(
    name: "NJPlugin",
    version: "1.25.0528.1",
    description: "南京统一照片上传平台",
    functions: [PluginConstants.UploadPhotoFunc],
    photoTypes: ["ExitAndEntry", "ExitAndEntry_Blue", "ExitAndEntry_Reentry", "ExitAndEntry_Foreigner",
        "IDCard", "DriverLicense", "ExitAndEntry_Foreigner_Blue", "ExitAndEntry_Reentry_Blue", "CSJOrgPhoto"])]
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

            Logger.LogInformation("{PluginDescription}调用 SavePhoto：idCardNo={idCardNo}",
                this.PluginMetadata.Description, args.IdCardNo);

            var result = await CallSavePhotoAsync(args.IdCardNo, base64Photo, option.IP, option.MAC, option.DeviceNo);

            Logger.LogInformation("{PluginDescription}调用返回：{result}", this.PluginMetadata.Description, result);

            var retObj = System.Text.Json.JsonDocument.Parse(result).RootElement;
            if (retObj.GetProperty("success").GetString() == "1")
            {
                return new EmpTechGenericityResult<object>(true, "", new { PhotoReceiveNumber = args.IdCardNo });
            }
            else
            {
                var msg = retObj.GetProperty("message").GetString() ?? "上传失败";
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
    /// 通过 SOAP 1.1 调用 ZpWebService.SavePhoto
    /// </summary>
    private async Task<string> CallSavePhotoAsync(string idCardNo, string base64Photo, string ip, string mac, string deviceNo)
    {
        // 构造 SOAP 1.1 请求体
        var soapBody = $"""
            <?xml version="1.0" encoding="utf-8"?>
            <soap:Envelope xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                           xmlns:xsd="http://www.w3.org/2001/XMLSchema"
                           xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
              <soap:Body>
                <SavePhoto xmlns="http://tempuri.org/">
                  <IdCard>{SecurityEncode(idCardNo)}</IdCard>
                  <Photo>{SecurityEncode(base64Photo)}</Photo>
                  <Ip>{SecurityEncode(ip)}</Ip>
                  <Mac>{SecurityEncode(mac)}</Mac>
                  <DeviceNo>{SecurityEncode(deviceNo)}</DeviceNo>
                </SavePhoto>
              </soap:Body>
            </soap:Envelope>
            """;

        var option = this._option.CurrentValue;
        var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
        client.Timeout = TimeSpan.FromSeconds(60);

        var content = new StringContent(soapBody, Encoding.UTF8, "text/xml");
        content.Headers.Add("SOAPAction", "http://tempuri.org/SavePhoto");

        using var response = await client.PostAsync(option.Url, content);
        response.EnsureSuccessStatusCode();
        var responseStr = await response.Content.ReadAsStringAsync();

        // 解析 SOAP 响应，提取 SavePhotoResult
        var doc = XDocument.Parse(responseStr);
        XNamespace ns = "http://tempuri.org/";
        var resultNode = doc.Descendants(ns + "SavePhotoResult").FirstOrDefault();
        return resultNode?.Value ?? """{"success":"0","message":"未获取到响应"}""";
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
