using System.Text;
using EmpTech.Core;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.QualityValidate.Plugins.ChengDu;

/// <summary>
/// 成都人工审核平台插件
/// </summary>
[PluginMetadata(
    name: PluginConstants.ChengDuPlugin,
    version: "1.0.0.0",
    description: "成都人工审核平台",
    photoTypes: [])]
public class PluginService : IPhotoQualityValidate
{
    private readonly IOptionsMonitor<PluginOption> _option;

    public PluginService(ILogger<PluginService> logger, IHttpClientFactory factory,
        IOptionsMonitor<PluginOption> option)
    {
        Logger = logger;
        HttpClientFactory = factory;
        _option = option;
    }

    public IHttpClientFactory HttpClientFactory { get; init; }
    public ILogger Logger { get; init; }
    public PluginMetadata PluginMetadata => IPhotoQualityValidate.GetMetadata<PluginService>();

    public async Task<EmpTechGenericityResult<DetectModel>> ValidateAsync(ValidateArgs args)
    {
        try
        {
            Logger.LogInformation("开始人工审核照片, FileName={FileName}", args.PhotoPath);

            var filename = Path.GetFileName(args.PhotoPath);
            var imageBytes = await File.ReadAllBytesAsync(args.PhotoPath);
            var imageBase64Str = Convert.ToBase64String(imageBytes);

            var useType = args.PhotoType switch
            {
                "IDCard" => 0,
                "ExitAndEntry_Blue" => 1,
                "ExitAndEntry" or "ExitAndEntry_Reentry" or "ExitAndEntry_Foreigner" => 2,
                "DriverLicense" => 4,
                _ => 2
            };

            var fileId = await UploadAsync(filename, imageBase64Str, args.DocumentNo, useType);
            Logger.LogInformation("上传成功，FILE_ID={FileId}，开始轮询查询状态", fileId);
            var (success, content) = await QueryUntilCompleteAsync(fileId);
            Logger.LogInformation("人工审核完成，FileId={FileId}", fileId);

            var detectResult = new DetectModel();
            if (success)
            {
                var newPath = SaveBase64Image(content, _option.CurrentValue.StoragePath, fileId);
                detectResult.DetectType = DetectType.OK;
                detectResult.PhotoReceivePath = newPath;
                return new EmpTechGenericityResult<DetectModel>(true, "人工审核通过", detectResult);
            }
            else
            {
                detectResult.DetectType = DetectType.NG;
                return new EmpTechGenericityResult<DetectModel>(true, content, detectResult);
            }
        }
        catch (Exception ex)
        {
            var message = $"{PluginMetadata.Description}人工审核失败，错误明细:{ex}";
            Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }

    public Task<EmpTechResult> ForceThroughAsync()
    {
        Logger.LogWarning("成都人工审核平台不支持强制通过");
        return Task.FromResult(new EmpTechResult(false, "成都人工审核平台不支持强制通过"));
    }

    public Task<EmpTechResult> ConfirmAsync()
    {
        Logger.LogWarning("成都人工审核平台不支持确认操作");
        return Task.FromResult(new EmpTechResult(false, "成都人工审核平台不支持确认操作"));
    }

    private string EscapeJsonString(string value)
    {
        return value?.Replace("\\", "\\\\").Replace("\"", "\\\"") ?? "";
    }

    private async Task<string> UploadAsync(string fileName, string fileBaseInfo, string sfzhm, int useType)
    {
        var uploadClient = HttpClientFactory.CreateClient("ChengDu_Upload_Client");

        var jsonData = new JObject
        {
            ["ACTION"] = "UPLOAD",
            ["DATA"] = new JObject
            {
                ["UID"] = _option.CurrentValue.UserId,
                ["DID"] = _option.CurrentValue.DeviceId,
                ["PWD"] = _option.CurrentValue.Password,
                ["PEOPLE_TYPE"] = "R",
                ["USE_TYPE"] = useType,
                ["FILE_NAME"] = fileName,
                ["PAY_ID"] = "",
                ["SFZHM"] = sfzhm,
                ["PHONE"] = "",
                ["OPTION_INFOR"] = "CHINA",
                ["JUST_SEND_TO_SERVER"] = false,
                ["FILE_BASE_INFOR"] = fileBaseInfo,
                ["FILE_RESULT_BASE_INFOR"] = fileBaseInfo
            }
        }.ToString(Newtonsoft.Json.Formatting.None);

        string encodedJson = Uri.EscapeDataString(jsonData);
        string requestBody = $"json={encodedJson}";
        var content = new StringContent(requestBody, Encoding.UTF8, "application/x-www-form-urlencoded");

        HttpResponseMessage response;
        try
        {
            response = await uploadClient.PostAsync(_option.CurrentValue.Url, content);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "上传请求失败");
            throw new InvalidOperationException("上传请求失败", ex);
        }

        string uploadResultStr = await response.Content.ReadAsStringAsync();
        JObject uploadObj;

        try
        {
            uploadObj = JObject.Parse(uploadResultStr);
        }
        catch (Exception ex)
        {
            Logger.LogError("上传返回数据格式错误 无法进行Json解析: {Response}", uploadResultStr);
            throw new InvalidOperationException("上传返回数据格式错误", ex);
        }

        if (uploadObj["RESULT"]?.ToString() != "0")
        {
            Logger.LogError("上传返回错误，Result不为0: {Response}", uploadResultStr);
            var msg = uploadObj["MESSAGE"]?.ToString() ?? "上传失败";
            throw new InvalidOperationException($"上传失败: {msg}");
        }

        var fileId = uploadObj["DATA"]?["FILE_ID"]?.ToString();
        if (string.IsNullOrWhiteSpace(fileId))
        {
            Logger.LogError("上传响应未返回 FILE_ID: {Response}", uploadResultStr);
            throw new InvalidOperationException("上传响应未返回 FILE_ID");
        }

        return fileId;
    }

    private async Task<(bool result, string content)> QueryUntilCompleteAsync(string fileId)
    {
        var queryClient = HttpClientFactory.CreateClient("ChengDu_Query_Client");
        int attempt = 0;

        while (attempt < _option.CurrentValue.MaxQueryAttempts)
        {
            attempt++;
            await Task.Delay(_option.CurrentValue.QueryIntervalSeconds * 1000);

            Logger.LogInformation("第 {Attempt} 次查询人工审核状态, FILE_ID={FileId}", attempt, fileId);

            JObject queryObj;
            try
            {
                var queryJson = new JObject
                {
                    ["ACTION"] = "QUERY_STATE",
                    ["DATA"] = new JObject
                    {
                        ["UID"] = _option.CurrentValue.UserId,
                        ["DID"] = _option.CurrentValue.DeviceId,
                        ["PWD"] = _option.CurrentValue.Password,
                        ["FILE_ID"] = fileId
                    }
                }.ToString(Newtonsoft.Json.Formatting.None);

                string encodedJson = Uri.EscapeDataString(queryJson);
                string requestBody = $"json={encodedJson}";
                var content = new StringContent(requestBody, Encoding.UTF8, "application/x-www-form-urlencoded");

                var response = await queryClient.PostAsync(_option.CurrentValue.Url, content);
                response.EnsureSuccessStatusCode();

                var queryResultStr = await response.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(queryResultStr))
                {
                    var logText = queryResultStr.Length > 200 ? queryResultStr[..200] : queryResultStr;
                    Logger.LogDebug("人检返回：{logText}", logText);
                }

                queryObj = JObject.Parse(queryResultStr);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "查询请求异常 (第 {Attempt} 次): {Message}", attempt, ex.Message);
                throw new InvalidOperationException("查询请求异常", ex);
            }

            if (queryObj["RESULT"]?.ToString() != "0")
            {
                var msg = queryObj["MSG"]?.ToString() ?? "接口返回失败";
                Logger.LogWarning("查询请求返回错误: {msg}", msg);
                return (false, msg);
            }

            var dataObj = queryObj["DATA"] as JObject;
            if (dataObj == null)
            {
                Logger.LogWarning("查询响应缺少 DATA 节点: {Response}", queryObj.ToString());
                continue;
            }

            var resultCode = dataObj["RESULT"]?.ToString() ?? "";
            var fileState = dataObj["FILE_STATE"]?.ToString() ?? "";
            var resultImg = dataObj["RESULT_IMG"]?.ToString() ?? "";

            if (resultCode == "0" && fileState == "9")
            {
                return (true, resultImg);
            }
            else
            {
                if (fileState == "-1" || resultCode != "0")
                {
                    var errorMsg = dataObj["ERROR_MSG"]?.ToString() ?? "";
                    return (false, errorMsg);
                }
            }

            Logger.LogInformation("查询状态未完成 (FILE_STATE={State})，等待下一次查询", fileState);
        }

        Logger.LogError("超过最大查询次数 ({MaxAttempts})，仍未返回成功状态", _option.CurrentValue.MaxQueryAttempts);
        throw new InvalidOperationException("查询超时或未返回成功状态");
    }

    private static string SaveBase64Image(string base64Image, string directory, string fileName)
    {
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var path = Path.Combine(directory, $"{fileName}.jpg");
        var bytes = Convert.FromBase64String(base64Image);
        File.WriteAllBytes(path, bytes);
        return path;
    }
}

