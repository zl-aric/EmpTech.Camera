using System.Text;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.SC;

/// <summary>
/// 四川户政上传接口
/// 流程：[人证比对] → [质检] → [上传统一照片库]
/// - 人证比对：POST CompUrl，返回比对分数
/// - 质检：POST CheckUrl，返回是否通过
/// - 图库上传：POST tyzpk 接口
/// </summary>
[PluginMetadata(
    name: "SCUploader",
    version: "1.22.0418.2",
    description: "四川户政上传接口",
    functions: [PluginConstants.UploadPhotoFunc],
    photoTypes: [])]
public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;

    /// <summary>
    /// 照片类型 → 标准ID 映射
    /// </summary>
    private static readonly Dictionary<string, string> PhotoStdIdMap = new()
    {
        ["IDCard"] = "1",
        ["ExitAndEntry"] = "2",
        ["ExitAndEntry_Blue"] = "2",
        ["DriverLicense"] = "3"
    };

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
            var option = this._option.CurrentValue;

            // 步骤1：人证比对
            if (option.UseComp)
            {
                Logger.LogInformation("{PluginDescription}开始人证比对", this.PluginMetadata.Description);
                var compResult = await PicCompareAsync(args!.PhotoPath, args.IdCardNo, option);
                if (compResult == null)
                    return new EmpTechResult(false, $"{this.PluginMetadata.Description}人证比对接口无响应");

                if (double.TryParse(compResult, out double score) && score < option.Score)
                    return new EmpTechResult(false, $"{this.PluginMetadata.Description}人证比对分数较低：{score}");
            }

            // 步骤2：质检
            if (option.UseCheck)
            {
                Logger.LogInformation("{PluginDescription}开始质检", this.PluginMetadata.Description);
                var (checkOk, checkMsg) = await CheckPicAsync(args!.PhotoPath, args.IdCardNo, args.Name, option);
                if (!checkOk)
                    return new EmpTechResult(false, $"{this.PluginMetadata.Description}质检失败：{checkMsg}");
            }

            // 步骤3：上传统一照片库
            if (option.UpPhotoLib)
            {
                Logger.LogInformation("{PluginDescription}开始上传统一照片库", this.PluginMetadata.Description);
                var stdId = PhotoStdIdMap.GetValueOrDefault(args!.PhotoType ?? "", "1");
                var (uploadOk, uploadMsg) = await UploadToTyzpkAsync(args!.OrigPhotoPath, args.IdCardNo, stdId, option);
                if (!uploadOk)
                    return new EmpTechResult(false, $"{this.PluginMetadata.Description}上传统一照片库失败：{uploadMsg}");
            }

            Logger.LogInformation("{PluginDescription}上传成功", this.PluginMetadata.Description);
            return new EmpTechResult(true, "");
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    /// <summary>
    /// 人证比对，返回比对分数字符串（失败返回null）
    /// </summary>
    private async Task<string?> PicCompareAsync(string photoPath, string idCardNo, PluginOption option)
    {
        try
        {
            var base64Photo = PluginConstants.ConvertImageToBase64(photoPath);
            var joParam = new JObject
            {
                ["customerId"] = option.CustomeId,
                ["userId"] = option.UserId,
                ["ggid"] = option.Ggid,
                ["idcard"] = idCardNo,
                ["img"] = base64Photo
            };

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            client.Timeout = TimeSpan.FromSeconds(30);
            var content = new StringContent(JsonConvert.SerializeObject(joParam), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(option.CompUrl, content);
            response.EnsureSuccessStatusCode();
            var ret = await response.Content.ReadAsStringAsync();

            Logger.LogInformation("{PluginDescription}人证比对返回：{ret}", this.PluginMetadata.Description, ret);
            var joRet = (JObject)JsonConvert.DeserializeObject(ret)!;
            return joRet["score"]?.ToString();
        }
        catch (Exception ex)
        {
            Logger.LogWarning("{PluginDescription}人证比对异常：{ex}", this.PluginMetadata.Description, ex.Message);
            return null;
        }
    }

    /// <summary>
    /// 质检，返回是否通过及错误信息
    /// </summary>
    private async Task<(bool Ok, string Msg)> CheckPicAsync(string photoPath, string idCardNo, string name, PluginOption option)
    {
        try
        {
            var base64Photo = PluginConstants.ConvertImageToBase64(photoPath);
            int retryTime = option.RetryTime;
            var joParam = new JObject
            {
                ["customerId"] = option.CustomeId,
                ["userId"] = option.UserId,
                ["ggid"] = option.Ggid,
                ["tjCount"] = option.TjCount,
                ["tjyy"] = option.Tjyy,
                ["upCount"] = option.UpCount,
                ["retryTime"] = retryTime,
                ["idcard"] = idCardNo,
                ["xm"] = name ?? "",
                ["img"] = base64Photo
            };

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            client.Timeout = TimeSpan.FromSeconds(60);
            var content = new StringContent(JsonConvert.SerializeObject(joParam), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(option.CheckUrl, content);
            response.EnsureSuccessStatusCode();
            var ret = await response.Content.ReadAsStringAsync();

            Logger.LogInformation("{PluginDescription}质检返回：{ret}", this.PluginMetadata.Description, ret);
            var joRet = (JObject)JsonConvert.DeserializeObject(ret)!;
            var code = joRet["code"]?.ToString();
            if (code == "0")
                return (true, "");

            return (false, joRet["msg"]?.ToString() ?? "质检失败");
        }
        catch (Exception ex)
        {
            Logger.LogWarning("{PluginDescription}质检异常：{ex}", this.PluginMetadata.Description, ex.Message);
            return (false, ex.Message);
        }
    }

    /// <summary>
    /// 上传统一照片库 (tyzpk)
    /// </summary>
    private async Task<(bool Ok, string Msg)> UploadToTyzpkAsync(string origPhotoPath, string idCardNo, string stdId, PluginOption option)
    {
        try
        {
            var base64Photo = PluginConstants.ConvertImageToBase64(origPhotoPath);
            var joParam = new JObject
            {
                ["customerId"] = option.CustomeId,
                ["userId"] = option.UserId,
                ["idcard"] = idCardNo,
                ["stdId"] = stdId,
                ["img"] = base64Photo
            };

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            client.Timeout = TimeSpan.FromSeconds(60);
            var content = new StringContent(JsonConvert.SerializeObject(joParam), Encoding.UTF8, "application/json");
            // 图库上传使用 CheckUrl 的基础 URL + /tyzpk
            var tyzpkUrl = option.CheckUrl.TrimEnd('/') + "/tyzpk";
            using var response = await client.PostAsync(tyzpkUrl, content);
            response.EnsureSuccessStatusCode();
            var ret = await response.Content.ReadAsStringAsync();

            Logger.LogInformation("{PluginDescription}图库上传返回：{ret}", this.PluginMetadata.Description, ret);
            var joRet = (JObject)JsonConvert.DeserializeObject(ret)!;
            var code = joRet["code"]?.ToString();
            if (code == "0")
                return (true, "");

            return (false, joRet["msg"]?.ToString() ?? "上传失败");
        }
        catch (Exception ex)
        {
            Logger.LogWarning("{PluginDescription}图库上传异常：{ex}", this.PluginMetadata.Description, ex.Message);
            return (false, ex.Message);
        }
    }
}
