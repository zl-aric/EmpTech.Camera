using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace EmpTech.HXWebService
{
    /// <summary>
    /// 航信 WebService 封装类
    /// </summary>
    public class HXWebServiceWrapper : IHXWebService
    {
        private const string CacheKey_SessionId = "EmpTech.HXWebService.SessionId";
        private readonly ILogger<HXWebServiceWrapper> _logger;
        private readonly IHttpClientFactory _factory;
        private readonly IOptionsMonitor<HXWebServiceOption> _option;
        private readonly IMemoryCache _cache;

        private static readonly XNamespace SoapEnvNs = "http://schemas.xmlsoap.org/soap/envelope/";
        private static readonly XNamespace UrnNs = "http://e3.org/eecmisws/soapws";

        public HXWebServiceWrapper(
            IMemoryCache cache,
            ILogger<HXWebServiceWrapper> logger,
            IHttpClientFactory factory,
            IOptionsMonitor<HXWebServiceOption> option)
        {
            _cache = cache;
            _logger = logger;
            _factory = factory;
            _option = option;
            _option.OnChange((newOptions =>
            {
                _logger.LogInformation("配置已变更: Url={Url}, Timeout={Timeout}",
                    newOptions.Url, newOptions.Timeout);
            }));
        }

        /// <summary>
        /// 从航信获取证书
        /// </summary>
        /// <returns></returns>
        /// <exception cref="HXGetCertException"></exception>
        private async Task<string> GetCertAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("开始获取航信证书");
                var url = _option.CurrentValue.CertUrl;
                var httpClient = _factory.CreateClient("hxcert");
                using var content = new FormUrlEncodedContent([]);
                content.Headers.ContentType.MediaType = "application/x-www-form-urlencoded";
                content.Headers.ContentType.CharSet = "UTF-8";
                using var response = await httpClient.PostAsync(url, content, cancellationToken);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync(cancellationToken);

                _logger.LogInformation("航信证书服务返回结果：{result}", result);

                if (string.IsNullOrEmpty(result))
                {
                    throw new HXGetCertException("获取证书失败,返回结果为空");
                }
                else
                {
                    JObject cerobj = JObject.Parse(result);
                    if (cerobj["success"]?.ToString() == "1")
                    {
                        _logger.LogInformation("获取证书成功");
                        var cert = cerobj["data"]?.ToString();
                        return cert;
                    }
                    else
                    {
                        throw new HXGetCertException("获取证书失败，航信服务有响应，但是解析结果失败");
                    }
                }
            }
            catch (HXGetCertException ex)
            {
                _logger.LogError(ex.ToString());
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError("获取证书异常 {ex}", ex);
                throw new HXGetCertException("获取证书异常", ex);
            }
        }

        /// <summary>
        /// 通过证书 获取 SessionId
        /// </summary>
        private async Task<string> GetSessionIdByCertAsync(CancellationToken cancellationToken = default)
        {
            var action = "loginNew";
            var cert = await GetCertAsync(cancellationToken);
            var result = await InvokeAsync(action, cancellationToken, new XElement("args", cert));
            if (string.IsNullOrEmpty(result) || result.StartsWith("!"))
            {
                _logger.LogError(action + "调用失败，返回结果：{Result}", result);
                throw new HXRequestException(action, $"{action}调用失败，返回结果：{result}");
            }
            else
            {
                //设置缓存
                var obj = JsonConvert.DeserializeObject<JObject>(result);
                var sessionId = obj["data"].ToString();
                var test = _cache.Set(CacheKey_SessionId, sessionId,
                    TimeSpan.FromSeconds(_option.CurrentValue.SessionIdTimeout));
                return sessionId!;
            }
        }

        /// <summary>
        /// 通过账号密码 获取 SessionId
        /// </summary>
        private async Task<string> GetSessionIdByPassportAsync(CancellationToken cancellationToken = default)
        {
            var action = "login";

            var user = _option.CurrentValue.UserName;
            var password = _option.CurrentValue.Password;
            var result = await InvokeAsync("login", cancellationToken, new XElement("loginName", user),
                new XElement("password", password));
            if (string.IsNullOrEmpty(result) || result.StartsWith("!"))
            {
                _logger.LogError(action + "调用失败，返回结果：{Result}", result);
                throw new HXRequestException(action, $"{action}调用失败，返回结果：{result}");
            }
            else
            {
                //设置缓存
                _cache.Set(CacheKey_SessionId, result, TimeSpan.FromMinutes(_option.CurrentValue.SessionIdTimeout));
                return result!;
            }
        }

        /// <summary>
        /// 获取业务编号
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="areaCode"></param>
        /// <returns></returns>
        public async Task<string> GetBusinessNoAsync(string prefix, string areaCode)
        {
            _logger.LogInformation("开始从航信获取页面编号");
            var funccode = "sq_makeBarcode";
            var pars = new JObject
            {
                ["prefix"] = prefix,
                ["areacode"] = areaCode
            };
            var json = pars.ToString();
            var result = await UnimethodAsync(funccode, json);
            var jobj = (JObject)JsonConvert.DeserializeObject(result);
            if ("CRJ0000" == jobj["state"].ToString() || jobj["success"].ToString() == "1")
            {
                _logger.LogInformation("获取业务编号成功");
                return jobj["data"]["barcode"].ToString();
            }

            _logger.LogInformation($"获取业务编号失败：{result}");
            throw new HXRequestException(funccode, $"获取业务编号失败，返回结果：{result}");
        }

        /// <summary>
        /// 制证相片入库
        /// </summary>
        /// <returns></returns>
        public async Task SavePaperPhotoAsync(PhotoUploadModel model)
        {
            var funccode = "sq_savePaperPhoto";
            var json = JsonConvert.SerializeObject(model);
            var result = await UnimethodAsync(funccode, json);
            JObject jobj = (JObject)JsonConvert.DeserializeObject(result);

            if ("CRJ0000" == jobj["state"].ToString() || jobj["success"].ToString() == "1")
            {
                //成功
                _logger.LogInformation("制证相片入库成功，返回结果：{Result}", result);
            }
            else
            {
                //失败
                _logger.LogError("制证相片入库失败，返回结果：{Result}", result);
                throw new HXRequestException(funccode, $"制证相片入库失败，返回结果：{result}");
            }
        }

        /// <summary>
        /// 通用方法调用
        /// </summary>
        public async Task<string> UnimethodAsync(string funccode, string args,
            CancellationToken cancellationToken = default)
        {
            // 获取 SessionId
            if (!_cache.TryGetValue<string>(CacheKey_SessionId, out var sessionId))
            {
                if (_option.CurrentValue.SessionType == HXGetSessionType.ByCert)
                {
                    sessionId = await GetSessionIdByCertAsync(cancellationToken);
                }
                else
                {
                    sessionId = await GetSessionIdByPassportAsync(cancellationToken);
                }
            }

            return await InvokeAsync("unimethod",
                cancellationToken,
                new XElement("sessionId", sessionId),
                new XElement("funccode", funccode),
                new XElement("args", args));
        }

        // ==================== 通用 SOAP 调用入口 ====================
        private async Task<string?> InvokeAsync(string methodName, CancellationToken cancellationToken = default,
            params XElement[] parameters)
        {
            string soapXml = BuildSoapXml(methodName, parameters);
            string soapAction = $"urn:{methodName}";

            _logger.LogDebug("发送航信请求: {Action} {Xml}", soapAction, soapXml);

            using var client = _factory.CreateClient("hangxin");
            client.Timeout = TimeSpan.FromMilliseconds(_option.CurrentValue.Timeout);

            using var request = new HttpRequestMessage(HttpMethod.Post, _option.CurrentValue.Url);
            request.Headers.Add("SOAPAction", soapAction);
            request.Content = new StringContent(soapXml, Encoding.UTF8, "text/xml");

            try
            {
                using var response = await client.SendAsync(request, HttpCompletionOption.ResponseContentRead,
                    cancellationToken);
                string responseXml = await response.Content.ReadAsStringAsync(cancellationToken);

                _logger.LogDebug("航信响应结果 {Action} {Response}", soapAction, responseXml);

                response.EnsureSuccessStatusCode();

                var doc = XDocument.Parse(responseXml);
                var result = doc.Descendants(UrnNs + "return").FirstOrDefault()?.Value;
                return result;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "航信请求失败: {Action}", soapAction);
                throw new HXRequestException(soapAction, "SOAP请求失败", ex);
            }
            catch (XmlException ex)
            {
                _logger.LogError(ex, "航信响应不是有效的 XML: {Action}", soapAction);
                throw new HXRequestException(soapAction, "响应内容不是有效的XML", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "处理航信响应时发生错误: {Action}", soapAction);
                throw new HXRequestException(soapAction, "处理响应时发生错误", ex);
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
}