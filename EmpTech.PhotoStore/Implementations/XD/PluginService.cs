using System.Text;
using System.Web;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace EmpTech.PhotoStore.Implementations.XD;

public class PluginService : IPhotoStorePlugin
{
    private readonly XdPhotoServiceWrapper _wrapper;
    private readonly IOptionsMonitor<PluginOption> _option;
    private string _photo_id = "";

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
        this._wrapper = new XdPhotoServiceWrapper(this._option.CurrentValue.Url, this.HttpClientFactory);
    }

    public IHttpClientFactory HttpClientFactory { get; init; }
    public ILogger Logger { get; init; }

    public PluginMetadata PluginMetadata { get; } = new()
    {
        Name = "XDPlugin",
        Description = "雄帝照片检测平台",
        Version = "1.24.0613.1",
        Functions = [PluginConstants.QueryPhotoFunc, PluginConstants.UploadPhotoFunc],
        PhotoTypes = []
    };

    public async Task<EmpTechResult> InvokeAsync(string func, object args)
    {
        return func switch
        {
            PluginConstants.ManagerUploadFunc => await UploadManagerAsync(args as string),
            PluginConstants.ConfirmPhotoFunc => await ConfirmPhotoAsync(args as string),
            PluginConstants.QueryPhotoFunc => await QueryPhotoAsync(args as QueryPhotoArgs),
            PluginConstants.UploadPhotoFunc => await UploadPhotoAsync(args as CommonArgs),
            _ => throw new NotImplementedException($"{this.PluginMetadata.Description}不支持{func}"),
        };
    }


    public async Task<EmpTechResult> UploadPhotoAsync(CommonArgs? args)
    {
        try
        {
            var photoPath = args.Photo_PhotoPath;
            var orgPhotoPath = args.Photo_OrigPhotoPath;

            if (!photoPath.EndsWith("jpg") && !photoPath.EndsWith("jpeg"))
                return new EmpTechResult(false, $"{photoPath}错误的图片格式,只支持jpg,jpeg格式");

            if (!File.Exists(photoPath))
                return new EmpTechResult(false, $"{photoPath}图片不存在!");

            var content = "data:image/jpeg;base64," + PluginConstants.ConvertImageToBase64(photoPath);
            var orgContent = string.Empty;
            if (!this._option.CurrentValue.IsNotUploadOrig)
            {
                if (!File.Exists(orgPhotoPath))
                    return new EmpTechResult(false, $"{orgPhotoPath}图片不存在!");

                orgContent = PluginConstants.ConvertImageToJpegBase64(orgPhotoPath);
            }

            var mpContent = string.Empty;
            if (!string.IsNullOrEmpty(args.Photo_MPPath) && File.Exists(args.Photo_MPPath))
                mpContent = PluginConstants.ConvertImageToBase64(args.Photo_MPPath);

            //先登录
            var loginResult = await _wrapper.LoginAsync(this._option.CurrentValue.UserName,
                this._option.CurrentValue.Password,
                ClientType.Kiosk);

            if (!loginResult.Successed)
                return loginResult;


            var idCardNumber = !string.IsNullOrEmpty(args.IdCard_Number) ? args.IdCard_Number : args.Passport_Number;

            var isTj = args.Photo_PhotoType switch
            {
                "ExitAndEntry_Reentry" => this._option.CurrentValue.ReentryPermitIsSpecial,
                "ExitAndEntry_Foreigner" => this._option.CurrentValue.ForeignerIsSpecial,
                _ => false
            };

            var tjyy = string.Empty;
            if (args.IsSpecial)
            {
                isTj = true;
                tjyy = "设备端管理员强制合格";
            }

            var stdId = this.GetStdId(args.Photo_PhotoType);
            var uploadResult = await _wrapper.UploadAsync(stdId, content, orgContent, idCardNumber,
                args.IdCard_Name, "", mpContent, "0",
                isTj ? 1 : 0, tjyy);


            return uploadResult;
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败,,错误明细:{ex}";
            this.Logger.LogError(message);
            return new EmpTechGenericityResult<string>(false, message);
        }
    }

    private string GetDownloadDir(string dir)
    {
        var datetime = DateTime.Now.ToString("yyyyMMdd");
        var monthDate = datetime.Substring(0, 6);
        var dayDate = datetime.Substring(6, 2);
        var path = Path.Combine(this._option.CurrentValue.ImageSaveDirectory, monthDate, dayDate, dir);
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        return path;
    }

    private async Task<string> DownloadPSImageAsync(PhotoQcItem pqi)
    {
        if (pqi.ps_status != "1") return "";
        var dir = GetDownloadDir("Download");
        var path = Path.Combine(dir, pqi.accept_no + ".jpg");
        var imageUrl = pqi.image_url;
        // HttpGet(imageUrl, path);
        var client = this.HttpClientFactory.CreateClient();

        var stream = await client.GetStreamAsync(imageUrl);
        await using var fileStream = File.Create(path);
        await stream.CopyToAsync(fileStream);
        return File.Exists(path) ? path : "";
    }

    public async Task<EmpTechResult> QueryPhotoAsync(QueryPhotoArgs? args)
    {
        try
        {
            var queryResult = await _wrapper.QueryAsync(args!.PhotoId);
            if (!queryResult.Successed)
                return queryResult;
            var resultCode = queryResult.Data!.result_code;
            if (resultCode == 1 && queryResult.Data!.ps_status == "1")
                resultCode = 5;
            else if (resultCode == 1 && queryResult.Data!.ps_status == "0")
                resultCode = 4;
            var detectResult = new DetectResult();
            switch (resultCode)
            {
                case 3 or 0:
                    detectResult.Message = "检测中";
                    return new EmpTechGenericityResult<DetectResult>(true, "", detectResult);
                case 1 or 4 or 5:
                {
                    detectResult.DetectType = DetectType.OK;
                    detectResult.UsePltCode = this._option.CurrentValue.IsUsePltPhotoCode;
                    detectResult.PhotoReceiveNumber = queryResult.Data!.accept_no;
                    detectResult.UsePltPhoto = resultCode == 5 && this._option.CurrentValue.EnableDownload;
                    if (queryResult.Data!.warning != null && queryResult.Data!.warning.ToString() != "{}")
                    {
                        var joWarning = (JObject)queryResult.Data!.warning;
                        var img = joWarning["mask_image_base64"].ToString();
                        var msg = joWarning["message"].ToString();

                        var srcImg = args.PhotoPath;
                        var errImgName = Path.GetFileNameWithoutExtension(srcImg);
                        var fullPath = Path.GetDirectoryName(srcImg);
                        var newErrDir = Path.Combine(
                            Directory.GetParent(fullPath!)!.FullName,
                            "QualityPlt"
                        ) + Path.DirectorySeparatorChar;
                        if (!Directory.Exists(newErrDir))
                        {
                            Directory.CreateDirectory(newErrDir);
                        }

                        var errImgFile = newErrDir + errImgName + "_error.jpg";
                        var compImgFile = newErrDir + errImgName + "_comp.jpg";

                        var bRet = ImageHelper.GetCompImg(srcImg, img, errImgFile, compImgFile);
                        if (bRet)
                        {
                            detectResult.compositePhoto = compImgFile;
                            detectResult.errPhoto = errImgFile;
                            return new EmpTechGenericityResult<DetectResult>(true, "", detectResult);
                        }
                    }

                    if (detectResult.UsePltPhoto)
                    {
                        var path = await DownloadPSImageAsync(queryResult.Data!);
                        if (!string.IsNullOrEmpty(path))
                        {
                            detectResult.PhotoReceivePath = path;
                        }
                    }

                    return new EmpTechGenericityResult<DetectResult>(true, "", detectResult);
                }
                default:
                    detectResult.DetectType = DetectType.NG;
                    detectResult.Message = queryResult.Data.result_message;
                    if (queryResult.Data!.warning != null && queryResult.Data!.warning.ToString() != "{}")
                    {
                        var joWarning = (JObject)queryResult.Data!.warning;
                        var img = joWarning["mask_image_base64"].ToString();
                        var msg = joWarning["message"].ToString();

                        var srcImg = args.PhotoPath;
                        var errImgName = Path.GetFileNameWithoutExtension(srcImg);
                        var fullPath = Path.GetDirectoryName(srcImg);
                        var newErrDir = Path.Combine(
                            Directory.GetParent(fullPath!)!.FullName,
                            "QualityPlt"
                        ) + Path.DirectorySeparatorChar;
                        if (!Directory.Exists(newErrDir))
                        {
                            Directory.CreateDirectory(newErrDir);
                        }

                        var errImgFile = newErrDir + errImgName + "_error.jpg";
                        var compImgFile = newErrDir + errImgName + "_comp.jpg";

                        var bRet = ImageHelper.GetCompImg(srcImg, img, errImgFile, compImgFile);
                        if (bRet)
                        {
                            detectResult.compositePhoto = compImgFile;
                            detectResult.errPhoto = errImgFile;
                            detectResult.PhotoReceiveNumber = queryResult.Data.accept_no;
                            _photo_id = queryResult.Data.photo_id;
                        }
                    }

                    return new EmpTechGenericityResult<DetectResult>(true, "", detectResult);
            }
        }
        catch (Exception e)
        {
            var message = $"{this.PluginMetadata.Description}查询照片失败,错误明细:{e}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }

    private int GetStdId(string photoType)
    {
        return photoType switch
        {
            "ExitAndEntry" => this._option.CurrentValue.ExitAndEntryStrategyID,
            "IDCard" => this._option.CurrentValue.IdCardStrategyID,
            "DriverLicense" => this._option.CurrentValue.DriverLicenseStrategyID,
            "ExitAndEntry_Blue" => this._option.CurrentValue.ExitAndEntryBlueStrategyID,
            "ExitAndEntry_Reentry" => this._option.CurrentValue.ReentryPermitStrategyID,
            "ExitAndEntry_Foreigner" => this._option.CurrentValue.ForeignerStrategyID,
            _ => -1
        };
    }

    public async Task<EmpTechResult> ConfirmPhotoAsync(string? photoId = null)
    {
        var currentPhotoId = string.IsNullOrEmpty(photoId) ? this._photo_id : photoId;
        if (string.IsNullOrEmpty(currentPhotoId))
        {
            return new EmpTechResult(false, "photo_id为0，请先检测照片");
        }
        else
        {
            return await _wrapper.ConfirmResults(currentPhotoId);
        }
    }

    private async Task<EmpTechResult> UploadManagerAsync(string? photoId = null)
    {
        var currentPhotoId = string.IsNullOrEmpty(photoId) ? this._photo_id : photoId;
        if (string.IsNullOrEmpty(currentPhotoId))
        {
            return new EmpTechResult(false, "photo_id为0，请先检测照片");
        }

        var result = await _wrapper.UploadManager(currentPhotoId);
        return result.Successed ? new EmpTechResult(true) : new EmpTechResult(false, "管理员强制修改状态调用失败");
    }
}