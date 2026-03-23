using System.Text;
using System.Xml.Linq;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.PhotoStore.Implementations.LNCRJ;

/// <summary>
/// 辽宁出入境照片上传接口
/// 通过 SOAP 调用 EECMISWS.SavePaperPhoto 方法
/// 流水号格式：{CityCode}B{年份后2位}{DeviceCode}{6位年流水号}
/// </summary>
[PluginMetadata(
    name: "LNCRJPlugin",
    version: "1.20.1217.1",
    description: "辽宁出入境照片上传接口",
    functions: [PluginConstants.UploadPhotoFunc],
    photoTypes: ["ExitAndEntry"])]
public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;

    /// <summary>
    /// 当年年份内的流水号（线程安全自增）
    /// </summary>
    private static int _yearIndex = 0;
    private static int _lastYear = DateTime.Now.Year;
    private static readonly object _indexLock = new();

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

            if (option.CityCode?.Length != 4)
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}市行政编码必须为4位");
            if (option.DeviceCode?.Length != 2)
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}设备编码必须为2位");

            var serialNumber = GenerateSerialNumber(option.CityCode, option.DeviceCode);
            var photoBase64 = PluginConstants.ConvertImageToBase64(args!.PhotoPath);

            Logger.LogInformation("{PluginDescription}调用 SavePaperPhoto：serialNumber={sn}, idCardNo={id}",
                this.PluginMetadata.Description, serialNumber, args.IdCardNo);

            var success = await CallSavePaperPhotoAsync(photoBase64, serialNumber, args.IdCardNo);

            if (success)
            {
                Logger.LogInformation("{PluginDescription}照片上传成功，流水号={sn}", this.PluginMetadata.Description, serialNumber);
                return new EmpTechGenericityResult<object>(true, "", new { PhotoReceiveNumber = serialNumber });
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
    /// 通过 SOAP 调用 EECMISWS.SavePaperPhoto
    /// </summary>
    private async Task<bool> CallSavePaperPhotoAsync(string photoBase64, string serialNumber, string idCardNo)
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
                  <idCardNo>{SecurityEncode(idCardNo)}</idCardNo>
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

    /// <summary>
    /// 生成流水号：{CityCode}B{年份后2位}{DeviceCode}{6位年流水号}
    /// </summary>
    private static string GenerateSerialNumber(string cityCode, string deviceCode)
    {
        lock (_indexLock)
        {
            var now = DateTime.Now;
            if (now.Year != _lastYear)
            {
                _yearIndex = 0;
                _lastYear = now.Year;
            }

            _yearIndex++;
            var year = now.ToString("yy");
            return $"{cityCode}B{year}{deviceCode}{_yearIndex.ToString().PadLeft(6, '0')}";
        }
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
