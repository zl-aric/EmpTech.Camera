using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using EmpTech.Core;
using EmpTech.QualityValidate.Plugins.XD;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.QualityValidate.Plugins.XDToken;

/// <summary>
/// 雄帝Token版照相服务包装器（带会话密钥认证）
/// 与XdPhotoServiceWrapper的区别：API调用时需要在URL中附加access_token和app_token
/// </summary>
public class XdTokenPhotoServiceWrapper
{
    private string _cacheToken;
    private readonly string _baseUrl;
    private readonly string _sessUrl;
    private readonly IHttpClientFactory _httpClientFactory;
    private string _cachePhotoId;

    // 会话密钥缓存
    private string _accessToken = "";
    private string _appToken = "";

    public XdTokenPhotoServiceWrapper(string baseUrl, string sessUrl, IHttpClientFactory httpClientFactory)
    {
        _baseUrl = baseUrl;
        _sessUrl = sessUrl;
        _httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// 获取会话密钥(access_token, app_token)
    /// </summary>
    private async Task<bool> GetSessionKeyAsync()
    {
        try
        {
            var dt = DateTime.Now;
            var date = dt.ToString("yyyyMMdd");
            var enKey = date + "xiongdi@2022";

            var keyBytes = Encoding.Default.GetBytes(enKey);
            var hashBytes = MD5.HashData(keyBytes);
            var md5Str = BitConverter.ToString(hashBytes).Replace("-", "");

            var param = new JObject();
            param["client_secret"] = md5Str;

            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(param.ToString(), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(_sessUrl, content);
            var responseStr = await response.Content.ReadAsStringAsync();

            var joRet = JObject.Parse(responseStr);
            if (joRet["ok"]?.Value<bool>() == true)
            {
                _accessToken = joRet["data"]?["access_token"]?.ToString() ?? "";
                _appToken = joRet["data"]?["app_token"]?.ToString() ?? "";
                return !string.IsNullOrEmpty(_accessToken) && !string.IsNullOrEmpty(_appToken);
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 客户端登录
    /// </summary>
    public async Task<EmpTechGenericityResult<LoginItem>> LoginAsync(string userName, string password,
        ClientType clientType)
    {
        var data = new
        {
            username = userName,
            password = password,
            client_type = clientType,
            timestamp = GetTimeStamp()
        };
        var result = await CommandInvokeAsync<LoginItem>(101, data);
        if (result.Successed)
            _cacheToken = result!.Data!.token;
        return result;
    }

    /// <summary>
    /// 获取客户端信息
    /// </summary>
    public async Task<EmpTechGenericityResult<LoginItem>> GetClientInfoAsync()
    {
        var data = new { timestamp = GetTimeStamp() };
        return await CommandInvokeAsync<LoginItem>(110, data);
    }

    /// <summary>
    /// 提交照片给后台检测（Token版不含mp、sfrgqztg参数）
    /// </summary>
    public async Task<EmpTechGenericityResult<UploadItem>> UploadAsync(int std_id, string content_base64,
        string raw_content_base64, string sfzhm, string name, string strAcceptNo, int tj = 0,
        string tjyy = null)
    {
        var data = new
        {
            std_id = std_id,
            policy_id = std_id,
            content_base64 = content_base64,
            raw_content_base64 = raw_content_base64,
            tj = tj,
            tjyy = tjyy,
            sfzhm = sfzhm,
            name = name,
            timestamp = GetTimeStamp(),
            accept_no = strAcceptNo
        };
        var result = await CommandInvokeAsync<UploadItem>(106, data);
        if (result.Successed)
            _cachePhotoId = result.Data!.photo_id;
        return result;
    }

    /// <summary>
    /// 查询检测结果
    /// </summary>
    public async Task<EmpTechGenericityResult<PhotoQcItem>> QueryAsync(string photoId = "")
    {
        var data = new
        {
            photo_id = !string.IsNullOrEmpty(photoId) ? photoId : _cachePhotoId,
            timestamp = GetTimeStamp()
        };
        return await CommandInvokeAsync<PhotoQcItem>(107, data);
    }

    /// <summary>
    /// 确认检测结果
    /// </summary>
    public async Task<EmpTechResult> ConfirmResults(string photo_id)
    {
        var data = new
        {
            photo_id = photo_id,
            result_code = 0
        };
        return await CommandInvokeAsync(115, data);
    }

    private static int GetTimeStamp()
    {
        var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
        return Convert.ToInt32(ts.TotalSeconds);
    }

    /// <summary>
    /// 带会话密钥认证的API调用（无返回数据）
    /// </summary>
    private async Task<EmpTechResult> CommandInvokeAsync(int code, object data)
    {
        // 确保有会话密钥
        if (string.IsNullOrEmpty(_accessToken) || string.IsNullOrEmpty(_appToken))
        {
            if (!await GetSessionKeyAsync())
                return new EmpTechResult(false, "获取会话密钥失败");
        }

        var url = _baseUrl + "/pc/api?access_token=" + _accessToken + "&app_token=" + _appToken;
        var requestObj = new Dictionary<string, object>
        {
            ["code"] = code,
            ["params"] = data
        };

        try
        {
            using var client = _httpClientFactory.CreateClient();
            if (!string.IsNullOrEmpty(_cacheToken))
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_cacheToken}");
            var response = await client.PostAsJsonAsync(url, requestObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            var jo = JObject.Parse(responseStr);
            var isOk = jo["ok"].Value<bool>();
            return isOk
                ? new EmpTechResult()
                : new EmpTechResult(false, jo["message"].Value<string>());
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("500"))
        {
            // 500错误时清除会话密钥并重试一次
            _accessToken = "";
            _appToken = "";
            if (await GetSessionKeyAsync())
            {
                url = _baseUrl + "/pc/api?access_token=" + _accessToken + "&app_token=" + _appToken;
                using var client2 = _httpClientFactory.CreateClient();
                if (!string.IsNullOrEmpty(_cacheToken))
                    client2.DefaultRequestHeaders.Add("Authorization", $"Bearer {_cacheToken}");
                var response2 = await client2.PostAsJsonAsync(url, requestObj);
                response2.EnsureSuccessStatusCode();
                var responseStr2 = await response2.Content.ReadAsStringAsync();
                var jo2 = JObject.Parse(responseStr2);
                var isOk2 = jo2["ok"].Value<bool>();
                return isOk2
                    ? new EmpTechResult()
                    : new EmpTechResult(false, jo2["message"].Value<string>());
            }

            return new EmpTechResult(false, "获取会话密钥失败(重试)");
        }
    }

    /// <summary>
    /// 带会话密钥认证的API调用（有返回数据）
    /// </summary>
    private async Task<EmpTechGenericityResult<T>> CommandInvokeAsync<T>(int code, object data)
    {
        // 确保有会话密钥
        if (string.IsNullOrEmpty(_accessToken) || string.IsNullOrEmpty(_appToken))
        {
            if (!await GetSessionKeyAsync())
                return new EmpTechGenericityResult<T>(false, "获取会话密钥失败");
        }

        var url = _baseUrl + "/pc/api?access_token=" + _accessToken + "&app_token=" + _appToken;
        var requestObj = new Dictionary<string, object>
        {
            ["code"] = code,
            ["params"] = data
        };

        try
        {
            using var client = _httpClientFactory.CreateClient();
            if (!string.IsNullOrEmpty(_cacheToken))
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_cacheToken}");
            var response = await client.PostAsJsonAsync(url, requestObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            var jo = JObject.Parse(responseStr);
            var isOk = jo["ok"].Value<bool>();
            return isOk
                ? new EmpTechGenericityResult<T>(true, "",
                    JsonConvert.DeserializeObject<T>(jo["data"].ToString()))
                : new EmpTechGenericityResult<T>(false, jo["message"].Value<string>());
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("500"))
        {
            // 500错误时清除会话密钥并重试一次
            _accessToken = "";
            _appToken = "";
            if (await GetSessionKeyAsync())
            {
                url = _baseUrl + "/pc/api?access_token=" + _accessToken + "&app_token=" + _appToken;
                using var client2 = _httpClientFactory.CreateClient();
                if (!string.IsNullOrEmpty(_cacheToken))
                    client2.DefaultRequestHeaders.Add("Authorization", $"Bearer {_cacheToken}");
                var response2 = await client2.PostAsJsonAsync(url, requestObj);
                response2.EnsureSuccessStatusCode();
                var responseStr2 = await response2.Content.ReadAsStringAsync();
                var jo2 = JObject.Parse(responseStr2);
                var isOk2 = jo2["ok"].Value<bool>();
                return isOk2
                    ? new EmpTechGenericityResult<T>(true, "",
                        JsonConvert.DeserializeObject<T>(jo2["data"].ToString()))
                    : new EmpTechGenericityResult<T>(false, jo2["message"].Value<string>());
            }

            return new EmpTechGenericityResult<T>(false, "获取会话密钥失败(重试)");
        }
    }
}
