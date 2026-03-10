using System.Text;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.ChongQing;

[PluginMetadata(
    name: "ChongQingPlugin",
    version: "1.21.0628.1",
    description: "重庆质检平台",
    functions: [PluginConstants.QueryPhotoFunc, PluginConstants.UploadPhotoFunc],
    photoTypes: [])]
public class PluginService : IPhotoStorePlugin
{
    private readonly IOptionsMonitor<PluginOption> _option;
    private string _fileId;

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
    public PluginMetadata PluginMetadata => IPhotoStorePlugin.GetMetadata<PluginService>();

    public async Task<EmpTechResult> InvokeAsync(string func, object args)
    {
        return func switch
        {
            PluginConstants.QueryPhotoFunc => await QueryPhotoAsync(args as QueryPhotoArgs),
            PluginConstants.UploadPhotoFunc => await UploadPhotoAsync(args as UploadPhotoArgs),
            _ => throw new NotImplementedException($"{this.PluginMetadata.Description}不支持{func}"),
        };
    }

    /// <summary>
    /// 返回对象中  Data为int型
    /// -1照片不合格、人工坐席繁忙、9合格
    /// -99 请求返回结果不符合要求
    /// -999 一般是发生未知的异常
    /// 其他错误码是未知错误码
    /// </summary>
    /// <param name="args"></param>
    /// <returns></returns>
    public async Task<EmpTechResult> QueryPhotoAsync(QueryPhotoArgs? args)
    {
        try
        {
            var joArgs = new JObject
            {
                ["ACTION"] = "QUERY_STATE",
                ["USER"] = this._option.CurrentValue.LoginUserName, //自助设备接入全国系统的账号
                ["PASSWORD"] = this._option.CurrentValue.LoginPassWord //自助设备接口全国系统账号的密码
            };

            var joParams = new JObject
            {
                ["FILE_ID"] = _fileId
            };

            joArgs["DATA"] = joParams;
            var Args = new JObject
            {
                ["json"] = joArgs.ToString()
            };

            var strArgs = JsonConvert.SerializeObject(Args);

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            // 创建请求内容
            using var content = new StringContent(strArgs, Encoding.UTF8, "application/json");

            // 发送请求
            using var response = await client.PostAsync(this._option.CurrentValue.QueryUrl, content);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            Logger.LogInformation("{PluginDescription}照片查询返回结果：{strCheckResult}", this.PluginMetadata.Description,
                result);

            var joRet = (JObject)JsonConvert.DeserializeObject(result);
            if (joRet["RESULT"].ToString() == "0") //成功
            {
                //检测结果（ ）主要判断-1照片不合格、0未分配、9合格
                var FILE_STATE = joRet["DATA"]["FILE_STATE"].ToString();
                switch (FILE_STATE)
                {
                    case "-1":
                        var errorMsg = joRet["DATA"]["ERROR_MSG"].ToString(); //错误描述 
                        return new EmpTechGenericityResult<int>(false, errorMsg, -1);
                    case "0":
                        return new EmpTechGenericityResult<int>(false, "人工坐席繁忙", 0);
                    case "9":
                        return new EmpTechGenericityResult<int>(true);
                    default:
                        return new EmpTechGenericityResult<int>(false, "未知的状态码", int.Parse(FILE_STATE));
                }
            }

            return new EmpTechGenericityResult<int>(false, joRet["MSG"].ToString(), -99);
        }
        catch (Exception e)
        {
            var message = $"{this.PluginMetadata.Description}照片查询失败,,错误明细:{e}";
            this.Logger.LogError(message);
            return new EmpTechGenericityResult<int>(false, message, -999);
        }
    }

    public async Task<EmpTechResult> UploadPhotoAsync(UploadPhotoArgs? args)
    {
        try
        {
            var joArgs = new JObject
            {
                ["ACTION"] = "UPLOAD",
                ["USER"] = this._option.CurrentValue.LoginUserName, //自助设备接入全国系统的账号
                ["PASSWORD"] = this._option.CurrentValue.LoginPassWord //自助设备接口全国系统账号的密码
            };

            var idCardNo = string.IsNullOrEmpty(args.IdCardNo) ? args.PassportNo : args.IdCardNo;
            var joParams = new JObject
            {
                ["USE_TYPE"] = args!.PhotoType switch
                {
                    "IDCard" => "0",
                    "ExitAndEntry" or "ExitAndEntry_Reentry" or "ExitAndEntry_Foreigner" => "2",
                    _ => "1"
                },
                ["SFZHM"] = idCardNo,
                ["PHONE"] = "",
                ["FILE_NAME"] = idCardNo + ".jpg",
                ["FILE_BASE_INFOR"] = PluginConstants.ConvertImageToJpegBase64(args.PhotoPath),
                ["FILE_RESULT_BASE_INFOR"] = PluginConstants.ConvertImageToBase64(args.PhotoPath),
            };
            joArgs["DATA"] = joParams;

            var Args = new JObject
            {
                ["json"] = joArgs.ToString()
            };
            var strArgs = JsonConvert.SerializeObject(Args);
            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            // 创建请求内容
            using var content = new StringContent(strArgs, Encoding.UTF8, "application/json");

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
                return new EmpTechResult(true);
            }

            var message = $"{this.PluginMetadata.Description}照片上传失败,错误码:{joRet["RESULT"]},错误明细:{joRet["MSG"]}";
            this.Logger.LogWarning(message);
            return new EmpTechResult(false, message);
        }
        catch (Exception ex)
        {
            var message = $"{this.PluginMetadata.Description}照片上传失败,,错误明细:{ex}";
            this.Logger.LogError(message);
            return new EmpTechResult(false, message);
        }
    }
}