using System.Text;
using System.Xml.Linq;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.PhotoStore.Implementations.JiLin;

/// <summary>
/// 吉林出入境照片上传接口
/// 通过 SOAP 调用 WebServiceJiLin.SavePaperPhoto 方法
/// UseIdCardNo=true 时，出入境类型使用身份证号作为上传编号
/// </summary>
[PluginMetadata(
    name: "JiLinUploadPlugin",
    version: "1.21.0924.1",
    description: "吉林出入境照片上传接口",
    functions: [PluginConstants.UploadPhotoFunc],
    photoTypes: ["ExitAndEntry", "ExitAndEntry_Blue", "ExitAndEntry_Reentry", "ExitAndEntry_Foreigner"])]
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

            // 确定上传编号：根据照片类型及配置决定
            var uploadSerialNumber = args!.SerialNumber;
            var photoType = args.PhotoType ?? "";

            if ((photoType == "ExitAndEntry" || photoType == "ExitAndEntry_Blue") &&
                option.UseIdCardNo && !string.IsNullOrEmpty(args.IdCardNo))
            {
                uploadSerialNumber = args.IdCardNo;
            }
            else if ((photoType == "ExitAndEntry_Reentry" || photoType == "ExitAndEntry_Foreigner") &&
                     option.UseIdCardNo && !string.IsNullOrEmpty(args.PassportNo))
            {
                uploadSerialNumber = args.PassportNo;
            }

            var photoBase64 = PluginConstants.ConvertImageToBase64(args.PhotoPath);

            Logger.LogInformation("{PluginDescription}调用 SavePaperPhoto：serialNumber={sn}",
                this.PluginMetadata.Description, uploadSerialNumber);

            var success = await CallSavePaperPhotoAsync(photoBase64, uploadSerialNumber);

            if (success)
            {
                Logger.LogInformation("{PluginDescription}照片上传成功，编号={sn}", this.PluginMetadata.Description, uploadSerialNumber);
                return new EmpTechGenericityResult<object>(true, "", new { PhotoReceiveNumber = uploadSerialNumber });
            }
            else
            {
                var message = $"{this.PluginMetadata.Description}接口调用失败";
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
    /// 通过 SOAP 调用 WebServiceJiLin.SavePaperPhoto
    /// </summary>
    private async Task<bool> CallSavePaperPhotoAsync(string photoBase64, string serialNumber)
    {
        var soapBody = $"""
            <?xml version="1.0" encoding="utf-8"?>
            <soap:Envelope xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                           xmlns:xsd="http://www.w3.org/2001/XMLSchema"
                           xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
              <soap:Body>
                <SavePaperPhoto xmlns="http://tempuri.org/">
                  <photoBase64>{SecurityEncode(photoBase64)}</photoBase64>
                  <serialNumber>{SecurityEncode(serialNumber)}</serialNumber>
                </SavePaperPhoto>
              </soap:Body>
            </soap:Envelope>
            """;

        var option = this._option.CurrentValue;
        var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
        client.Timeout = TimeSpan.FromSeconds(60);

        var content = new StringContent(soapBody, Encoding.UTF8, "text/xml");
        content.Headers.Add("SOAPAction", "http://tempuri.org/SavePaperPhoto");

        using var response = await client.PostAsync(option.Url, content);
        response.EnsureSuccessStatusCode();
        var responseStr = await response.Content.ReadAsStringAsync();

        Logger.LogInformation("{PluginDescription}SOAP返回：{responseStr}", this.PluginMetadata.Description, responseStr);

        var doc = XDocument.Parse(responseStr);
        XNamespace ns = "http://tempuri.org/";
        var resultNode = doc.Descendants(ns + "SavePaperPhotoResult").FirstOrDefault();
        return resultNode?.Value?.ToLower() == "true";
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
