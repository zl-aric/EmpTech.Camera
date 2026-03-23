using System.Text;
using System.Xml;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.GZ;

/// <summary>
/// 广州雄帝天健数据库上传插件
/// 支持雄帝(XD) eecmisws/uploadPhoto 和天健(TJ) CommonService/Unitemd 两路上传
/// UseXD=true 时先上传雄帝；UseTJ=true 时再上传天健（照片编号使用雄帝返回的 photoCode）
/// IsIdCardSerial=true 时出入境用身份证号，外国人用护照号作为序列号
/// </summary>
[PluginMetadata(
    name: "GZUploader",
    version: "1.21.0826.1",
    description: "广州雄帝天健数据库上传插件",
    functions: [PluginConstants.UploadPhotoFunc],
    photoTypes: [])]
public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;

    // XD session
    private string _xdSessionId = "";
    private readonly SemaphoreSlim _xdLoginLock = new(1, 1);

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
            var base64Photo = PluginConstants.ConvertImageToBase64(args!.PhotoPath);

            // 根据 IsIdCardSerial 决定序列号
            var serialNum = args.SerialNumber;
            if (option.IsIdCardSerial)
            {
                if (args.PhotoType == "ExitAndEntry")
                    serialNum = args.IdCardNo;
                else if (args.PhotoType == "ExitAndEntry_Foreigner")
                    serialNum = args.PassportNumber;
            }

            string photoCode = "";

            // ---- 雄帝 XD 上传 ----
            if (option.UseXD)
            {
                if (string.IsNullOrEmpty(_xdSessionId))
                {
                    var (loginOk, loginMsg) = await XdLoginAsync(option);
                    if (!loginOk)
                        return new EmpTechResult(false, $"{this.PluginMetadata.Description}雄帝登录失败：{loginMsg}");
                }

                var joXdArgs = new JObject
                {
                    ["idcard"] = args.IdCardNo,
                    ["img"] = base64Photo,
                    ["device"] = option.DeviceId,
                    ["xzqh"] = option.CityCode
                };

                Logger.LogInformation("{PluginDescription}XD上传，serialNum={serialNum}", this.PluginMetadata.Description, serialNum);
                var (xdOk, xdCode, xdMsg, xdPhotoCode) = await XdCallUnimethodAsync(option, "uploadPhoto", joXdArgs.ToString(Newtonsoft.Json.Formatting.None));
                if (!xdOk || xdCode != "0")
                {
                    var errMsg = $"{this.PluginMetadata.Description}雄帝上传失败：[{xdCode}] {xdMsg}";
                    this.Logger.LogWarning(errMsg);
                    return new EmpTechResult(false, errMsg);
                }
                photoCode = xdPhotoCode;
                Logger.LogInformation("{PluginDescription}XD上传成功，photoCode={photoCode}", this.PluginMetadata.Description, photoCode);
            }

            // ---- 天健 TJ 上传 ----
            if (option.UseTJ)
            {
                // 如果雄帝已上传并返回了 photoCode，用它作为序列号
                var tjSerialNum = !string.IsNullOrEmpty(photoCode) ? photoCode : serialNum;
                var (tjOk, tjMsg) = await TjUploadAsync(option, args.IdCardNo, tjSerialNum, base64Photo);
                if (!tjOk)
                {
                    var errMsg = $"{this.PluginMetadata.Description}天健上传失败：{tjMsg}";
                    this.Logger.LogWarning(errMsg);
                    return new EmpTechResult(false, errMsg);
                }
                Logger.LogInformation("{PluginDescription}TJ上传成功", this.PluginMetadata.Description);
            }

            return new EmpTechResult(true, photoCode);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    #region 雄帝 eecmisws

    private async Task<(bool, string)> XdLoginAsync(PluginOption option)
    {
        await _xdLoginLock.WaitAsync();
        try
        {
            if (!string.IsNullOrEmpty(_xdSessionId))
                return (true, "");

            for (int i = 0; i < 3; i++)
            {
                try
                {
                    var soapBody = BuildSoapEnvelope("login",
                        $"<username>{option.XDUserName}</username><password>{option.XDPassword}</password>");
                    var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                    using var req = new HttpRequestMessage(HttpMethod.Post, option.XDUrl);
                    req.Content = new StringContent(soapBody, Encoding.UTF8, "text/xml");
                    req.Headers.Add("SOAPAction", "\"login\"");
                    using var response = await client.SendAsync(req);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    var result = ParseSoapReturnValue(responseStr);
                    if (!string.IsNullOrEmpty(result))
                    {
                        _xdSessionId = result;
                        return (true, "");
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogWarning("{PluginDescription}XD login第{i}次失败：{ex}", this.PluginMetadata.Description, i + 1, ex.Message);
                }
                await Task.Delay(200);
            }
            return (false, "雄帝多次登录失败");
        }
        finally
        {
            _xdLoginLock.Release();
        }
    }

    private async Task<(bool ok, string errorcode, string errormsg, string photocode)> XdCallUnimethodAsync(
        PluginOption option, string funccode, string argsJson)
    {
        string lastErr = "";
        for (int i = 0; i < 3; i++)
        {
            try
            {
                var soapBody = BuildSoapEnvelope("unimethod",
                    $"<sessionId>{_xdSessionId}</sessionId><funccode>{funccode}</funccode><args>{EscapeXml(argsJson)}</args>");
                var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                using var req = new HttpRequestMessage(HttpMethod.Post, option.XDUrl);
                req.Content = new StringContent(soapBody, Encoding.UTF8, "text/xml");
                req.Headers.Add("SOAPAction", "\"unimethod\"");
                using var response = await client.SendAsync(req);
                var responseStr = await response.Content.ReadAsStringAsync();
                var resultJson = ParseSoapReturnValue(responseStr);
                if (string.IsNullOrEmpty(resultJson))
                    return (false, "", "SOAP响应解析失败", "");

                var joRet = JObject.Parse(resultJson);
                return (true,
                    joRet["errorcode"]?.ToString() ?? "",
                    joRet["errormsg"]?.ToString() ?? "",
                    joRet["photocode"]?.ToString() ?? "");
            }
            catch (Exception ex)
            {
                lastErr = ex.Message;
                await Task.Delay(200);
            }
        }
        return (false, "", lastErr, "");
    }

    #endregion

    #region 天健 CommonService/Unitemd

    private async Task<(bool, string)> TjUploadAsync(PluginOption option, string sfzh, string serialNum, string base64Photo)
    {
        string lastErr = "";
        for (int i = 0; i < 3; i++)
        {
            try
            {
                var joReq = new JObject
                {
                    ["loginId"] = option.TJUserName,
                    ["passWord"] = option.TJPassword,
                    ["photoNo"] = serialNum,
                    ["photoByte"] = base64Photo,
                    ["SFZH"] = sfzh
                };
                var jsonStr = joReq.ToString(Newtonsoft.Json.Formatting.None);

                var soapBody = BuildTjSoapEnvelope("Unitemd", $"<str>{EscapeXml(jsonStr)}</str>");
                var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                using var req = new HttpRequestMessage(HttpMethod.Post, option.TJUrl);
                req.Content = new StringContent(soapBody, Encoding.UTF8, "text/xml");
                req.Headers.Add("SOAPAction", "\"Unitemd\"");
                using var response = await client.SendAsync(req);
                var responseStr = await response.Content.ReadAsStringAsync();
                Logger.LogInformation("{PluginDescription}TJ Unitemd返回：{responseStr}", this.PluginMetadata.Description, responseStr);

                var resultJson = ParseSoapReturnValue(responseStr);
                if (string.IsNullOrEmpty(resultJson))
                    return (false, "SOAP响应解析失败");

                var joRet = JObject.Parse(resultJson);
                var isSuccess = joRet["IsSuccess"]?.Value<bool>() ?? false;
                if (isSuccess)
                    return (true, "");

                var msg = joRet["Message"]?.ToString() ?? "未知错误";
                return (false, msg);
            }
            catch (Exception ex)
            {
                lastErr = ex.Message;
                await Task.Delay(200);
            }
        }
        return (false, lastErr);
    }

    private static string BuildTjSoapEnvelope(string methodName, string bodyContent)
    {
        return $"""
            <?xml version="1.0" encoding="utf-8"?>
            <soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/" xmlns:tns="http://tempuri.org/">
              <soap:Body>
                <tns:{methodName}>
                  {bodyContent}
                </tns:{methodName}>
              </soap:Body>
            </soap:Envelope>
            """;
    }

    #endregion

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

    private static string ParseSoapReturnValue(string soapXml)
    {
        try
        {
            var doc = new XmlDocument();
            doc.LoadXml(soapXml);
            var node = doc.SelectSingleNode("//*[local-name()='return']");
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
