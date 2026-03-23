using System.Text;
using System.Xml;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.GD;

/// <summary>
/// 广东雄帝照片上传插件
/// 使用 SOAP eecmiswsPortType 接口，先 login 获取 sessionID，再调用 unimethod(uploadPhoto) 上传
/// errorcode=="0" 表示成功
/// </summary>
[PluginMetadata(
    name: "GDUploader",
    version: "1.22.0101.1",
    description: "广东雄帝照片上传插件",
    functions: [PluginConstants.UploadPhotoFunc],
    photoTypes: [])]
public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;
    private string _sessionId = "";
    private readonly SemaphoreSlim _loginLock = new(1, 1);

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

            // 确保已登录
            if (string.IsNullOrEmpty(_sessionId))
            {
                var (loginOk, loginMsg) = await LoginAsync(option);
                if (!loginOk)
                    return new EmpTechResult(false, $"{this.PluginMetadata.Description}登录失败：{loginMsg}");
            }

            var base64Photo = PluginConstants.ConvertImageToBase64(args!.PhotoPath);

            // 构造 uploadPhoto 参数
            var joArgs = new JObject
            {
                ["idcard"] = args.IdCardNo,
                ["img"] = base64Photo,
                ["device"] = option.DeviceNo,
                ["xzqh"] = option.CityCode
            };

            Logger.LogInformation("{PluginDescription}照片上传，idcard={IdCardNo}", this.PluginMetadata.Description, args.IdCardNo);

            var (ok, errorcode, errormsg, photocode) = await CallUnimethodAsync(option, "uploadPhoto", joArgs.ToString(Newtonsoft.Json.Formatting.None));
            if (!ok)
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}调用接口失败：{errormsg}");

            if (errorcode != "0")
            {
                var message = $"{this.PluginMetadata.Description}照片上传失败：[{errorcode}] {errormsg}";
                this.Logger.LogWarning(message);
                return new EmpTechResult(false, message);
            }

            Logger.LogInformation("{PluginDescription}照片上传成功，photocode={photocode}", this.PluginMetadata.Description, photocode);
            return new EmpTechResult(true, photocode);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    /// <summary>
    /// 调用 eecmisws login 方法，获取 sessionID
    /// </summary>
    private async Task<(bool, string)> LoginAsync(PluginOption option)
    {
        await _loginLock.WaitAsync();
        try
        {
            if (!string.IsNullOrEmpty(_sessionId))
                return (true, "");

            for (int i = 0; i < 3; i++)
            {
                try
                {
                    var soapBody = BuildSoapEnvelope("login",
                        $"<username>{option.UserName}</username><password>{option.Password}</password>");

                    var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                    using var req = new HttpRequestMessage(HttpMethod.Post, option.Url);
                    req.Content = new StringContent(soapBody, Encoding.UTF8, "text/xml");
                    req.Headers.Add("SOAPAction", "\"login\"");
                    using var response = await client.SendAsync(req);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    Logger.LogInformation("{PluginDescription}login返回：{responseStr}", this.PluginMetadata.Description, responseStr);

                    var result = ParseSoapResponse(responseStr, "loginResponse", "return");
                    if (!string.IsNullOrEmpty(result))
                    {
                        _sessionId = result;
                        Logger.LogInformation("{PluginDescription}login成功，sessionId={sessionId}", this.PluginMetadata.Description, _sessionId);
                        return (true, "");
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogWarning("{PluginDescription}login第{i}次失败：{ex}", this.PluginMetadata.Description, i + 1, ex.Message);
                }
                await Task.Delay(200);
            }

            return (false, "多次尝试登录均失败");
        }
        finally
        {
            _loginLock.Release();
        }
    }

    /// <summary>
    /// 调用 eecmisws unimethod 方法
    /// 返回 (ok, errorcode, errormsg, photocode)
    /// </summary>
    private async Task<(bool ok, string errorcode, string errormsg, string photocode)> CallUnimethodAsync(
        PluginOption option, string funccode, string argsJson)
    {
        int tryCnt = 3;
        string lastException = "";
        for (int i = 0; i < tryCnt; i++)
        {
            try
            {
                var soapBody = BuildSoapEnvelope("unimethod",
                    $"<sessionId>{_sessionId}</sessionId><funccode>{funccode}</funccode><args>{EscapeXml(argsJson)}</args>");

                var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                using var req = new HttpRequestMessage(HttpMethod.Post, option.Url);
                req.Content = new StringContent(soapBody, Encoding.UTF8, "text/xml");
                req.Headers.Add("SOAPAction", "\"unimethod\"");
                using var response = await client.SendAsync(req);
                var responseStr = await response.Content.ReadAsStringAsync();
                Logger.LogInformation("{PluginDescription}unimethod({funccode})返回：{responseStr}", this.PluginMetadata.Description, funccode, responseStr);

                var resultJson = ParseSoapResponse(responseStr, "unimethodResponse", "return");
                if (string.IsNullOrEmpty(resultJson))
                    return (false, "", "SOAP响应解析失败", "");

                var joRet = JObject.Parse(resultJson);
                var errorcode = joRet["errorcode"]?.ToString() ?? "";
                var errormsg = joRet["errormsg"]?.ToString() ?? "";
                var photocode = joRet["photocode"]?.ToString() ?? "";
                return (true, errorcode, errormsg, photocode);
            }
            catch (Exception ex)
            {
                lastException = ex.Message;
                Logger.LogWarning("{PluginDescription}unimethod第{i}次失败：{ex}", this.PluginMetadata.Description, i + 1, ex.Message);
                await Task.Delay(200);
            }
        }
        return (false, "", lastException, "");
    }

    /// <summary>
    /// 构造 SOAP 1.1 Envelope
    /// </summary>
    private static string BuildSoapEnvelope(string methodName, string bodyContent)
    {
        return $"""
            <?xml version="1.0" encoding="utf-8"?>
            <soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/" xmlns:tns="http://ws.eecmis.com/">
              <soap:Body>
                <tns:{methodName}>
                  {bodyContent}
                </tns:{methodName}>
              </soap:Body>
            </soap:Envelope>
            """;
    }

    /// <summary>
    /// 解析 SOAP 响应，获取 return 节点值
    /// </summary>
    private static string ParseSoapResponse(string soapXml, string responseName, string returnNode)
    {
        try
        {
            var doc = new XmlDocument();
            doc.LoadXml(soapXml);
            var nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
            var node = doc.SelectSingleNode($"//*[local-name()='{returnNode}']");
            return node?.InnerText ?? "";
        }
        catch
        {
            return "";
        }
    }

    private static string EscapeXml(string s) =>
        s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
}
