using System.Text;
using System.Web;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.GuiLin;

public class PluginService : IPhotoStorePlugin
{
    private readonly IPhotoStorePlugin _xdPlugin;
    private readonly IOptionsMonitor<PluginOption> _option;
    private string _fileId = "";
    private string _uploadOrgPhoto = "";
    private string _uploadCropPhoto = "";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="serviceProvider"></param>
    /// <param name="logger"></param>
    /// <param name="factory"></param>
    /// <param name="option"></param>
    public PluginService(IServiceProvider serviceProvider, ILogger<PluginService> logger, IHttpClientFactory factory,
        IOptionsMonitor<PluginOption> option)
    {
        this._xdPlugin = serviceProvider.GetKeyedService<IPhotoStorePlugin>("XDPlugin")!;
        this.Logger = logger;
        this.HttpClientFactory = factory;
        this._option = option;
    }

    public IHttpClientFactory HttpClientFactory { get; init; }
    public ILogger Logger { get; init; }

    public PluginMetadata PluginMetadata { get; } = new()
    {
        Name = "GuiLinPlugin",
        Description = "桂林质检平台",
        Version = "1.24.0425.1",
        Functions = [PluginConstants.QueryPhotoFunc, PluginConstants.UploadPhotoFunc],
        PhotoTypes =
        [
            "ExitAndEntry", "ExitAndEntry_Blue", "IDCard", "ExitAndEntry_Reentry", "ExitAndEntry_Foreigner",
            "DriverLicense"
        ]
    };

    public async Task<EmpTechResult> InvokeAsync(string func, object args)
    {
        return func switch
        {
            PluginConstants.QueryPhotoFunc => await QueryPhotoAsync(args as QueryPhotoArgs),
            PluginConstants.UploadPhotoFunc => await UploadPhotoAsync(args as UploadPhotoArgs),
            _ => throw new NotImplementedException($"{this.PluginMetadata.Description}不支持{func}"),
        };
    }

    public async Task<EmpTechResult> QueryPhotoAsync(QueryPhotoArgs? args)
    {
        try
        {
            if (args!.PhotoType != "IDCard")
            {
                return await _xdPlugin!.InvokeAsync(PluginConstants.QueryPhotoFunc, args);
            }

            var joArgs = new JObject
            {
                ["ACTION"] = "QUERY_STATE"
            };

            var joParams = new JObject
            {
                ["UID"] = this._option.CurrentValue.UID,
                ["DID"] = this._option.CurrentValue.DID,
                ["PWD"] = this._option.CurrentValue.PWD,
                ["FILE_ID"] = _fileId
            };

            joArgs["DATA"] = joParams;
            var Args = new JObject
            {
                ["json"] = HttpUtility.UrlEncode(joArgs.ToString())
            };

            var strArgs = JsonConvert.SerializeObject(Args);

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            // 创建请求内容
            using var content = new StringContent(strArgs, Encoding.UTF8, "application/x-www-form-urlencoded");

            // 发送请求
            using var response = await client.PostAsync(this._option.CurrentValue.QueryUrl, content);
            response.EnsureSuccessStatusCode();
            var responseResult = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}照片查询返回结果：{responseResult}", this.PluginMetadata.Description,
                responseResult);

            var joRet = (JObject)JsonConvert.DeserializeObject(responseResult);

            var result = new DetectModel();

            if (joRet["RESULT"].ToString() == "0") //成功
            {
                //检测结果（ ）主要判断-1照片不合格、0未分配、9合格
                var FILE_STATE = joRet["DATA"]["FILE_STATE"].ToString();
                var errMsg = joRet["DATA"]["ERROR_MSG"].ToString();
                var sMsg = joRet["DATA"]["S_MSG"].ToString();
                switch (FILE_STATE)
                {
                    case "-1":
                        result.DetectType = DetectType.NG;
                        result.Message = errMsg; //错误描述
                        SaveFailedPhoto(errMsg);
                        return new EmpTechGenericityResult<DetectModel>(false, "", result);
                    case "5":
                        result.DetectType = DetectType.NG;
                        result.Message = "机检不合格。" + sMsg;
                        SaveFailedPhoto(errMsg);
                        return new EmpTechGenericityResult<DetectModel>(false, "", result);
                    case "0":
                        result.DetectType = DetectType.Detecting;
                        return new EmpTechGenericityResult<DetectModel>(false, "", result);
                    case "9":
                        result.DetectType = DetectType.OK;
                        result.UsePltCode = true;
                        result.PhotoReceiveNumber = "";
                        if (this._option.CurrentValue.EnableDownloadPhoto)
                        {
                            joArgs["ACTION"] = "DOWN_LOAD_RESULT_IMAGE";
                            var argsStr = JsonConvert.SerializeObject(joArgs);
                            var downloadStr = $"json={HttpUtility.UrlEncode(argsStr)}";
                            var downLoadPath = Path.Combine(this._option.CurrentValue.DownloadPhotoPath,
                                args.IdCardNo + ".jpg");
                            Logger.LogInformation("{PluginDescription}照片下载参数：{downloadStr},下载完整路径:{fullPath}",
                                this.PluginMetadata.Description, downloadStr, downLoadPath);

                            client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                            using var downLoadContent = new StringContent(strArgs, Encoding.UTF8,
                                "application/x-www-form-urlencoded");
                            using var downLoadResponse =
                                await client.PostAsync(this._option.CurrentValue.QueryUrl, content);
                            response.EnsureSuccessStatusCode();
                            var downLoadResponseStr = await response.Content.ReadAsStringAsync();

                            var downLoadObj = (JObject)JsonConvert.DeserializeObject(downLoadResponseStr);
                            if (downLoadObj["RESULT"].ToString() == "0") //成功
                            {
                                FILE_STATE = downLoadObj["DATA"]["FILE_STATE"].ToString(); //检测结果（ ）主要判断-1照片不合格、0未分配、9合格
                                switch (FILE_STATE)
                                {
                                    case "9":
                                        var base64Img = downLoadObj["DATA"]["FILE_BASE_INFOR"].ToString(); //照片base64 
                                        PluginConstants.SaveBase64AsImage(base64Img, downLoadPath);
                                        result.UsePltPhoto = true;
                                        result.PhotoReceivePath = downLoadPath;
                                        //户政查询以及下载成功，传XD平台
                                        var uploadResult =
                                            await _xdPlugin.InvokeAsync(PluginConstants.UploadPhotoFunc, args);
                                        if (!uploadResult.Successed)
                                        {
                                            result.DetectType = DetectType.NG;
                                            result.Message = uploadResult.ErrorMessage;
                                            return new EmpTechGenericityResult<DetectModel>(false, "照片检测失败", result);
                                        }
                                        else
                                        {
                                            //上传XD成功，进行结果查询
                                            var querycount = 0;
                                            var querycountlimit = 10;
                                            while (querycount < querycountlimit)
                                            {
                                                querycount++;
                                                var queryXdResult =
                                                    await _xdPlugin.InvokeAsync(PluginConstants.QueryPhotoFunc, args);
                                                if (queryXdResult.Successed)
                                                {
                                                    var detectResult =
                                                        queryXdResult as EmpTechGenericityResult<DetectModel>;

                                                    switch (detectResult!.Data!.DetectType)
                                                    {
                                                        case DetectType.Detecting:
                                                            await Task.Delay(1000);
                                                            continue;
                                                        case DetectType.NG:
                                                            return detectResult;
                                                        case DetectType.OK:
                                                        {
                                                            if (detectResult.Data.UsePltCode)
                                                                result.PhotoReceiveNumber =
                                                                    detectResult.Data.PhotoReceiveNumber;
                                                            break;
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    return queryXdResult;
                                                }
                                            }
                                        }

                                        break;
                                    default:
                                        return new EmpTechResult(false,
                                            $"下载照片出错:{downLoadObj["DATA"]["ERROR_MSG"].ToString()}");
                                }
                            }
                            else
                            {
                                return new EmpTechResult(false, $"下载照片出错:{downLoadObj["MSG"].ToString()}");
                            }
                        }
                        else
                        {
                            result.UsePltPhoto = false;
                        }

                        return new EmpTechGenericityResult<DetectModel>(true, "", result);
                    default:
                        result.DetectType = DetectType.Detecting;
                        result.Message = joRet["DATA"]["ERROR_MSG"].ToString(); //错误描述
                        return new EmpTechGenericityResult<DetectModel>(false, "", result);
                }
            }

            result.Message = joRet["MSG"].ToString();
            return new EmpTechGenericityResult<DetectModel>(false, "", result);
        }
        catch (Exception e)
        {
            var message = $"{this.PluginMetadata.Description}照片查询失败,错误明细:{e}";
            this.Logger.LogError(message);
            return new EmpTechGenericityResult<int>(false, message, -999);
        }
    }

    public async Task<EmpTechResult> UploadPhotoAsync(UploadPhotoArgs? args)
    {
        try
        {
            if (args!.PhotoType != "IDCard")
            {
                //走雄帝检测平台
                return await _xdPlugin!.InvokeAsync(PluginConstants.UploadPhotoFunc, args);
            }

            var joArgs = new JObject
            {
                ["ACTION"] = "UPLOAD"
            };

            _uploadOrgPhoto = args.OrigPhotoPath;
            _uploadCropPhoto = args.PhotoPath;
            var idCardNo = string.IsNullOrEmpty(args.IdCardNo) ? args.PassportNo : args.IdCardNo;
            var joParams = new JObject
            {
                ["UID"] = this._option.CurrentValue.UID,
                ["DID"] = this._option.CurrentValue.DID,
                ["PWD"] = this._option.CurrentValue.PWD,
                ["USE_TYPE"] = args!.PhotoType switch
                {
                    "IDCard" => "0",
                    "ExitAndEntry" or "ExitAndEntry_Reentry" or "ExitAndEntry_Foreigner" => "2",
                    _ => "1"
                },
                ["SFZHM"] = idCardNo,
                ["PHONE"] = "",
                ["FILE_NAME"] = idCardNo + ".jpg",
                ["FILE_BASE_INFOR"] = PluginConstants.ConvertImageToJpegBase64(args.OrigPhotoPath),
                ["FILE_RESULT_BASE_INFOR"] = PluginConstants.ConvertImageToBase64(args.PhotoPath),
            };
            joArgs["DATA"] = joParams;

            var Args = new JObject
            {
                ["json"] = HttpUtility.UrlEncode(joArgs.ToString())
            };
            var strArgs = JsonConvert.SerializeObject(Args);
            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            // 创建请求内容
            using var content = new StringContent(strArgs, Encoding.UTF8, "application/x-www-form-urlencoded");

            // 发送请求
            using var response = await client.PostAsync(this._option.CurrentValue.Url, content);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}照片上传返回结果：{strCheckResult}", this.PluginMetadata.Description,
                result);

            var joRet = (JObject)JsonConvert.DeserializeObject(result);
            if (joRet?["RESULT"].ToString() == "0") //成功
            {
                _fileId = joRet["DATA"]["FILE_ID"].ToString();
                return new EmpTechGenericityResult<string>(true, "", joRet["DATA"].ToString());
            }

            var message = $"{this.PluginMetadata.Description}照片上传失败,错误码:{joRet["RESULT"]},错误明细:{joRet["MSG"]}";
            this.Logger.LogWarning(message);
            return new EmpTechGenericityResult<string>(false, message);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败,,错误明细:{ex}";
            this.Logger.LogError(message);
            return new EmpTechGenericityResult<string>(false, message);
        }
    }

    private void SaveFailedPhoto(string errMsg)
    {
        if (!this._option.CurrentValue.EnableSaveFailedPhoto) return;
        var SavePath = "D:\\spc_photos\\GLERROR\\" + DateTime.Now.ToString("yyyyMMdd");
        var OrgPath = SavePath + "\\Org\\";
        var CropPath = SavePath + "\\Crop\\";
        if (!Directory.Exists(OrgPath))
            Directory.CreateDirectory(OrgPath);
        if (!Directory.Exists(CropPath))
            Directory.CreateDirectory(CropPath);

        var orgFile = OrgPath + this._fileId + "_" + errMsg + ".jpg";
        var cropFile = CropPath + this._fileId + "_" + errMsg + ".jpg";
        File.Copy(_uploadOrgPhoto, orgFile);
        File.Copy(_uploadCropPhoto, cropFile);
    }
}