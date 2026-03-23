using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.WuXi;

/// <summary>
/// 无锡大屏照片上传接口
/// 使用 HTTP Basic Auth，上传后可选触发叫号流程
/// </summary>
[PluginMetadata(
    name: "WuXiPlugin",
    version: "1.21.0721.1",
    description: "无锡大屏照片上传接口",
    functions: [PluginConstants.UploadPhotoFunc],
    photoTypes: [])]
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
            var joContent = new JObject
            {
                ["pic_data"] = PluginConstants.ConvertImageToBase64(args!.PhotoPath),
                ["sfzh"] = args.IdCardNo,
                ["zpbm"] = args.SerialNumber
            };

            var joParams = new JObject
            {
                ["biz_time"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ["biz_sn"] = args.SerialNumber,
                ["biz_type"] = "ZX",
                ["biz_content"] = joContent,
                ["biz_status"] = "0"
            };

            var joArgs = new JObject
            {
                ["code"] = "PY012",
                ["params"] = joParams
            };

            Logger.LogInformation("{PluginDescription}照片上传参数：idCardNo={idCardNo}, serialNumber={sn}",
                this.PluginMetadata.Description, args.IdCardNo, args.SerialNumber);

            // HTTP Basic Auth
            var basicAuth = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{this._option.CurrentValue.User}:{this._option.CurrentValue.Password}"));

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", basicAuth);
            using var response = await client.PostAsJsonAsync(this._option.CurrentValue.Url, joArgs);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}照片上传返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            if (string.IsNullOrEmpty(responseStr))
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}接口未返回响应");

            var joRet = (JObject)JsonConvert.DeserializeObject(responseStr);
            if (joRet["result_code"]?.ToString() != "0")
            {
                var errMsg = joRet["result_msg"]?.ToString() ?? "上传失败";
                var message = $"{this.PluginMetadata.Description}照片上传失败：{errMsg}";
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
}
