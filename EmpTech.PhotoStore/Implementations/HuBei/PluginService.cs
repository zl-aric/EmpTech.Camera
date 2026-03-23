using System.Net.Http.Json;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.HuBei;

/// <summary>
/// 湖北天创照片检测"/// 上传/sysuser/user_uploadphotojk.action，查询从 /sysuser/user_getjieguojk.action
/// </summary>
[PluginMetadata(
    name: "HuBeiPlugin",
    version: "1.24.0301.1",
    description: "湖北天创照片检测",
    functions: [PluginConstants.UploadPhotoFunc, PluginConstants.QueryPhotoFunc],
    photoTypes: [])]
public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;

    /// <summary>
    /// 上传成功后获取到的受理号（identityid），用于后续查询
    /// </summary>
    private string _lastIdentityId = "";

    /// <summary>
    /// 上次上传的身份证号（用于下载照片时命名）
    /// </summary>
    private string _lastIdCardNo = "";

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
            PluginConstants.QueryPhotoFunc => await QueryPhotoAsync(),
            _ => throw new NotImplementedException($"{this.PluginMetadata.Description}不支持{func}"),
        };
    }

    public async Task<EmpTechResult> UploadPhotoAsync(UploadPhotoArgs? args)
    {
        _lastIdentityId = "";
        _lastIdCardNo = "";
        try
        {
            var requestObj = new JObject
            {
                ["username"] = this._option.CurrentValue.User,
                ["password"] = this._option.CurrentValue.Password,
                ["image"] = PluginConstants.ConvertImageToBase64(args!.PhotoPath),
                ["sfzh"] = args.IdCardNo
            };

            Logger.LogDebug("{PluginDescription}照片上传参数：idCardNo={idCardNo}", this.PluginMetadata.Description, args.IdCardNo);

            var uploadUrl = this._option.CurrentValue.Ip.TrimEnd('/') + "/sysuser/user_uploadphotojk.action";
            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var response = await client.PostAsJsonAsync(uploadUrl, requestObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogDebug("{PluginDescription}照片上传返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            var responseObj = JObject.Parse(responseStr);
            var result = responseObj["result"]?.ToString();
            if (result == "00")
            {
                _lastIdentityId = responseObj["identityid"]?.ToString() ?? "";
                _lastIdCardNo = args.IdCardNo;
                return new EmpTechResult(true);
            }

            var errorMsg = result switch
            {
                "01" => "用户名或密码输入有误或身份证号为",
                "02" => "传入图片为空",
                "03" => "图片格式异常或不是图",
                "04" => "图片不能大于10M",
                _ => $"照片上传异常，错误码：{result}"
            };
            var message = $"{this.PluginMetadata.Description}{errorMsg}";
            this.Logger.LogWarning(message);
            return new EmpTechResult(false, message);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    public async Task<EmpTechResult> QueryPhotoAsync()
    {
        try
        {
            if (string.IsNullOrEmpty(_lastIdentityId))
                return new EmpTechResult(false, "未查询到照片检测结果，请先上传照片");

            var requestObj = new JObject
            {
                ["username"] = this._option.CurrentValue.User,
                ["password"] = this._option.CurrentValue.Password,
                ["identityid"] = _lastIdentityId
            };

            var queryUrl = this._option.CurrentValue.Ip.TrimEnd('/') + "/sysuser/user_getjieguojk.action";
            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var response = await client.PostAsJsonAsync(queryUrl, requestObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogDebug("{PluginDescription}照片查询返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            var responseObj = JObject.Parse(responseStr);
            var result = responseObj["result"]?.ToString();
            var detectResult = new DetectModel();

            switch (result)
            {
                case "00":
                    detectResult.DetectType = DetectType.OK;
                    detectResult.PhotoReceiveNumber = _lastIdentityId;

                    // 如果配置了下载质检后照
                    if (this._option.CurrentValue.DownloadPSPhoto == "1" &&
                        !string.IsNullOrEmpty(this._option.CurrentValue.DownloadSavePath))
                    {
                        var downloadPath = await TryDownloadPhotoAsync(_lastIdentityId, _lastIdCardNo);
                        if (!string.IsNullOrEmpty(downloadPath))
                        {
                            detectResult.UsePltPhoto = true;
                            detectResult.PhotoReceivePath = downloadPath;
                        }
                    }

                    return new EmpTechGenericityResult<DetectModel>(true, "照片检测合格", detectResult);

                case "03":
                case "04":
                    detectResult.DetectType = DetectType.Detecting;
                    return new EmpTechGenericityResult<DetectModel>(true, "检测中", detectResult);

                case "05":
                    detectResult.DetectType = DetectType.NG;
                    detectResult.Message = responseObj["reason"]?.ToString() ?? "照片质量检测不合格";
                    return new EmpTechGenericityResult<DetectModel>(true, detectResult.Message, detectResult);

                case "01":
                    detectResult.DetectType = DetectType.NG;
                    detectResult.Message = "用户名或密码有误";
                    return new EmpTechGenericityResult<DetectModel>(false, detectResult.Message, detectResult);

                case "02":
                    detectResult.DetectType = DetectType.NG;
                    detectResult.Message = "传入受理号为空或受理号有误";
                    return new EmpTechGenericityResult<DetectModel>(false, detectResult.Message, detectResult);

                default:
                    detectResult.DetectType = DetectType.NG;
                    detectResult.Message = $"未知结果码：{result}";
                    return new EmpTechGenericityResult<DetectModel>(false, detectResult.Message, detectResult);
            }
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}查询检测结果异常：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    /// <summary>
    /// <summary>
    /// 尝试下载质检后照
    /// </summary>
    private async Task<string> TryDownloadPhotoAsync(string identityId, string idCardNo)
    {
        try
        {
            var requestObj = new JObject
            {
                ["username"] = this._option.CurrentValue.User,
                ["password"] = this._option.CurrentValue.Password,
                ["identityid"] = identityId
            };

            var downloadUrl = this._option.CurrentValue.Ip.TrimEnd('/') + "/sysuser/user_getphotojk.action";
            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var response = await client.PostAsJsonAsync(downloadUrl, requestObj);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();

            var responseObj = JObject.Parse(responseStr);
            if (responseObj["result"]?.ToString() == "00")
            {
                var imageBase64 = responseObj["image"]?.ToString();
                if (!string.IsNullOrEmpty(imageBase64))
                {
                    var savePath = System.IO.Path.Combine(this._option.CurrentValue.DownloadSavePath, idCardNo + ".jpg");
                    PluginConstants.SaveBase64AsImage(imageBase64, savePath);
                    Logger.LogDebug("{PluginDescription}质检照片下载成功：{savePath}", this.PluginMetadata.Description, savePath);
                    return savePath;
                }
            }
        }
        catch (Exception ex)
        {
            Logger.LogWarning("{PluginDescription}质检照片下载失败：{ex}", this.PluginMetadata.Description, ex.Message);
        }

        return "";
    }
}
