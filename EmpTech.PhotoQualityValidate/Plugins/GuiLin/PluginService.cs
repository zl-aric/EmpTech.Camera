using System.Text;
using System.Web;
using EmpTech.Core;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Polly;
using Polly.Retry;

namespace EmpTech.QualityValidate.Plugins.GuiLin;

/// <summary>
/// 桂林质检平台插件
/// 身份证照片走桂林本地质检平台，其他类型转发给 XDPlugin 处理
/// </summary>
[PluginMetadata(
    name: "GuiLinPlugin",
    version: "1.24.0425.1",
    description: "桂林质检平台",
    photoTypes: ["ExitAndEntry", "ExitAndEntry_Blue", "IDCard", "ExitAndEntry_Reentry", "ExitAndEntry_Foreigner", "DriverLicense"])]
public class PluginService : IPhotoQualityValidate
{
    private readonly IPhotoQualityValidate? _xdPlugin;
    private readonly IOptionsMonitor<PluginOption> _option;
    private string _fileId = "";
    private string _uploadOrgPhoto = "";
    private string _uploadCropPhoto = "";

    public PluginService(
        IServiceProvider serviceProvider,
        ILogger<PluginService> logger,
        IHttpClientFactory factory,
        IOptionsMonitor<PluginOption> option)
    {
        _xdPlugin = serviceProvider.GetKeyedService<IPhotoQualityValidate>("XDPlugin");
        Logger = logger;
        HttpClientFactory = factory;
        _option = option;
    }

    public IHttpClientFactory HttpClientFactory { get; init; }
    public ILogger Logger { get; init; }
    public PluginMetadata PluginMetadata => IPhotoQualityValidate.GetMetadata<PluginService>();

    public async Task<EmpTechGenericityResult<DetectModel>> ValidateAsync(ValidateArgs args)
    {
        // 非身份证类型转发给 XDPlugin
        if (args.PhotoType != "IDCard")
        {
            if (_xdPlugin == null)
                return new EmpTechGenericityResult<DetectModel>(false, "XDPlugin未注册");
            return await _xdPlugin.ValidateAsync(args);
        }

        var uploadResult = await UploadPhotoAsync(args);
        if (!uploadResult.Successed)
            return uploadResult;

        var queryResult = await QueryPhotoAsync(args);
        return queryResult;
    }

    public async Task<EmpTechResult> ForceThroughAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<EmpTechResult> ConfirmAsync()
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// 查询照片状态，带重试策略
    /// </summary>
    public async Task<EmpTechGenericityResult<DetectModel>> QueryPhotoAsync(ValidateArgs args)
    {
        var retryPolicy = new ResiliencePipelineBuilder<EmpTechGenericityResult<DetectModel>>()
            .AddRetry(new RetryStrategyOptions<EmpTechGenericityResult<DetectModel>>
            {
                MaxRetryAttempts = _option.CurrentValue.QueryMaxTimes,
                Delay = TimeSpan.FromMilliseconds(_option.CurrentValue.Interval),
                BackoffType = DelayBackoffType.Constant,
                ShouldHandle = new PredicateBuilder<EmpTechGenericityResult<DetectModel>>()
                    .HandleResult(r => ShouldRetry(r)),
                OnRetry = retryArguments =>
                {
                    Logger.LogDebug("{PluginDescription}照片查询第 {Attempt} 次重试",
                        PluginMetadata.Description, retryArguments.AttemptNumber + 1);
                    return ValueTask.CompletedTask;
                }
            })
            .Build();

        try
        {
            return await retryPolicy.ExecuteAsync(async _ => await DoQueryPhotoAsync(args), CancellationToken.None);
        }
        catch (Exception e)
        {
            var message = $"{PluginMetadata.Description}照片查询失败,错误明细:{e}";
            Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }

    private static bool ShouldRetry(EmpTechGenericityResult<DetectModel> result)
    {
        if (result.Successed)
            return false;
        return result.Data?.DetectType == DetectType.Detecting;
    }

    private async Task<EmpTechGenericityResult<DetectModel>> DoQueryPhotoAsync(ValidateArgs args)
    {
        var joArgs = new JObject { ["ACTION"] = "QUERY_STATE" };
        var joParams = new JObject
        {
            ["UID"] = _option.CurrentValue.UID,
            ["DID"] = _option.CurrentValue.DID,
            ["PWD"] = _option.CurrentValue.PWD,
            ["FILE_ID"] = _fileId
        };

        joArgs["DATA"] = joParams;
        var Args = new JObject { ["json"] = HttpUtility.UrlEncode(joArgs.ToString()) };
        var strArgs = JsonConvert.SerializeObject(Args);

        var client = HttpClientFactory.CreateClient(PluginMetadata.Name);
        using var content = new StringContent(strArgs, Encoding.UTF8, "application/x-www-form-urlencoded");
        using var response = await client.PostAsync(_option.CurrentValue.QueryUrl, content);
        response.EnsureSuccessStatusCode();
        var responseResult = await response.Content.ReadAsStringAsync();

        Logger.LogDebug("{PluginDescription}照片查询返回结果：{responseResult}",
            PluginMetadata.Description, responseResult);

        var joRet = (JObject)JsonConvert.DeserializeObject(responseResult)!;
        var result = new DetectModel();

        if (joRet["RESULT"]?.ToString() == "0")
        {
            var FILE_STATE = joRet["DATA"]?["FILE_STATE"]?.ToString() ?? "";
            var errMsg = joRet["DATA"]?["ERROR_MSG"]?.ToString() ?? "";
            var sMsg = joRet["DATA"]?["S_MSG"]?.ToString() ?? "";

            switch (FILE_STATE)
            {
                case "-1":
                    result.DetectType = DetectType.NG;
                    SaveFailedPhoto(errMsg);
                    return new EmpTechGenericityResult<DetectModel>(false, errMsg, result);
                case "5":
                    result.DetectType = DetectType.NG;
                    SaveFailedPhoto(errMsg);
                    return new EmpTechGenericityResult<DetectModel>(false, $"机检不合格 {sMsg}", result);
                case "0":
                    result.DetectType = DetectType.Detecting;
                    return new EmpTechGenericityResult<DetectModel>(false, "检测中", result);
                case "9":
                    result.DetectType = DetectType.OK;
                    result.UsePltCode = true;
                    result.PhotoReceiveNumber = "";
                    if (_option.CurrentValue.EnableDownloadPhoto)
                    {
                        var downloadResult = await DownloadPhotoAsync(args, joArgs, result);
                        if (!downloadResult.Successed)
                            return downloadResult;
                        result = downloadResult.Data!;
                    }
                    else
                    {
                        result.UsePltPhoto = false;
                    }
                    return new EmpTechGenericityResult<DetectModel>(true, "照片检测通过", result);
                default:
                    result.DetectType = DetectType.Detecting;
                    return new EmpTechGenericityResult<DetectModel>(false, errMsg, result);
            }
        }

        var msg = joRet["MSG"]?.ToString() ?? "";
        return new EmpTechGenericityResult<DetectModel>(false, msg, result);
    }

    private async Task<EmpTechGenericityResult<DetectModel>> DownloadPhotoAsync(
        ValidateArgs args, JObject joArgs, DetectModel result)
    {
        joArgs["ACTION"] = "DOWN_LOAD_RESULT_IMAGE";
        var argsStr = JsonConvert.SerializeObject(joArgs);
        var downloadStr = $"json={HttpUtility.UrlEncode(argsStr)}";
        var downLoadPath = Path.Combine(_option.CurrentValue.DownloadPhotoPath, args.DocumentNo + ".jpg");

        Logger.LogDebug("{PluginDescription}照片下载参数：{downloadStr},下载完整路径:{fullPath}",
            PluginMetadata.Description, downloadStr, downLoadPath);

        var client = HttpClientFactory.CreateClient(PluginMetadata.Name);
        using var downLoadContent = new StringContent(downloadStr, Encoding.UTF8, "application/x-www-form-urlencoded");
        using var downLoadResponse = await client.PostAsync(_option.CurrentValue.QueryUrl, downLoadContent);
        downLoadResponse.EnsureSuccessStatusCode();
        var downLoadResponseStr = await downLoadResponse.Content.ReadAsStringAsync();

        var downLoadObj = (JObject)JsonConvert.DeserializeObject(downLoadResponseStr)!;
        if (downLoadObj["RESULT"]?.ToString() == "0")
        {
            var FILE_STATE = downLoadObj["DATA"]?["FILE_STATE"]?.ToString() ?? "";
            if (FILE_STATE == "9")
            {
                var base64Img = downLoadObj["DATA"]?["FILE_BASE_INFOR"]?.ToString() ?? "";
                PluginConstants.SaveBase64AsImage(base64Img, downLoadPath);
                result.UsePltPhoto = true;
                result.PhotoReceivePath = downLoadPath;

                // 上传到 XD 平台
                if (_xdPlugin != null)
                {
                    var uploadXdResult = await _xdPlugin.ValidateAsync(args);
                    if (!uploadXdResult.Successed)
                    {
                        result.DetectType = DetectType.NG;
                        return new EmpTechGenericityResult<DetectModel>(false, uploadXdResult.ErrorMessage, result);
                    }

                    // 查询 XD 平台结果
                    for (int i = 0; i < 10; i++)
                    {
                        await Task.Delay(1000);
                        var queryXdResult = await _xdPlugin.ValidateAsync(args);
                        if (queryXdResult.Successed && queryXdResult.Data?.DetectType == DetectType.OK)
                        {
                            if (queryXdResult.Data.UsePltCode)
                                result.PhotoReceiveNumber = queryXdResult.Data.PhotoReceiveNumber;
                            break;
                        }
                        if (queryXdResult.Data?.DetectType == DetectType.NG)
                            return queryXdResult;
                    }
                }
                return new EmpTechGenericityResult<DetectModel>(true, "", result);
            }
            return new EmpTechGenericityResult<DetectModel>(false,
                $"下载照片出错:{downLoadObj["DATA"]?["ERROR_MSG"]}", result);
        }
        return new EmpTechGenericityResult<DetectModel>(false, $"下载照片出错:{downLoadObj["MSG"]}", result);
    }

    private async Task<EmpTechGenericityResult<DetectModel>> UploadPhotoAsync(ValidateArgs args)
    {
        try
        {
            _uploadOrgPhoto = args.OrigPhotoPath ?? "";
            _uploadCropPhoto = args.PhotoPath ?? "";

            var joArgs = new JObject { ["ACTION"] = "UPLOAD" };
            var joParams = new JObject
            {
                ["UID"] = _option.CurrentValue.UID,
                ["DID"] = _option.CurrentValue.DID,
                ["PWD"] = _option.CurrentValue.PWD,
                ["USE_TYPE"] = args.PhotoType switch
                {
                    "IDCard" => "0",
                    "ExitAndEntry" or "ExitAndEntry_Reentry" or "ExitAndEntry_Foreigner" => "2",
                    _ => "1"
                },
                ["SFZHM"] = args.DocumentNo,
                ["PHONE"] = "",
                ["FILE_NAME"] = args.DocumentNo + ".jpg",
                ["FILE_BASE_INFOR"] = PluginConstants.ConvertImageToJpegBase64(args.OrigPhotoPath),
                ["FILE_RESULT_BASE_INFOR"] = PluginConstants.ConvertImageToBase64(args.PhotoPath),
            };
            joArgs["DATA"] = joParams;

            var Args = new JObject { ["json"] = HttpUtility.UrlEncode(joArgs.ToString()) };
            var strArgs = JsonConvert.SerializeObject(Args);
            var client = HttpClientFactory.CreateClient(PluginMetadata.Name);
            using var content = new StringContent(strArgs, Encoding.UTF8, "application/x-www-form-urlencoded");
            using var response = await client.PostAsync(_option.CurrentValue.Url, content);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();

            Logger.LogDebug("{PluginDescription}照片上传返回结果：{strCheckResult}",
                PluginMetadata.Description, result);

            var joRet = (JObject)JsonConvert.DeserializeObject(result)!;
            if (joRet["RESULT"]?.ToString() == "0")
            {
                _fileId = joRet["DATA"]?["FILE_ID"]?.ToString() ?? "";
                return new EmpTechGenericityResult<DetectModel>(true);
            }

            var message = $"{PluginMetadata.Description}照片上传失败,错误{joRet["RESULT"]},错误明细:{joRet["MSG"]}";
            Logger.LogWarning(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
        catch (Exception ex)
        {
            var message = $"{PluginMetadata.Description}照片上传失败,错误明细:{ex}";
            Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }

    private void SaveFailedPhoto(string errMsg)
    {
        if (!_option.CurrentValue.EnableSaveFailedPhoto) return;
        var savePath = "D:\\spc_photos\\GLERROR\\" + DateTime.Now.ToString("yyyyMMdd");
        var orgPath = savePath + "\\Org\\";
        var cropPath = savePath + "\\Crop\\";
        if (!Directory.Exists(orgPath)) Directory.CreateDirectory(orgPath);
        if (!Directory.Exists(cropPath)) Directory.CreateDirectory(cropPath);

        var orgFile = orgPath + _fileId + "_" + errMsg + ".jpg";
        var cropFile = cropPath + _fileId + "_" + errMsg + ".jpg";
        if (File.Exists(_uploadOrgPhoto)) File.Copy(_uploadOrgPhoto, orgFile, true);
        if (File.Exists(_uploadCropPhoto)) File.Copy(_uploadCropPhoto, cropFile, true);
    }
}
