using System.Text;
using System.Xml.Linq;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.PhotoStore.Implementations.YMJ;

/// <summary>
/// 移民局统一接口平台
/// 通过 SOAP 调用 HXUpload.Service.SavePaperPhoto 方法
/// 支持 UseIdCardNo/UsePassport 编号策略，以及通过联网平台(UseHT)获取业务编号
/// </summary>
[PluginMetadata(
    name: "YMJUploadPlugin",
    version: "1.23.0313.1",
    description: "移民局统一接口平台",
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

            // 测试模式：直接返回成功
            if (option.IsTest)
                return new EmpTechResult(true, "测试模式，直接返回成功");

            // 确定上传编号
            var uploadSerialNumber = args!.SerialNumber;
            var photoType = args.PhotoType ?? "";

            if ((photoType == "ExitAndEntry" || photoType == "ExitAndEntry_Blue" ||
                 photoType == "IDCard" || photoType == "DriverLicense") &&
                option.UseIdCardNo && !string.IsNullOrEmpty(args.IdCardNo))
            {
                uploadSerialNumber = args.IdCardNo;
            }
            else if ((photoType == "ExitAndEntry_Reentry" || photoType == "ExitAndEntry_Foreigner") &&
                     option.UsePassport && !string.IsNullOrEmpty(args.PassportNo))
            {
                uploadSerialNumber = args.PassportNo;
            }

            // 通过联网平台获取业务编号
            if (option.UseHT)
            {
                var (htSuccess, htNumber) = await GetYwbhFromHTAsync();
                if (!htSuccess)
                    return new EmpTechResult(false, $"获取照片编号失败：{htNumber}");
                uploadSerialNumber = htNumber;
            }

            var photoBase64 = PluginConstants.ConvertImageToBase64(args.PhotoPath);
            var mpBase64 = string.IsNullOrEmpty(args.MPPath) ? "" : PluginConstants.ConvertImageToBase64(args.MPPath);

            Logger.LogInformation("{PluginDescription}调用 SavePaperPhoto：serialNumber={sn}",
                this.PluginMetadata.Description, uploadSerialNumber);

            var success = await CallSavePaperPhotoAsync(photoBase64, mpBase64, uploadSerialNumber, option.Cjzdbm ?? "");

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
    /// 通过联网平台获取业务编号
    /// </summary>
    private async Task<(bool Success, string Number)> GetYwbhFromHTAsync()
    {
        try
        {
            var option = this._option.CurrentValue;
            var soapBody = $"""
                <?xml version="1.0" encoding="utf-8"?>
                <soap:Envelope xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                               xmlns:xsd="http://www.w3.org/2001/XMLSchema"
                               xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
                  <soap:Body>
                    <GetYwbhForLWPT xmlns="http://tempuri.org/">
                      <loginName>{SecurityEncode(option.UserName)}</loginName>
                      <password>{SecurityEncode(option.Password)}</password>
                      <systemName>{SecurityEncode(option.SystemName ?? "Emperor")}</systemName>
                    </GetYwbhForLWPT>
                  </soap:Body>
                </soap:Envelope>
                """;

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            client.Timeout = TimeSpan.FromSeconds(60);

            var content = new StringContent(soapBody, Encoding.UTF8, "text/xml");
            content.Headers.Add("SOAPAction", "http://tempuri.org/GetYwbhForLWPT");

            using var response = await client.PostAsync(option.Url, content);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();

            var doc = XDocument.Parse(responseStr);
            XNamespace ns = "http://tempuri.org/";
            var resultNode = doc.Descendants(ns + "GetYwbhForLWPTResult").FirstOrDefault();
            var number = resultNode?.Value ?? "";
            if (!string.IsNullOrEmpty(number))
                return (true, number);
            else
                return (false, "联网平台返回编号为空");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    /// <summary>
    /// 通过 SOAP 调用 HXUpload.Service.SavePaperPhoto
    /// </summary>
    private async Task<bool> CallSavePaperPhotoAsync(string photoBase64, string mpBase64, string serialNumber, string cjzdbm)
    {
        var option = this._option.CurrentValue;
        var soapBody = $"""
            <?xml version="1.0" encoding="utf-8"?>
            <soap:Envelope xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                           xmlns:xsd="http://www.w3.org/2001/XMLSchema"
                           xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
              <soap:Body>
                <SavePaperPhoto xmlns="http://tempuri.org/">
                  <loginName>{SecurityEncode(option.UserName)}</loginName>
                  <password>{SecurityEncode(option.Password)}</password>
                  <systemName>{SecurityEncode(option.SystemName ?? "Emperor")}</systemName>
                  <photoBase64>{SecurityEncode(photoBase64)}</photoBase64>
                  <mpBase64>{SecurityEncode(mpBase64)}</mpBase64>
                  <serialNumber>{SecurityEncode(serialNumber)}</serialNumber>
                  <cjzdbm>{SecurityEncode(cjzdbm)}</cjzdbm>
                </SavePaperPhoto>
              </soap:Body>
            </soap:Envelope>
            """;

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
