using System.Security.Cryptography;
using System.Text;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.QingDao;

/// <summary>
/// 青岛统一照片库（新版）
/// REST JSON 接口，需先获取 SessionKey（code=502），再登录获取 Token，然后上传（code=502/505）
/// 401 时自动重新 Login，481 时重置 SessionKey
/// </summary>
[PluginMetadata(
    name: "QingDaoUnitePhotoStore",
    version: "1.22.0601.1",
    description: "青岛统一照片库",
    functions: [PluginConstants.UploadPhotoFunc],
    photoTypes: [])]
public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;

    private string _accessToken = "";
    private string _appToken = "";
    private string _loginToken = "";

    private readonly SemaphoreSlim _tokenLock = new(1, 1);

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

            Logger.LogInformation("{PluginDescription}上传质检照片（code=502），idCard={id}", this.PluginMetadata.Description, args.IdCardNo);

            var joInput = new JObject
            {
                ["code"] = "502",
                ["params"] = new JObject
                {
                    ["purpose_type"] = args.PurposeType,
                    ["image_base64"] = base64Photo,
                    ["tj"] = 0,
                    ["tjyy"] = "",
                    ["name"] = args.Name ?? "",
                    ["sfzhm"] = args.IdCardNo,
                    ["accept_no"] = ""
                }
            };

            var result = await CallApiAsync(JsonConvert.SerializeObject(joInput));
            if (result == null)
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}上传失败");

            Logger.LogInformation("{PluginDescription}照片上传成功", this.PluginMetadata.Description);
            return new EmpTechResult(true, "照片上传成功");
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    /// <summary>
    /// 调用青岛统一接口，自动处理 Token 刷新
    /// </summary>
    private async Task<JToken?> CallApiAsync(string param, bool isRetry = false)
    {
        var option = this._option.CurrentValue;

        if (string.IsNullOrEmpty(_accessToken) || string.IsNullOrEmpty(_appToken))
        {
            if (!await GetSessionKeyAsync()) return null;
        }

        if (string.IsNullOrEmpty(_loginToken) || isRetry)
        {
            if (!await LoginAsync()) return null;
        }

        var url = $"{option.Url}?access_token={_accessToken}&app_token={_appToken}";
        var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
        client.Timeout = TimeSpan.FromSeconds(60);

        var content = new StringContent(param, Encoding.UTF8, "application/json");
        content.Headers.Add("Authorization", _loginToken);

        try
        {
            using var response = await client.PostAsync(url, content);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                // 401 重新登录
                return await CallApiAsync(param, true);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                // 500 检查是否 481（Token 过期）
                var errBody = await response.Content.ReadAsStringAsync();
                Logger.LogWarning("{PluginDescription}500响应：{body}", this.PluginMetadata.Description, errBody);
                try
                {
                    var joErr = (JObject)JsonConvert.DeserializeObject(errBody)!;
                    if (joErr["status"]?.ToString() == "481")
                    {
                        _accessToken = "";
                        _appToken = "";
                        return await CallApiAsync(param, true);
                    }
                }
                catch { }
                return null;
            }

            response.EnsureSuccessStatusCode();
            var strRet = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}接口返回：{ret}", this.PluginMetadata.Description, strRet);

            var joRet = (JObject)JsonConvert.DeserializeObject(strRet)!;
            if (joRet.ContainsKey("ok") && joRet["ok"]!.Value<bool>())
                return joRet["data"];

            Logger.LogWarning("{PluginDescription}接口返回失败：{msg}", this.PluginMetadata.Description, joRet["message"]);
            return null;
        }
        catch (Exception ex)
        {
            Logger.LogError("{PluginDescription}接口调用异常：{ex}", this.PluginMetadata.Description, ex.Message);
            return null;
        }
    }

    /// <summary>
    /// 获取 SessionKey（access_token + app_token）
    /// 使用 MD5(yyyyMMdd + "xiongdi@2022") 作为 client_secret
    /// </summary>
    private async Task<bool> GetSessionKeyAsync()
    {
        try
        {
            var option = this._option.CurrentValue;
            var date = DateTime.Now.ToString("yyyyMMdd");
            var enKey = date + "xiongdi@2022";
            using var md5 = MD5.Create();
            var hashBytes = md5.ComputeHash(Encoding.Default.GetBytes(enKey));
            var md5Str = BitConverter.ToString(hashBytes).Replace("-", "");

            var joParam = new JObject { ["client_secret"] = md5Str };

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            var content = new StringContent(JsonConvert.SerializeObject(joParam), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(option.SesUrl, content);
            response.EnsureSuccessStatusCode();
            var resInfo = await response.Content.ReadAsStringAsync();

            var joRet = (JObject)JsonConvert.DeserializeObject(resInfo)!;
            if (joRet["ok"]!.Value<bool>())
            {
                _accessToken = joRet["data"]!["access_token"]!.ToString();
                _appToken = joRet["data"]!["app_token"]!.ToString();
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            Logger.LogError("{PluginDescription}获取SessionKey失败：{ex}", this.PluginMetadata.Description, ex.Message);
            return false;
        }
    }

    /// <summary>
    /// 登录获取 token（code=501）
    /// 密码使用 MD5 哈希（小写十六进制）
    /// </summary>
    private async Task<bool> LoginAsync()
    {
        try
        {
            var option = this._option.CurrentValue;

            using var md5 = MD5.Create();
            var pwdBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(option.Password));
            var pwd = string.Concat(pwdBytes.Select(b => b.ToString("x2")));

            var joInput = new JObject
            {
                ["code"] = "501",
                ["params"] = new JObject
                {
                    ["username"] = option.UserName,
                    ["password"] = pwd
                }
            };

            var url = $"{option.Url}?access_token={_accessToken}&app_token={_appToken}";
            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            var content = new StringContent(JsonConvert.SerializeObject(joInput), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            var strRet = await response.Content.ReadAsStringAsync();

            var joRet = (JObject)JsonConvert.DeserializeObject(strRet)!;
            if (joRet.ContainsKey("ok") && joRet["ok"]!.Value<bool>())
            {
                _loginToken = joRet["data"]!["token"]!.ToString();
                return true;
            }

            Logger.LogWarning("{PluginDescription}登录失败：{msg}", this.PluginMetadata.Description, joRet["message"]);
            return false;
        }
        catch (Exception ex)
        {
            Logger.LogError("{PluginDescription}登录异常：{ex}", this.PluginMetadata.Description, ex.Message);
            return false;
        }
    }
}
