using System.Text;
using System.Xml.Linq;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.TJUpload;

/// <summary>
/// 天健上传接口
/// 通过 SOAP 调用 CommonService.Unitemd 方法，最多重试3次
/// </summary>
[PluginMetadata(
    name: "TJUploadPlugin",
    version: "1.21.0819.1",
    description: "天健上传接口",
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
            var base64Photo = PluginConstants.ConvertImageToBase64(args!.PhotoPath);
            if (string.IsNullOrEmpty(base64Photo))
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}照片数据为空");

            var joParm = new JObject
            {
                ["loginId"] = this._option.CurrentValue.UserName,
                ["passWord"] = this._option.CurrentValue.Password,
                ["photoNo"] = args.SerialNumber,
                ["photoByte"] = base64Photo,
                ["SFZH"] = args.IdCardNo
            };

            Logger.LogInformation("{PluginDescription}照片上传参数：photoNo={photoNo}", this.PluginMetadata.Description, args.SerialNumber);

            var responseStr = await CallUnitemdAsync(JsonConvert.SerializeObject(joParm));
            Logger.LogInformation("{PluginDescription}接口返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            var joRet = (JObject)JsonConvert.DeserializeObject(responseStr);
            if (joRet["IsSuccess"]?.ToString() == "1")
            {
                var msg = $"照片[{joRet["Photo_SerialNumber"]}]上传成功: {joRet["Message"]}";
                Logger.LogInformation("{PluginDescription}{msg}", this.PluginMetadata.Description, msg);
                return new EmpTechResult(true, msg);
            }
            else
            {
                var msg = $"照片上传失败，代码：{joRet["ReturnCode"]}，原因：{joRet["Message"]}";
                var message = $"{this.PluginMetadata.Description}{msg}";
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
    /// 调用 SOAP CommonService.Unitemd，最多重试3次
    /// </summary>
    private async Task<string> CallUnitemdAsync(string jsonData, int maxRetry = 3)
    {
        string lastException = "";
        for (int i = 0; i < maxRetry; i++)
        {
            try
            {
                var soapBody = $"""
                    <?xml version="1.0" encoding="utf-8"?>
                    <soap:Envelope xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                                   xmlns:xsd="http://www.w3.org/2001/XMLSchema"
                                   xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
                      <soap:Body>
                        <Unitemd xmlns="http://tempuri.org/">
                          <strJson>{SecurityEncode(jsonData)}</strJson>
                        </Unitemd>
                      </soap:Body>
                    </soap:Envelope>
                    """;

                var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                client.Timeout = TimeSpan.FromSeconds(60);

                var content = new StringContent(soapBody, Encoding.UTF8, "text/xml");
                content.Headers.Add("SOAPAction", "http://tempuri.org/Unitemd");

                using var response = await client.PostAsync(this._option.CurrentValue.Url, content);
                response.EnsureSuccessStatusCode();
                var responseStr = await response.Content.ReadAsStringAsync();

                var doc = XDocument.Parse(responseStr);
                XNamespace ns = "http://tempuri.org/";
                var resultNode = doc.Descendants(ns + "UnitemdResult").FirstOrDefault();
                var result = resultNode?.Value ?? """{"ReturnCode":"555","IsSuccess":"0","Message":"未获取到响应"}""";

                // 根据 ReturnCode 添加错误描述
                var joRet = (JObject)JsonConvert.DeserializeObject(result);
                var returnCode = joRet["ReturnCode"]?.ToString();
                if (!string.IsNullOrEmpty(lastException))
                {
                    joRet["ReturnCode"] = "444";
                    joRet["IsSuccess"] = "0";
                    joRet["Message"] = lastException;
                    return JsonConvert.SerializeObject(joRet);
                }

                return result;
            }
            catch (Exception ex)
            {
                lastException = ex.ToString();
                Logger.LogWarning("{PluginDescription}第{i}次调用异常：{ex}", this.PluginMetadata.Description, i + 1, ex.Message);
                if (i < maxRetry - 1)
                    await Task.Delay(200);
            }
        }

        return JsonConvert.SerializeObject(new JObject
        {
            ["ReturnCode"] = "444",
            ["IsSuccess"] = "0",
            ["Message"] = lastException
        });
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
