using System.Security.Cryptography;
using System.Text;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.QingDaoOld;

/// <summary>
/// 青岛统一照片库（旧版）
/// REST JSON 接口，直接登录获取 Token（无 SesUrl），然后上传（code=502）
/// 401 时自动重新 Login，481 时重试
/// </summary>
[PluginMetadata(
    name: "QingDaoUnitePhotoOldStore",
    version: "1.21.1101.1",
    description: "青岛统一照片库（旧版）",
    functions: [PluginConstants.UploadPhotoFunc],
    photoTypes: [])]
public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;

    private string _loginToken = "";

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
    /// 调用青岛旧版接口，自动处理 Token 刷新
    /// </summary>
    private async Task<JToken?> CallApiAsync(string param, bool isRetry = false)
    {
        var option = this._option.CurrentValue;

        if (string.IsNullOrEmpty(_loginToken) || isRetry)
        {
            if (!await LoginAsync()) return null;
        }

        var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
        client.Timeout = TimeSpan.FromSeconds(60);

        var content = new StringContent(param, Encoding.UTF8, "application/json");
        content.Headers.Add("Authorization", _loginToken);

        try
        {
            using var response = await client.PostAsync(option.Url, content);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return await CallApiAsync(param, true);

            if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                var errBody = await response.Content.ReadAsStringAsync();
                Logger.LogWarning("{PluginDescription}500响应：{body}", this.PluginMetadata.Description, errBody);
                try
                {
                    var joErr = (JObject)JsonConvert.DeserializeObject(errBody)!;
                    if (joErr["status"]?.ToString() == "481")
                        return await CallApiAsync(param, true);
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
    /// 登录获取 token（code=501），密码使用 MD5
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

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            var content = new StringContent(JsonConvert.SerializeObject(joInput), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(option.Url, content);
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
