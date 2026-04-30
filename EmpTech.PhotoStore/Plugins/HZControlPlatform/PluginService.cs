using System.Net.Http.Headers;
using System.Net.Http.Json;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Plugins.HZControlPlatform;

/// <summary>
/// 户政管控平台上传接口
/// 先登录获Token（PY001），再上传照片（PY025/// </summary>
[PluginMetadata(
    name: PluginConstants.HZControlPlatformPlugin,
    version: "1.21.0106.1",
    description: "户政管控平台上传接口",
    photoTypes: ["IDCard"])]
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

    public async Task<EmpTechResult> UploadAsync(UploadArgs args)
    {
        return await UploadPhotoAsync(args);
    }
    
    public async Task<EmpTechResult> UploadPhotoAsync(UploadArgs? args)
    {
        try
        {
            Logger.LogDebug("{PluginDescription}开始登录", this.PluginMetadata.Description);
            var token = await LoginAsync();
            if (string.IsNullOrEmpty(token))
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}管控平台登录失败，请检查网络是否异常或用户配置是否正确");

            Logger.LogDebug("{PluginDescription}登录成功", this.PluginMetadata.Description);

            var joContent = new JObject
            {
                ["idCardNo"] = args!.DocumentNo,
                ["photoSign"] = "1",
                ["deviceNo"] = this._option.CurrentValue.User,
                ["tenantId"] = this._option.CurrentValue.TenantId,
                ["img"] = PluginConstants.ConvertImageToBase64(args.PhotoPath)
            };

            var joParams = new JObject
            {
                ["url_path"] = this._option.CurrentValue.TransfersUrl,
                ["type"] = "POST",
                ["params_json"] = joContent
            };

            var joArgs = new JObject
            {
                ["code"] = "PY025",
                ["params"] = joParams
            };

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);
            using var response = await client.PostAsJsonAsync(this._option.CurrentValue.Url, joArgs);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogDebug("{PluginDescription}照片上传返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            var joRet = (JObject)JsonConvert.DeserializeObject(responseStr);
            if (joRet["result_code"]?.ToString() == "0")
            {
                var msg = joRet["data"]?["msg"]?.ToString() ?? "";
                if (joRet["data"]?["code"]?.ToString() == "200")
                {
                    var photoReceiveNumber = joRet["data"]?["data"]?["photocode"]?.ToString() ?? "";
                    Logger.LogDebug("{PluginDescription}照片上传成功，photoReceiveNumber={pn}",
                        this.PluginMetadata.Description, photoReceiveNumber);
                    return new EmpTechGenericityResult<JObject>(true, msg, new JObject { ["PhotoReceiveNumber"] = photoReceiveNumber });
                }
                return new EmpTechResult(false, msg);
            }
            else
            {
                var msg = joRet["result_msg"]?.ToString() ?? "上传失败";
                var message = $"{this.PluginMetadata.Description}照片上传失败：{msg}";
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
    /// 登录获取 Token（PY001    /// </summary>
    private async Task<string> LoginAsync()
    {
        try
        {
            var joArgs = new JObject
            {
                ["code"] = "PY001",
                ["params"] = new JObject
                {
                    ["device_sn"] = this._option.CurrentValue.User,
                    ["password"] = this._option.CurrentValue.Password
                }
            };

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var response = await client.PostAsJsonAsync(this._option.CurrentValue.Url, joArgs);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            var joRet = (JObject)JsonConvert.DeserializeObject(responseStr);
            if (joRet["result_code"]?.ToString() == "0")
            {
                return joRet["data"]?["token"]?.ToString() ?? "";
            }

            Logger.LogWarning("{PluginDescription}登录失败，result_code={code}", this.PluginMetadata.Description, joRet["result_code"]);
            return "";
        }
        catch (Exception ex)
        {
            Logger.LogError("{PluginDescription}登录异常：{ex}", this.PluginMetadata.Description, ex.Message);
            return "";
        }
    }
}

