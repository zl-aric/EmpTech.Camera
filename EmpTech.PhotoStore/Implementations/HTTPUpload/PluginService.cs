using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.HTTPUpload;

/// <summary>
/// 通用 HTTP 照片上传插件
/// 上传 JSON 包含：FileName/FileExtension/CropFileContent/OrgFileContent/DirType/SaveType/PhotoType
/// 可选 MP 母片上传（HasMp=="1" 且姓名非空）
/// 照片命名规则：
///   ExitAndEntry/ExitAndEntry_Blue/IDCard/DriverLicense → 身份证号
///   ExitAndEntry_Reentry/ExitAndEntry_Foreigner → 护照号
///   PhotoNameType==2 → 强制使用序列号
/// </summary>
[PluginMetadata(
    name: "HTTPUploadPlugin",
    version: "1.22.0815.1",
    description: "HTTP通用照片上传插件",
    functions: [PluginConstants.UploadPhotoFunc],
    photoTypes: ["IDCard", "DriverLicense", "ExitAndEntry", "ExitAndEntry_Blue", "ExitAndEntry_Reentry", "ExitAndEntry_Foreigner"])]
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
            var option = _option.CurrentValue;

            // 决定上传序列号（文件名）
            var uploadSerialNumber = args!.SerialNumber;
            var photoType = args.PhotoType ?? "";

            if (option.PhotoNameType != 2)
            {
                if (photoType is "ExitAndEntry" or "ExitAndEntry,CSJOrgPhoto"
                    or "ExitAndEntry_Blue" or "IDCard" or "IDCard,CSJOrgPhoto"
                    or "DriverLicense" or "DriverLicense,CSJOrgPhoto")
                {
                    if (!string.IsNullOrEmpty(args.IdCardNo))
                        uploadSerialNumber = args.IdCardNo;
                }
                else if (photoType is "ExitAndEntry_Reentry" or "ExitAndEntry_Foreigner")
                {
                    if (!string.IsNullOrEmpty(args.PassportNumber))
                        uploadSerialNumber = args.PassportNumber;
                }
            }

            // 编码照片内容
            var fileInfo = new FileInfo(args.PhotoPath ?? "");
            var cropStr = "";
            if ((option.FileType == 0 || option.FileType == 2) && File.Exists(args.PhotoPath))
                cropStr = Convert.ToBase64String(File.ReadAllBytes(args.PhotoPath!));

            var orgStr = "";
            if ((option.FileType == 1 || option.FileType == 2) && File.Exists(args.OrigPhotoPath))
                orgStr = Convert.ToBase64String(File.ReadAllBytes(args.OrigPhotoPath!));

            // 构造 JSON 请求体
            var jsonObj = new JObject
            {
                ["FileName"] = uploadSerialNumber,
                ["FileExtension"] = fileInfo.Extension,
                ["CropFileContent"] = cropStr,
                ["OrgFileContent"] = orgStr,
                ["DirType"] = option.DirType,
                ["SaveType"] = option.SaveType,
                ["PhotoType"] = photoType
            };

            Logger.LogInformation("{PluginDescription}照片上传，FileName={FileName}", this.PluginMetadata.Description, uploadSerialNumber);

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var content = new StringContent(jsonObj.ToString(Newtonsoft.Json.Formatting.None),
                System.Text.Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(option.Url, content);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}照片上传返回：{responseStr}", this.PluginMetadata.Description, responseStr);

            // 可选：母片上传
            if (option.HasMp == "1" && !string.IsNullOrEmpty(args.IdCardName) && !string.IsNullOrEmpty(args.MpPath))
            {
                await UploadMpAsync(option, args, uploadSerialNumber, photoType);
            }

            return new EmpTechResult(true, uploadSerialNumber);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败，错误明细：{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    /// <summary>
    /// 母片上传（POST JSON 到 MpUrl）
    /// </summary>
    private async Task UploadMpAsync(PluginOption option, UploadPhotoArgs args, string uploadSerialNumber, string photoType)
    {
        try
        {
            var mpPhotoType = photoType switch
            {
                var t when t.StartsWith("IDCard") => "1",
                var t when t.StartsWith("ExitAndEntry") => "2",
                var t when t.StartsWith("DriverLicense") => "3",
                _ => "1"
            };

            var mpObj = new JObject
            {
                ["IdCardNumber"] = args.IdCardNo,
                ["Name"] = args.IdCardName,
                ["Photo"] = args.MpPath,
                ["PhotoType"] = mpPhotoType,
                ["MP"] = args.MpPath
            };

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var mpContent = new StringContent(mpObj.ToString(Newtonsoft.Json.Formatting.None),
                System.Text.Encoding.UTF8, "application/json");
            using var mpResponse = await client.PostAsync(option.MpUrl, mpContent);
            var mpResponseStr = await mpResponse.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}母片上传返回：{responseStr}", this.PluginMetadata.Description, mpResponseStr);
        }
        catch (Exception ex)
        {
            Logger.LogWarning("{PluginDescription}母片上传失败（非致命）：{ex}", this.PluginMetadata.Description, ex.Message);
        }
    }
}
