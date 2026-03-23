using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.ZhengZhou;

/// <summary>
/// 郑州出入境照片上传插件
/// OAuth2 密码模式获取 Token，Token 有效期内复用
/// 上传使用 form-urlencoded + MD5 签名（username+sfzh+(timestamp+20)）
/// </summary>
[PluginMetadata(
    name: "ZhengZhouPlugin",
    version: "1.24.0926.1",
    description: "郑州出入境照片上传插件",
    functions: [PluginConstants.UploadPhotoFunc, PluginConstants.UploadHCInfoFunc],
    photoTypes: [])]
public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;

    /// <summary>
    /// 缓存的 Access Token
    /// </summary>
    private string _token = "";

    /// <summary>
    /// Token 获取时间戳（秒）
    /// </summary>
    private long _tokenTimestamp = 0;

    /// <summary>
    /// Token 有效期（秒）
    /// </summary>
    private long _tokenExpiresIn = 3600;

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
            PluginConstants.UploadHCInfoFunc => await UploadHCInfoAsync(args as UploadHCInfoArgs),
            _ => throw new NotImplementedException($"{this.PluginMetadata.Description}不支持{func}"),
        };
    }

    public async Task<EmpTechResult> UploadPhotoAsync(UploadPhotoArgs? args)
    {
        try
        {
            var (ok, tokenMsg) = await EnsureTokenAsync();
            if (!ok)
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}获取授权失败：{tokenMsg}");

            var sfzh = args!.IdCardNo;
            var xm = args.IdCardName ?? "";
            var timestamp = GetUnixTimestamp();
            var sign = ComputeMd5Sign(this._option.CurrentValue.UserName, sfzh, timestamp);

            var formData = new List<KeyValuePair<string, string>>
            {
                new("SFZMHM", sfzh),
                new("XM", xm),
                new("username", this._option.CurrentValue.UserName),
                new("atmName", this._option.CurrentValue.DeviceNo),
                new("timestamp", timestamp.ToString()),
                new("sign", sign),
                new("zp", PluginConstants.ConvertImageToBase64(args.PhotoPath))
            };

            Logger.LogInformation("{PluginDescription}照片上传参数：idCardNo={idCardNo}", this.PluginMetadata.Description, sfzh);

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            using var response = await client.PostAsync(this._option.CurrentValue.UploadUrl,
                new FormUrlEncodedContent(formData));
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}照片上传返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            var joRet = JObject.Parse(responseStr);
            if (joRet["code"]?.ToString() != "200")
            {
                var errText = joRet["text"]?.ToString() ?? joRet["code"]?.ToString() ?? "未知错误";
                var message = $"{this.PluginMetadata.Description}照片上传失败：{errText}";
                this.Logger.LogWarning(message);
                return new EmpTechResult(false, message);
            }

            Logger.LogInformation("{PluginDescription}照片上传成功", this.PluginMetadata.Description);
            return new EmpTechResult(true);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    public async Task<EmpTechResult> UploadHCInfoAsync(UploadHCInfoArgs? args)
    {
        try
        {
            var (ok, tokenMsg) = await EnsureTokenAsync();
            if (!ok)
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}获取授权失败：{tokenMsg}");

            var sfzh = args!.IdCardNo;
            var xm = args.IdCardName ?? "";
            var timestamp = GetUnixTimestamp();
            var sign = ComputeMd5Sign(this._option.CurrentValue.UserName, sfzh, timestamp);

            var formData = new List<KeyValuePair<string, string>>
            {
                new("SFZMHM", sfzh),
                new("XM", xm),
                new("sqh", args.SerialNumber ?? ""),
                new("username", this._option.CurrentValue.UserName),
                new("atmName", this._option.CurrentValue.DeviceNo),
                new("timestamp", timestamp.ToString()),
                new("sign", sign)
            };

            Logger.LogInformation("{PluginDescription}换证信息上传参数：idCardNo={idCardNo}", this.PluginMetadata.Description, sfzh);

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            using var response = await client.PostAsync(this._option.CurrentValue.UploadHCUrl,
                new FormUrlEncodedContent(formData));
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}换证信息上传返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            var joRet = JObject.Parse(responseStr);
            if (joRet["code"]?.ToString() != "200")
            {
                var errText = joRet["text"]?.ToString() ?? joRet["code"]?.ToString() ?? "未知错误";
                var message = $"{this.PluginMetadata.Description}换证信息上传失败：{errText}";
                this.Logger.LogWarning(message);
                return new EmpTechResult(false, message);
            }

            Logger.LogInformation("{PluginDescription}换证信息上传成功", this.PluginMetadata.Description);
            return new EmpTechResult(true);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}换证信息上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    /// <summary>
    /// 确保 Token 有效（有效期内复用，否则重新获取）
    /// </summary>
    private async Task<(bool, string)> EnsureTokenAsync()
    {
        var now = GetUnixTimestamp();
        if (!string.IsNullOrEmpty(_token) && _tokenTimestamp + _tokenExpiresIn > now)
        {
            Logger.LogInformation("{PluginDescription}Token 有效期内，复用", this.PluginMetadata.Description);
            return (true, "");
        }

        return await GetTokenAsync();
    }

    /// <summary>
    /// 使用 OAuth2 密码模式获取 Token
    /// </summary>
    private async Task<(bool, string)> GetTokenAsync()
    {
        try
        {
            var formData = new List<KeyValuePair<string, string>>
            {
                new("client_id", this._option.CurrentValue.ClientId),
                new("client_secret", this._option.CurrentValue.ClientSecret),
                new("grant_type", "password"),
                new("username", this._option.CurrentValue.UserName),
                new("password", this._option.CurrentValue.Password)
            };

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var response = await client.PostAsync(this._option.CurrentValue.TokenUrl,
                new FormUrlEncodedContent(formData));
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}获取Token返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            var jResult = (JObject)JsonConvert.DeserializeObject(responseStr);
            var code = jResult["code"]?.ToString();
            if (code == "200")
            {
                _token = jResult["dataObj"]?["accessToken"]?.ToString() ?? "";
                _tokenTimestamp = GetUnixTimestamp();
                _tokenExpiresIn = long.TryParse(jResult["dataObj"]?["expiresIn"]?.ToString(), out var exp) ? exp : 3600;
                return (true, "");
            }

            var errInfo = GetZZErrorInfo(code);
            Logger.LogWarning("{PluginDescription}获取Token失败：{errInfo}", this.PluginMetadata.Description, errInfo);
            return (false, errInfo);
        }
        catch (Exception ex)
        {
            Logger.LogError("{PluginDescription}获取Token异常：{ex}", this.PluginMetadata.Description, ex.Message);
            return (false, ex.Message);
        }
    }

    private static long GetUnixTimestamp()
    {
        return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
    }

    private static string ComputeMd5Sign(string username, string sfzh, long timestamp)
    {
        var raw = username + sfzh + (timestamp + 20).ToString();
        var bytes = MD5.HashData(Encoding.UTF8.GetBytes(raw));
        return BitConverter.ToString(bytes).Replace("-", "").ToLower();
    }

    private static string GetZZErrorInfo(string code) => code switch
    {
        "301" => "参数有缺失",
        "302" => "Sign值/参数有误等",
        "303" => "该用户无权在该时间段访问接口",
        "305" => "token已过期，请重新获取",
        "306" => "该用户无访问此接口权限",
        "401" => "数据库访问失败",
        "402" => "查无数据",
        "403" => "token值或username值有误",
        _ => $"错误代码：{code}"
    };
}
