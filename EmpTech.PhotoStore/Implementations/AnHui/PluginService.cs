using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.AnHui
{
    /// <summary>
    /// 安徽统一照片库平台
    /// </summary>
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
            Name = "AnHuiPlugin",
            Description = "安徽统一照片库平台",
            Version = "1.21.0907.1",
            Functions = [PluginConstants.QueryPhotoFunc, PluginConstants.UploadPhotoFunc],
            PhotoTypes = []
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
                var url = _option.CurrentValue.Url + "/photoGet";
                var httpClient = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                var parameters = new Dictionary<string, string>
                {
                    { "sfzhm", args.IdCardNo },
                    { "type", TransPhotoType(args.PhotoType) }
                };
                //表单请求
                var content = new FormUrlEncodedContent(parameters);
                using var response = await httpClient.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                var responseContent = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(responseContent))
                    return null;
                var obj = JObject.Parse(responseContent);

                if (obj["code"].ToString().ToLower() == "00")
                {
                    if (obj["data"] == null)
                    {
                        return new EmpTechResult(false, "响应码成功,但是数据为空");
                    }

                    var photos = JObject.Parse(obj["data"].ToString());
                    var data = new JObject
                    {
                        { "Content", photos["img"]!.ToString() },
                        { "IdCardNo", args.IdCardNo },
                        { "UploadTime", photos["scsj"]!.ToString() },
                    };
                    return new EmpTechGenericityResult<JObject>(true, "", data);
                }
                else
                {
                    var message = $"{this.PluginMetadata.Description}查询照片失败,错误码:{obj["code"]},错误明细:{obj["msg"]}";
                    this.Logger.LogWarning(message);
                    return new EmpTechResult(false, message);
                }
            }
            catch (Exception e)
            {
                var message = $"{this.PluginMetadata.Description}查询照片失败,错误明细:{e}";
                this.Logger.LogError(message);
                return new EmpTechResult(false, message);
            }
        }


        public async Task<EmpTechResult> UploadPhotoAsync(UploadPhotoArgs? args)
        {
            var url = _option.CurrentValue.Url + "/photoUpload";
            try
            {
                // 创建 multipart/form-data 内容
                using var content = new MultipartFormDataContent();
                var httpClient = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                // 1. 添加文件（从 Base64 解码）
                var fileBytes = Convert.FromBase64String(args.Base64Content);
                using var fileStream = new MemoryStream(fileBytes);
                using var fileContent = new StreamContent(fileStream);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                // 将文件添加到 multipart 内容中
                content.Add(fileContent, "file", args.FilePath);
                // 2. 添加其他表单参数
                content.Add(new StringContent(args.Base64Content), "img");
                content.Add(new StringContent(args.IdCardNo), "sfzhm");
                content.Add(new StringContent(args.Type), "type");
                content.Add(new StringContent(DateTime.Now.ToString("yyyyMMdd HH:mm:ss")), "cjsj");
                content.Add(new StringContent(_option.CurrentValue.Organization), "cjd");
                // 3. 发送请求
                using var response = await httpClient.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                // 4. 读取响应
                var result = await response.Content.ReadAsStringAsync();
                this.Logger.LogInformation("{PluginDescription}照片上传返回：{Result}", this.PluginMetadata.Description,
                    result);
                var retobj = JObject.Parse(result);
                if (retobj["code"].ToString().ToLower() == "00")
                {
                    return new EmpTechResult(true);
                }

                var message = $"{this.PluginMetadata.Description}照片上传失败,错误码:{retobj["code"]},错误明细:{retobj["msg"]}";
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

        private static string TransPhotoType(string photoType)
        {
            var nRet = photoType switch
            {
                "ExitAndEntry" or "ExitAndEntry_Blue" => "02",
                "IDCard" => "00",
                "DriverLicense" => "01",
                _ => ""
            };
            return nRet;
        }
    }
}