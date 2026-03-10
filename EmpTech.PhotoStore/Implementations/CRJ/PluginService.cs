using System.Net.Http.Json;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.CRJ
{
    /// <summary>
    /// 出入境管控平台配置项
    /// </summary>
    [PluginMetadata(
        name: "CRJPlugin",
        version: "1.21.0106.1",
        description: "出入境管控平台",
        functions: [PluginConstants.UploadPhotoFunc],
        photoTypes: ["ExitAndEntry", "ExitAndEntry_Blue"])]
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
            var (success, token) = await GetTokenAsync();
            if (success)
            {
                try
                {
                    var joContent = new JObject();
                    var method = "";

                    if (this._option.CurrentValue.NewControlPlatform == "1")
                    {
                        joContent["idCardNo"] = args.IdCardNo;
                        joContent["deviceNo"] = this._option.CurrentValue.User;
                        joContent["dwbh"] = this._option.CurrentValue.OrganizationSerialNumber;
                        joContent["deviceType"] = this._option.CurrentValue.DeviceType;
                        joContent["photocode"] = args.SerialNumber;
                        method = "PY025";
                    }
                    else
                    {
                        joContent["idCard"] = args.IdCardNo;
                        joContent["photoClient"] = "1";
                        joContent["device"] = this._option.CurrentValue.User;
                        method = "PY015";
                    }

                    var strBase64Image = PluginConstants.ConvertImageToBase64(args.PhotoPath);
                    joContent["img"] = strBase64Image;

                    var joParams = new JObject
                    {
                        ["url_path"] = this._option.CurrentValue.TransfersUrl,
                        ["type"] = "POST",
                        ["params_json"] = joContent
                    };

                    var joArgs = new JObject
                    {
                        ["code"] = method,
                        ["params"] = joParams
                    };
                    var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                    client.DefaultRequestHeaders.Add("Authorization", "Basic " + token);
                    using var response = await client.PostAsJsonAsync(this._option.CurrentValue.Url, joArgs);
                    response.EnsureSuccessStatusCode();
                    var responseStr = await response.Content.ReadAsStringAsync();
                    Logger.LogInformation("{PluginDescription}照片查询返回结果：{strCheckResult}",
                        this.PluginMetadata.Description,
                        responseStr);
                    var joRet = (JObject)JsonConvert.DeserializeObject(responseStr);
                    var msg = "";
                    if (joRet["result_code"].ToString() == "0")
                    {
                        msg = joRet["data"]["msg"].ToString();
                        var code = joRet["data"]["code"].ToString();
                        if ((this._option.CurrentValue.NewControlPlatform == "0" && code == "0" ||
                             (this._option.CurrentValue.NewControlPlatform == "1" && code == "200")))
                        {
                            var photoReceiveNumber = joRet["data"]["data"]["photocode"].ToString();
                            var joData = new JObject
                            {
                                ["PhotoReceiveNumber"] = photoReceiveNumber
                            };
                            return new EmpTechGenericityResult<JObject>(true, msg, joData);
                        }
                        else
                        {
                            return new EmpTechResult(false, msg);
                        }
                    }
                    else
                    {
                        msg = joRet["result_msg"].ToString();
                        return new EmpTechResult(false, msg);
                    }
                }
                catch (Exception e)
                {
                    var message = $"{this.PluginMetadata.Description}照片上传失败,错误明细:{e}";
                    this.Logger.LogError(message);
                    return new EmpTechResult(false, message);
                }
            }
            else
            {
                return new EmpTechResult(false, "获取Token失败");
            }
        }

        private async Task<(bool, string)> GetTokenAsync()
        {
            try
            {
                var joArgs = new JObject
                {
                    ["code"] = "PY001"
                };
                var joParams = new JObject
                {
                    ["device_sn"] = this._option.CurrentValue.User,
                    ["password"] = this._option.CurrentValue.Password
                };
                joArgs["params"] = joParams;

                var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                using var response = await client.PostAsJsonAsync(this._option.CurrentValue.Url, joArgs);
                response.EnsureSuccessStatusCode();
                var responseStr = await response.Content.ReadAsStringAsync();
                var joRet = (JObject)JsonConvert.DeserializeObject(responseStr);
                if (joRet["result_code"].ToString() == "0")
                {
                    var token = joRet["data"]["token"].ToString();
                    Logger.LogInformation("{PluginDescription}获取Token成功：{token}", this.PluginMetadata.Description,
                        token);

                    return (true, token);
                }

                Logger.LogInformation("{PluginDescription}获取Token失败,错误码：{code}", this.PluginMetadata.Description,
                    joRet["result_code"].ToString());
                return (false, "");
            }
            catch (Exception e)
            {
                Logger.LogError("{PluginDescription}获取Token失败,异常信息：{code}", this.PluginMetadata.Description,
                    e.ToString());
                return (false, "");
            }
        }
    }
}