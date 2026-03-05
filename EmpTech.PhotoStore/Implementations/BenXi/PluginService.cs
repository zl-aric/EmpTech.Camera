using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.BenXi;

public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="factory"></param>
    /// <param name="option"></param>
    public PluginService(ILogger<PluginService> logger, IHttpClientFactory factory,
        IOptionsMonitor<PluginOption> option)
    {
        this.Logger = logger;
        this.HttpClientFactory = factory;
        this._option = option;
    }

    public IHttpClientFactory HttpClientFactory { get; init; }
    public ILogger Logger { get; init; }

    public PluginMetadata PluginMetadata { get; } = new()
    {
        Name = "BenXiPlugin",
        Description = "本溪照相设备照片保存接口",
        Version = "1.23.929.1",
        Functions = [PluginConstants.QueryPhotoFunc, PluginConstants.UploadPhotoFunc],
        PhotoTypes = []
    };


    public async Task<EmpTechResult> InvokeAsync(string func, object args)
    {
        return func switch
        {
            PluginConstants.UploadPhotoFunc => await UploadPhotoAsync(args as UploadPhotoArgs),
            _ => throw new NotImplementedException($"{this.PluginMetadata.Description}不支持{func}"),
        };
    }

    private static string GetErrorInfo(string code)
    {
        switch (code)
        {
            case "10":
                return "成功";
            case "11":
                return "照片大小不规范";
            case "12":
                return "门楼牌为空";
            case "20":
                return "查无此人";
            case "30":
                return "错误码30，请前往窗口咨询";
            case "40":
                return "有即时提示信息";
            case "50":
                return "重错号";
            case "60":
                return "上次办证未结束";
            case "61":
                return "证件未分发不能领取";
            case "70":
                return "调用失败未接参数";
            case "100":
                return "非法用户";
            default:
                return "错误码：" + code;
        }
    }

    public async Task<EmpTechResult> UploadPhotoAsync(UploadPhotoArgs? args)
    {
        try
        {
            #region 先检查

            var joCheckArgs = new JObject();
            joCheckArgs["flag"] = "1";
            joCheckArgs["gmsfhm"] = args!.IdCardNo;
            var strCheckArgs = JsonConvert.SerializeObject(joCheckArgs);
            Logger.LogInformation("{PluginDescription}人口核验参数：{strCheckArgs}", this.PluginMetadata.Description,
                strCheckArgs);
            var httpClient = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            var checkUrl = $"{this._option.CurrentValue.Url}?param={strCheckArgs}";
            using var response = await httpClient.GetAsync(checkUrl);
            response.EnsureSuccessStatusCode();
            var strCheckResult = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}人口核验结果：{strCheckResult}", this.PluginMetadata.Description,
                strCheckResult);
            if (string.IsNullOrEmpty(strCheckResult))
            {
                return new EmpTechResult(false, "照相设备人口核验接口返回结果为空");
            }

            var jCheckResult = (JObject)JsonConvert.DeserializeObject(strCheckResult);
            if (!jCheckResult.ContainsKey("bs"))
            {
                return new EmpTechResult(false, "照相设备人口核验接口返回结果没有bs字段");
            }

            if (jCheckResult["bs"].ToString() != "10") //10成功 其他失败
            {
                return new EmpTechResult(false, "照相设备人口核验接口结果失败，失败错误原因：" + GetErrorInfo(jCheckResult["bs"].ToString()));
            }

            #endregion

            #region 在上传

            var joPhotoArgs = new JObject();
            joPhotoArgs["flag"] = "2";
            joPhotoArgs["gmsfhm"] = args!.IdCardNo;
            var byteFile = await File.ReadAllBytesAsync(args.FilePath);
            joPhotoArgs["zpcl"] = Convert.ToBase64String(byteFile);
            var strPhotoArgs = JsonConvert.SerializeObject(joPhotoArgs);
            httpClient = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            var uploadUrl = $"{this._option.CurrentValue.Url}?param={strPhotoArgs}";
            using var uploadResponse = await httpClient.GetAsync(uploadUrl);
            uploadResponse.EnsureSuccessStatusCode();
            var strPhotoResult = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}照片上传结果：{strPhotoResult}", this.PluginMetadata.Description,
                strPhotoResult);
            if (string.IsNullOrEmpty(strPhotoResult))
            {
                return new EmpTechResult(false, "照片保存接口返回结果为空");
            }

            Console.WriteLine(strPhotoResult);
            var jPhotoResult = (JObject)JsonConvert.DeserializeObject(strPhotoResult);

            if (!jPhotoResult.ContainsKey("bs"))
            {
                return new EmpTechResult(false, "照片保存接口返回结果没有bs字段");
            }

            if (jPhotoResult["bs"].ToString() != "10") //10成功 其他失败
            {
                return new EmpTechResult(false, "照片保存接口结果失败，失败错误码：" + GetErrorInfo(jPhotoResult["bs"].ToString()));
            }

            return new EmpTechResult(true);

            #endregion
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败,,错误明细:{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }
}