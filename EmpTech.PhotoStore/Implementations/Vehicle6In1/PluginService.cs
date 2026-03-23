using System.Text;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.Vehicle6In1;

/// <summary>
/// 车管六合一照片上传接口
/// JSON POST，method=DrivingLicensePictureSave，最多重试3次
/// </summary>
[PluginMetadata(
    name: "Vehicle6In1PostPlugin",
    version: "1.20.1217.1",
    description: "车管六合一照片上传接口",
    functions: [PluginConstants.UploadPhotoFunc],
    photoTypes: ["DriverLicense"])]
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
            if (string.IsNullOrEmpty(args?.IdCardNo))
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}缺少参数IdCard_Number");
            if (string.IsNullOrEmpty(args.PhotoPath))
                return new EmpTechResult(false, $"{this.PluginMetadata.Description}缺少参数Photo_PhotoPath");

            var option = this._option.CurrentValue;

            var byteFile = await File.ReadAllBytesAsync(args.PhotoPath);
            var base64Photo = Convert.ToBase64String(byteFile);

            var joData = new JObject
            {
                ["sfzmhm"] = args.IdCardNo,
                ["zp"] = base64Photo
            };

            var joArgs = new JObject
            {
                ["method"] = "DrivingLicensePictureSave",
                ["device_no"] = option.DeviceNo,
                ["data"] = joData.ToString()
            };

            var strArgs = JsonConvert.SerializeObject(joArgs);
            Logger.LogInformation("{PluginDescription}上传参数：IdCardNo={id}", this.PluginMetadata.Description, args.IdCardNo);

            string lastError = "";
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                    client.Timeout = TimeSpan.FromSeconds(60);

                    var content = new StringContent(strArgs, Encoding.UTF8, "application/json");
                    using var response = await client.PostAsync(option.Url, content);
                    response.EnsureSuccessStatusCode();
                    var strRet = await response.Content.ReadAsStringAsync();

                    Logger.LogInformation("{PluginDescription}接口返回：{ret}", this.PluginMetadata.Description, strRet);

                    var joRet = (JObject)JsonConvert.DeserializeObject(strRet)!;
                    var retCode = joRet["code"]?.ToString();
                    if (retCode == "1")
                        return new EmpTechResult(true, "照片上传成功");

                    lastError = joRet["message"]?.ToString() ?? "未知错误";
                }
                catch (Exception ex)
                {
                    lastError = ex.Message;
                    Logger.LogWarning("{PluginDescription}第{i}次调用异常：{ex}", this.PluginMetadata.Description, i + 1, ex.Message);
                    if (i < 2) await Task.Delay(200);
                }
            }

            var message = $"{this.PluginMetadata.Description}照片上传失败：{lastError}";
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
}
