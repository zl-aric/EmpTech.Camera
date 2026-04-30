using System.Text;
using System.Xml;
using System.Xml.Linq;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Plugins.HangXin;

[PluginMetadata(
    name: PluginConstants.HangXin,
    version: "1.22.0101.1",
    description: "航信大集中系统",
    photoTypes: [])]
public class PluginService : IPhotoStorePlugin
{
    public IHttpClientFactory HttpClientFactory { get; init; }
    public ILogger Logger { get; init; }
    public PluginMetadata PluginMetadata { get; }

    public async Task<EmpTechResult> UploadAsync(UploadArgs args)
    {
        PhotoUploadModel mode = new PhotoUploadModel();
        mode.BusinessNo = args.SerialNumber;
        mode.MandatoryPassed = args.Extends.TryGetValue("MandatoryPassed", out var mandatoryPassed) &&
                               mandatoryPassed == "true";
        mode.TakeDate = DateTime.Now;
        mode.SysName = "相片平台";
        mode.Content = PluginConstants.ConvertImageToBase64(args.PhotoPath);
        mode.OriginalContent = PluginConstants.ConvertImageToBase64(args.MasterPhotoPath);
        return await SavePaperPhotoAsync(mode);
    }


    private const string CacheKey_SessionId = "EmpTech.HXWebService.SessionId";
    private readonly IMemoryCache _cache;
    private readonly IOptionsMonitor<PluginOption> _option;
    private static readonly XNamespace SoapEnvNs = "http://schemas.xmlsoap.org/soap/envelope/";
    private static readonly XNamespace UrnNs = "http://e3.org/eecmisws/soapws";

    public PluginService(IMemoryCache cache,
        ILogger<PluginService> logger,
        IHttpClientFactory factory,
        IOptionsMonitor<PluginOption> option)
    {
        _cache = cache;
        this.Logger = logger;
        this.HttpClientFactory = factory;
        _option = option;
    }

    /// <summary>
    /// 从航信获取证书
    /// </summary>
    /// <returns></returns>
    /// <exception cref="HXGetCertException"></exception>
    private async Task<EmpTechGenericityResult<string>> GetCertAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            this.Logger.LogInformation("开始获取航信证书");
            var url = _option.CurrentValue.CertUrl;
            var httpClient = this.HttpClientFactory.CreateClient("hxcert");
            using var content = new FormUrlEncodedContent([]);
            content.Headers.ContentType.MediaType = "application/x-www-form-urlencoded";
            content.Headers.ContentType.CharSet = "UTF-8";
            using var response = await httpClient.PostAsync(url, content, cancellationToken);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync(cancellationToken);

            this.Logger.LogInformation("航信证书服务返回结果：{result}", result);

            if (string.IsNullOrEmpty(result))
            {
                return new EmpTechGenericityResult<string>(false, "获取证书失败,返回结果为空");
            }
            else
            {
                var cerobj = JObject.Parse(result);
                if (cerobj["success"]?.ToString() == "1")
                {
                    this.Logger.LogInformation("获取证书成功");
                    var cert = cerobj["data"]?.ToString();
                    return new EmpTechGenericityResult<string>(true, "获取证书成功", cert);
                }
                else
                {
                    return new EmpTechGenericityResult<string>(false, "获取证书失败，航信服务有响应，但是解析结果失败");
                }
            }
        }
        catch (Exception ex)
        {
            this.Logger.LogError("获取证书异常 {ex}", ex);
            return new EmpTechGenericityResult<string>(false, "获取证书异常" + ex);
        }
    }

    /// <summary>
    /// 通过证书 获取 SessionId
    /// </summary>
    private async Task<EmpTechGenericityResult<string>> GetSessionIdByCertAsync(
        CancellationToken cancellationToken = default)
    {
        var action = "loginNew";
        var cert = await GetCertAsync(cancellationToken);
        var inVokeResult = await InvokeAsync(action, cancellationToken, new XElement("args", cert));

        if (inVokeResult.Successed)
        {
            if (string.IsNullOrEmpty(inVokeResult.Data) || inVokeResult.Data.StartsWith("!"))
            {
                this.Logger.LogError(action + "调用失败，返回结果：{Result}", inVokeResult.Data);
                return new EmpTechGenericityResult<string>(false, action + "调用失败，返回结果：{Result}", inVokeResult.Data);
            }
            else
            {
                //设置缓存
                var obj = JsonConvert.DeserializeObject<JObject>(inVokeResult.Data);
                var sessionId = obj["data"].ToString();
                var test = _cache.Set(CacheKey_SessionId, sessionId,
                    TimeSpan.FromSeconds(_option.CurrentValue.SessionIdTimeout));
                return new EmpTechGenericityResult<string>(true, "获取SessionId成功", sessionId);
            }
        }
        else
        {
            return inVokeResult;
        }
    }

    /// <summary>
    /// 通过账号密码 获取 SessionId
    /// </summary>
    private async Task<EmpTechGenericityResult<string>> GetSessionIdByPassportAsync(
        CancellationToken cancellationToken = default)
    {
        var action = "login";
        var user = _option.CurrentValue.UserName;
        var password = _option.CurrentValue.Password;
        var inVokeResult = await InvokeAsync("login", cancellationToken, new XElement("loginName", user),
            new XElement("password", password));

        if (inVokeResult.Successed)
        {
            if (string.IsNullOrEmpty(inVokeResult.Data) || inVokeResult.Data.StartsWith("!"))
            {
                this.Logger.LogError(action + "调用失败，返回结果：{Result}", inVokeResult.Data);
                return new EmpTechGenericityResult<string>(false, action + "调用失败，返回结果：{Result}", inVokeResult.Data);
            }
            else
            {
                //设置缓存
                _cache.Set(CacheKey_SessionId, inVokeResult.Data,
                    TimeSpan.FromMinutes(_option.CurrentValue.SessionIdTimeout));
                return new EmpTechGenericityResult<string>(true, "获取SessionId成功", inVokeResult.Data);
            }
        }
        else
        {
            return inVokeResult;
        }
    }

    /// <summary>
    /// 获取业务编号
    /// </summary>
    /// <param name="prefix"></param>
    /// <param name="areaCode"></param>
    /// <returns></returns>
    public async Task<EmpTechGenericityResult<string>> GetBusinessNoAsync(string prefix, string areaCode)
    {
        this.Logger.LogInformation("开始从航信获取页面编号");
        var funccode = "sq_makeBarcode";
        var pars = new JObject
        {
            ["prefix"] = prefix,
            ["areacode"] = areaCode
        };
        var json = pars.ToString();
        var result = await UnimethodAsync(funccode, json);
        if (!result.Successed)
            return result;
        var jobj = (JObject)JsonConvert.DeserializeObject(result.Data);
        if ("CRJ0000" == jobj["state"].ToString() || jobj["success"].ToString() == "1")
        {
            this.Logger.LogInformation("获取业务编号成功");
            return new EmpTechGenericityResult<string>(true, "获取业务编号成功", jobj["data"]["barcode"].ToString());
        }

        this.Logger.LogInformation($"获取业务编号失败：{result}");
        return new EmpTechGenericityResult<string>(false, $"获取业务编号失败，返回结果：{result}");
    }

    /// <summary>
    /// 制证相片入库
    /// </summary>
    /// <returns></returns>
    public async Task<EmpTechGenericityResult<string>> SavePaperPhotoAsync(PhotoUploadModel model)
    {
        var funccode = "sq_savePaperPhoto";
        var json = JsonConvert.SerializeObject(model);
        var result = await UnimethodAsync(funccode, json);
        if (!result.Successed)
            return result;
        JObject jobj = (JObject)JsonConvert.DeserializeObject(result.Data);

        if ("CRJ0000" == jobj["state"].ToString() || jobj["success"].ToString() == "1")
        {
            //成功
            this.Logger.LogInformation("制证相片入库成功，返回结果：{Result}", result.Data);
            return new EmpTechGenericityResult<string>(true, "制证相片入库成功", result.Data);
        }
        else
        {
            //失败
            this.Logger.LogError("制证相片入库失败，返回结果：{Result}", result.Data);
            return new EmpTechGenericityResult<string>(false, $"制证相片入库失败", result.Data);
        }
    }

    /// <summary>
    /// 通用方法调用
    /// </summary>
    private async Task<EmpTechGenericityResult<string>> UnimethodAsync(string funccode, string args,
        CancellationToken cancellationToken = default)
    {
        // 获取 SessionId
        if (!_cache.TryGetValue<string>(CacheKey_SessionId, out var sessionId))
        {
            if (_option.CurrentValue.SessionType == HXGetSessionType.ByCert)
            {
                var sessionResult = await GetSessionIdByCertAsync(cancellationToken);
                if (sessionResult.Successed)
                    sessionId = sessionResult.Data;
                else
                {
                    return sessionResult;
                }
            }
            else
            {
                var sessionResult = await GetSessionIdByPassportAsync(cancellationToken);
                if (sessionResult.Successed)
                    sessionId = sessionResult.Data;
                else
                {
                    return sessionResult;
                }
            }
        }

        return await InvokeAsync("unimethod",
            cancellationToken,
            new XElement("sessionId", sessionId),
            new XElement("funccode", funccode),
            new XElement("args", args));
    }

    // ==================== 通用 SOAP 调用入口 ====================
    private async Task<EmpTechGenericityResult<string>> InvokeAsync(string methodName,
        CancellationToken cancellationToken = default,
        params XElement[] parameters)
    {
        string soapXml = BuildSoapXml(methodName, parameters);
        string soapAction = $"urn:{methodName}";

        this.Logger.LogDebug("发送航信请求: {Action} {Xml}", soapAction, soapXml);

        using var client = this.HttpClientFactory.CreateClient("hangxin");
        client.Timeout = TimeSpan.FromMilliseconds(_option.CurrentValue.Timeout);

        using var request = new HttpRequestMessage(HttpMethod.Post, _option.CurrentValue.Url);
        request.Headers.Add("SOAPAction", soapAction);
        request.Content = new StringContent(soapXml, Encoding.UTF8, "text/xml");

        try
        {
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseContentRead,
                cancellationToken);
            string responseXml = await response.Content.ReadAsStringAsync(cancellationToken);

            this.Logger.LogDebug("航信响应结果 {Action} {Response}", soapAction, responseXml);

            response.EnsureSuccessStatusCode();

            var doc = XDocument.Parse(responseXml);
            var result = doc.Descendants(UrnNs + "return").FirstOrDefault()?.Value;
            return new EmpTechGenericityResult<string>(true, "调用成功", result);
        }
        catch (HttpRequestException ex)
        {
            this.Logger.LogError(ex, "航信请求失败: {Action}", soapAction);
            return new EmpTechGenericityResult<string>(false, "SOAP请求失败" + ex);
        }
        catch (XmlException ex)
        {
            this.Logger.LogError(ex, "航信响应不是有效的 XML: {Action}", soapAction);
            return new EmpTechGenericityResult<string>(false, "响应内容不是有效的XML" + ex);
        }
        catch (Exception ex)
        {
            this.Logger.LogError(ex, "处理航信响应时发生错误: {Action}", soapAction);
            return new EmpTechGenericityResult<string>(false, "处理响应时发生错误" + ex);
        }
    }

    // ==================== 构造标准 SOAP 报文 ====================
    private static string BuildSoapXml(string methodName, params XElement[] parameters)
    {
        var envelope = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement(SoapEnvNs + "Envelope",
                new XAttribute(XNamespace.Xmlns + "soapenv", SoapEnvNs),
                new XAttribute(XNamespace.Xmlns + "urn", UrnNs),
                new XElement(SoapEnvNs + "Body",
                    new XElement(UrnNs + methodName, parameters)
                )
            )
        );

        return envelope.ToString(SaveOptions.DisableFormatting);
    }
}
