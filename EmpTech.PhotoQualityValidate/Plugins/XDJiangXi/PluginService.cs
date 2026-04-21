using EmpTech.Core;
using EmpTech.QualityValidate.Bases;
using EmpTech.QualityValidate.Plugins.XD;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using Polly;
using Polly.Retry;

namespace EmpTech.QualityValidate.Plugins.XDJiangXi;

[PluginMetadata(
    name: "XDJiangXiPlugin",
    version: "1.25.0121.1",
    description: "江西雄帝照片检测平台",
    photoTypes: [])]
public class PluginService : IPhotoQualityValidate
{
    private readonly XdPhotoServiceWrapper _wrapper;
    private readonly YCTPServiceWrapper _yctpWrapper;
    private readonly IOptionsMonitor<PluginOption> _option;
    private string _photo_id = "";
    private string _photoserial = "";

    public PluginService(ILogger<PluginService> logger, IHttpClientFactory factory,
        IOptionsMonitor<PluginOption> option)
    {
        this.Logger = logger;
        this.HttpClientFactory = factory;
        this._option = option;
        this._wrapper = new XdPhotoServiceWrapper(this._option.CurrentValue.Url, this.HttpClientFactory);
        this._yctpWrapper = new YCTPServiceWrapper(
            this.HttpClientFactory,
            this._option.CurrentValue.YctpPublicKey ?? "",
            this._option.CurrentValue.YctpPrivateKey ?? "");
    }

    public IHttpClientFactory HttpClientFactory { get; init; }
    public ILogger Logger { get; init; }
    public PluginMetadata PluginMetadata => IPhotoQualityValidate.GetMetadata<PluginService>();

    public async Task<EmpTechGenericityResult<DetectModel>> ValidateAsync(ValidateArgs args)
    {
        try
        {
            var photoPath = args.PhotoPath;
            var orgPhotoPath = args.OrigPhotoPath;

            if (photoPath == null || (!photoPath.EndsWith("jpg") && !photoPath.EndsWith("jpeg")))
                return new EmpTechGenericityResult<DetectModel>(false, $"{photoPath}错误的图片格式，只支持jpg,jpeg格式");

            if (!File.Exists(photoPath))
                return new EmpTechGenericityResult<DetectModel>(false, $"{photoPath}图片不存在");

            var content = "data:image/jpeg;base64," + PluginConstants.ConvertImageToBase64(photoPath);
            var orgContent = string.Empty;
            if (!this._option.CurrentValue.IsNotUploadOrig)
            {
                if (string.IsNullOrEmpty(orgPhotoPath) || !File.Exists(orgPhotoPath))
                    return new EmpTechGenericityResult<DetectModel>(false, $"{orgPhotoPath}图片不存在");
                orgContent = "data:image/jpeg;base64," + PluginConstants.ConvertImageToJpegBase64(orgPhotoPath);
            }

            var mpContent = string.Empty;

            // ===== 步骤1: 一窗通拍(YCTP)上传 =====
            var yctpUploadResult = await UploadToYctpAsync(args, photoPath, mpContent);

            int retryCount = 0;
            while (retryCount < this._option.CurrentValue.YctpMaxRetryCount)
            {
                if (!yctpUploadResult.Successed)
                {
                    retryCount++;
                    await Task.Delay(1000);
                    yctpUploadResult = await UploadToYctpAsync(args, photoPath, mpContent);
                }
                else
                {
                    break;
                }
            }

            if (!yctpUploadResult.Successed)
                return new EmpTechGenericityResult<DetectModel>(false,
                    $"一窗通拍接口上传异常：{yctpUploadResult.ErrorMessage}");

            _photoserial = yctpUploadResult.Data ?? "";

            // ===== 步骤2: 一窗通拍(YCTP)查询 =====
            var yctpQueryResult = await _yctpWrapper.QueryAsync(
                this._option.CurrentValue.YctpQueryUrl,
                this._option.CurrentValue.YctpIpAddress,
                _photoserial);

            int checkCount = 0;
            while (checkCount < this._option.CurrentValue.YctpMaxCheckCount)
            {
                if (yctpQueryResult.Status == YctpQueryStatus.NoResult ||
                    yctpQueryResult.Status == YctpQueryStatus.Waiting)
                {
                    await Task.Delay(1000);
                    yctpQueryResult = await _yctpWrapper.QueryAsync(
                        this._option.CurrentValue.YctpQueryUrl,
                        this._option.CurrentValue.YctpIpAddress,
                        _photoserial);
                }

                if (yctpQueryResult.Status == YctpQueryStatus.NoResult ||
                    yctpQueryResult.Status == YctpQueryStatus.Waiting)
                {
                    checkCount++;
                }
                else
                {
                    break;
                }
            }

            if (yctpQueryResult.Status == YctpQueryStatus.Waiting)
                return new EmpTechGenericityResult<DetectModel>(false, "平台长时间未检测，请稍后再拍！");

            if (yctpQueryResult.Status == YctpQueryStatus.Failed)
                return new EmpTechGenericityResult<DetectModel>(false, $"一窗通拍检测：{yctpQueryResult.Message}");

            // ===== 步骤3: 雄帝平台登录 =====
            var loginResult = await _wrapper.LoginAsync(this._option.CurrentValue.UserName,
                this._option.CurrentValue.Password,
                ClientType.Kiosk);

            if (!loginResult.Successed)
                return new EmpTechGenericityResult<DetectModel>(false, loginResult.ErrorMessage);

            var idCardNumber = args.DocumentNo;

            var isTj = args.PhotoType switch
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

            // ===== 步骤4: 雄帝平台上传 =====
            var stdId = this.GetStdId(args.PhotoType);
            var uploadResult = await _wrapper.UploadAsync(stdId, content, orgContent, idCardNumber,
                args.IdCardName ?? "", "", mpContent, "0",
                isTj ? 1 : 0, tjyy);

            if (!uploadResult.Successed)
                return new EmpTechGenericityResult<DetectModel>(false, uploadResult.ErrorMessage);

            _photo_id = uploadResult.Data?.photo_id ?? "";

            // ===== 步骤5: 查询雄帝检测结果（带重试） =====
            return await QueryPhotoAsync(_photo_id, photoPath);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片检测失败，错误明细:{ex}";
            this.Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }

    public async Task<EmpTechResult> ForceThroughAsync()
    {
        if (string.IsNullOrEmpty(_photo_id))
            return new EmpTechResult(false, "未找到 photo_id，请先检测照片");

        var result = await _wrapper.UploadManager(_photo_id);
        return result.Successed ? new EmpTechResult(true) : new EmpTechResult(false, "管理员强制修改状态调用失败");
    }

    public async Task<EmpTechResult> ConfirmAsync()
    {
        if (string.IsNullOrEmpty(_photo_id))
            return new EmpTechResult(false, "未找到 photo_id，请先检测照片");

        return await _wrapper.ConfirmResults(_photo_id);
    }

    /// <summary>
    /// 上传照片到一窗通拍(YCTP)
    /// </summary>
    private async Task<EmpTechGenericityResult<string>> UploadToYctpAsync(ValidateArgs args,
        string photoPath, string mpContent)
    {
        var picType = args.PhotoType switch
        {
            "IDCard" => 1,
            "ExitAndEntry" or "ExitAndEntry_Blue" or "ExitAndEntry_Foreigner" or "ExitAndEntry_Reentry" => 2,
            "DriverLicense" => 5,
            _ => 1
        };

        var photoBase64 = PluginConstants.ConvertImageToBase64(photoPath);

        return await _yctpWrapper.UploadAsync(
            this._option.CurrentValue.YctpUploadUrl,
            this._option.CurrentValue.YctpUserSecretCode ?? "",
            args.DocumentNo,
            args.IdCardName ?? "",
            photoBase64,
            mpContent,
            picType);
    }

    private string GetDownloadDir(string dir)
    {
        var datetime = DateTime.Now.ToString("yyyyMMdd");
        var monthDate = datetime.Substring(0, 6);
        var dayDate = datetime.Substring(6, 2);
        var path = Path.Combine(this._option.CurrentValue.ImageSaveDirectory, monthDate, dayDate, dir);
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);
        return path;
    }

    private async Task<string> DownloadPSImageAsync(PhotoQcItem pqi)
    {
        if (pqi.ps_status != "1") return "";
        var dir = GetDownloadDir("Download");
        var path = Path.Combine(dir, pqi.accept_no + ".jpg");
        var imageUrl = pqi.image_url;
        var client = this.HttpClientFactory.CreateClient();
        var stream = await client.GetStreamAsync(imageUrl);
        await using var fileStream = File.Create(path);
        await stream.CopyToAsync(fileStream);
        return File.Exists(path) ? path : "";
    }

    private async Task<EmpTechGenericityResult<DetectModel>> DoQueryPhotoAsync(string photoId, string photoPath)
    {
        try
        {
            var queryResult = await _wrapper.QueryAsync(photoId);
            if (!queryResult.Successed)
                return new EmpTechGenericityResult<DetectModel>(false, queryResult.ErrorMessage);

            var resultCode = queryResult.Data!.result_code;
            if (resultCode == 1 && queryResult.Data!.ps_status == "1")
                resultCode = 5;
            else if (resultCode == 1 && queryResult.Data!.ps_status == "0")
                resultCode = 4;

            var detectResult = new DetectModel();
            switch (resultCode)
            {
                case 3 or 0:
                    detectResult.DetectType = DetectType.Detecting;
                    return new EmpTechGenericityResult<DetectModel>(true, "检测中", detectResult);
                case 1 or 4 or 5:
                {
                    detectResult.DetectType = DetectType.OK;
                    detectResult.UsePltCode = this._option.CurrentValue.IsUsePltPhotoCode;
                    detectResult.PhotoReceiveNumber = _photoserial;
                    detectResult.UsePltPhoto = resultCode == 5 && this._option.CurrentValue.EnableDownload;
                    if (queryResult.Data!.warning != null && queryResult.Data!.warning.ToString() != "{}")
                    {
                        var joWarning = (JObject)queryResult.Data!.warning;
                        var img = joWarning["mask_image_base64"]?.ToString() ?? "";

                        var srcImg = photoPath;
                        var errImgName = Path.GetFileNameWithoutExtension(srcImg);
                        var fullPath = Path.GetDirectoryName(srcImg);
                        var newErrDir = Path.Combine(
                            Directory.GetParent(fullPath!)!.FullName,
                            "QualityPlt"
                        ) + Path.DirectorySeparatorChar;
                        if (!Directory.Exists(newErrDir))
                            Directory.CreateDirectory(newErrDir);

                        var errImgFile = newErrDir + errImgName + "_error.jpg";
                        var compImgFile = newErrDir + errImgName + "_comp.jpg";

                        var bRet = ImageHelper.GetCompImg(srcImg, img, errImgFile, compImgFile);
                        if (bRet)
                        {
                            detectResult.CompositePhoto = compImgFile;
                            detectResult.ErrPhoto = errImgFile;
                            return new EmpTechGenericityResult<DetectModel>(true, "", detectResult);
                        }
                    }

                    if (detectResult.UsePltPhoto)
                    {
                        var path = await DownloadPSImageAsync(queryResult.Data!);
                        if (!string.IsNullOrEmpty(path))
                            detectResult.PhotoReceivePath = path;
                    }

                    return new EmpTechGenericityResult<DetectModel>(true, "", detectResult);
                }
                default:
                    detectResult.DetectType = DetectType.NG;
                    if (queryResult.Data!.warning != null && queryResult.Data!.warning.ToString() != "{}")
                    {
                        var joWarning = (JObject)queryResult.Data!.warning;
                        var img = joWarning["mask_image_base64"]?.ToString() ?? "";

                        var srcImg = photoPath;
                        var errImgName = Path.GetFileNameWithoutExtension(srcImg);
                        var fullPath = Path.GetDirectoryName(srcImg);
                        var newErrDir = Path.Combine(
                            Directory.GetParent(fullPath!)!.FullName,
                            "QualityPlt"
                        ) + Path.DirectorySeparatorChar;
                        if (!Directory.Exists(newErrDir))
                            Directory.CreateDirectory(newErrDir);

                        var errImgFile = newErrDir + errImgName + "_error.jpg";
                        var compImgFile = newErrDir + errImgName + "_comp.jpg";

                        var bRet = ImageHelper.GetCompImg(srcImg, img, errImgFile, compImgFile);
                        if (bRet)
                        {
                            detectResult.CompositePhoto = compImgFile;
                            detectResult.ErrPhoto = errImgFile;
                            detectResult.PhotoReceiveNumber = _photoserial;
                        }
                    }

                    return new EmpTechGenericityResult<DetectModel>(true, queryResult.Data.result_message,
                        detectResult);
            }
        }
        catch (Exception e)
        {
            var message = $"{this.PluginMetadata.Description}查询照片失败,错误明细:{e}";
            this.Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }

    private async Task<EmpTechGenericityResult<DetectModel>> QueryPhotoAsync(string photoId, string photoPath)
    {
        var retryPolicy = new ResiliencePipelineBuilder<EmpTechGenericityResult<DetectModel>>()
            .AddRetry(new RetryStrategyOptions<EmpTechGenericityResult<DetectModel>>
            {
                MaxRetryAttempts = this._option.CurrentValue.QueryMaxTimes,
                Delay = TimeSpan.FromMilliseconds(this._option.CurrentValue.Interval),
                BackoffType = DelayBackoffType.Constant,
                ShouldHandle = new PredicateBuilder<EmpTechGenericityResult<DetectModel>>()
                    .HandleResult(r => ShouldRetry(r)),
                OnRetry = retryArguments =>
                {
                    this.Logger.LogDebug("{PluginDescription}照片查询第 {Attempt} 次重试",
                        this.PluginMetadata.Description, retryArguments.AttemptNumber + 1);
                    return ValueTask.CompletedTask;
                }
            })
            .Build();

        try
        {
            return await retryPolicy.ExecuteAsync(
                async _ => await DoQueryPhotoAsync(photoId, photoPath), CancellationToken.None);
        }
        catch (Exception e)
        {
            var message = $"{this.PluginMetadata.Description}照片查询失败,错误明细:{e}";
            this.Logger.LogError(message);
            return new EmpTechGenericityResult<DetectModel>(false, message);
        }
    }

    private static bool ShouldRetry(EmpTechGenericityResult<DetectModel> result)
    {
        if (result.Successed)
            return false;
        return result.Data?.DetectType == DetectType.Detecting;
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
}