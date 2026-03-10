using System.Net.Http.Json;
using System.Security.Cryptography;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.CSJ
{
    /// <summary>
    /// 长三角照片库上传接口
    /// </summary>
    [PluginMetadata(
        name: "CSJPlugin",
        version: "1.23.0616.1",
        description: "长三角照片库上传接口",
        functions: [PluginConstants.UploadPhotoFunc, PluginConstants.ComparePhotoFunc],
        photoTypes: ["CSJOrgPhoto"])]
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
                PluginConstants.ComparePhotoFunc => await ComparePhotoAsync(args as ComparePhotoArgs),
                _ => throw new NotImplementedException($"{this.PluginMetadata.Description}不支持{func}"),
            };
        }

        private (string sign, long timestamp) GetSign()
        {
            var timeStampStartTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var timestamp = (long)(DateTime.Now.ToUniversalTime() - timeStampStartTime).TotalSeconds;
            Logger.LogInformation("{PluginDescription}设置时间戳：{timestamp}", this.PluginMetadata.Description,
                timestamp);
            var buffer = System.Text.Encoding.Default.GetBytes(this._option.CurrentValue.AppKey +
                                                               this._option.CurrentValue.AppSecret + timestamp);
            var bufferNew = MD5.HashData(buffer);
            var s = BitConverter.ToString(bufferNew, 0, bufferNew.Length);
            var sign = s.Replace("-", "").ToLower();
            return (sign, timestamp);
        }

        public async Task<EmpTechResult> ComparePhotoAsync(ComparePhotoArgs? args)
        {
            try
            {
                var joParam = new JObject();
                var (sign, timestamp) = this.GetSign();
                joParam["appkey"] = this._option.CurrentValue.AppKey;
                joParam["sign"] = sign;
                joParam["timestamp"] = timestamp;
                joParam["sfhm"] = args.IdCardNo;
                joParam["rxzp"] = PluginConstants.ConvertImageToBase64(args.PhotoPath);
                joParam["userId"] = this._option.CurrentValue.UserId;
                joParam["userName"] = this._option.CurrentValue.UserName;
                joParam["organization"] = this._option.CurrentValue.OrganizationName;
                joParam["organizationId"] = this._option.CurrentValue.OrganizationId;
                joParam["zdbs"] = this._option.CurrentValue.TerminalIPAddress;

                var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
                using var response = await client.PostAsJsonAsync(this._option.CurrentValue.CompareAddress, joParam);
                response.EnsureSuccessStatusCode();
                var responseStr = await response.Content.ReadAsStringAsync();


                var joRet = JObject.Parse(responseStr);
                if (joRet["success"].ToString().ToLower() != "true")
                    return new EmpTechResult(false, joRet["message"].ToString());
                var joData = new JObject
                {
                    ["similarity"] = joRet["data"]["similarity"].ToString(),
                    ["setScore"] = this._option.CurrentValue.CompareThreshold
                };
                return new EmpTechGenericityResult<JObject>(true, "", joData);
            }
            catch (Exception e)
            {
                var message = $"{this.PluginMetadata.Description}照片对比失败,错误明细:{e}";
                this.Logger.LogError(message);
                return new EmpTechResult(false, message);
            }
        }

        public async Task<EmpTechResult> UploadPhotoAsync(UploadPhotoArgs? args)
        {
            try
            {
                //上传交管照片
                var uploadCSJDriverResult = await UploadCSJDriverPhotoAsync(args);
                if (!uploadCSJDriverResult.Successed)
                    return uploadCSJDriverResult;

                //上传长三角照片
                var uploadCSJResult = await UploadCSJPhotoAsync(args!);
                return uploadCSJResult;
            }
            catch (Exception e)
            {
                var message = $"{this.PluginMetadata.Description}照片上传失败,错误明细:{e}";
                this.Logger.LogError(message);
                return new EmpTechResult(false, message);
            }
        }

        private async Task<EmpTechResult> UploadCSJPhotoAsync(UploadPhotoArgs? args)
        {
            var upTypeArr = args.PrintPhotoPath;
            var UpType = upTypeArr.Split(',');
            if (UpType.Length < 3)
                return new EmpTechResult(false, "照片上传类型不足" + upTypeArr);
            var isHX = UpType[0];
            var isHZ = UpType[1];
            var isJG = UpType[2];
            var isForeign = "0";
            var isOther = "0";
            var lb = new BZLB(isHX, isHZ, isJG, isForeign, isOther);
            Logger.LogInformation("上传类型HX,HZ,JG：{isHX},{isHZ},{isJG} 类型Code:{bzlx} 类型名称:{bzlxDes}", isHX, isHZ, isJG,
                lb.bzlx,
                lb.GetBZLXMC());

            var ImgArr = args.PhotoPath;
            var Img = ImgArr.Split(',');
            if (Img.Length < 4)
                return new EmpTechResult(false, "照片数量不足");
            var crjzp = Img[0];
            var sfzzp = Img[1];
            var jgzp = Img[2];
            var ytzp = Img[3];
            var yt = args.OrigPhotoPath;
            Logger.LogInformation("出入境照片 {crjzp}", crjzp);
            Logger.LogInformation("身份证照片 {sfzzp}", sfzzp);
            Logger.LogInformation("交管照片 {jgzp}", jgzp);
            Logger.LogInformation("长三角母片 {ytzp}", ytzp);
            Logger.LogInformation("原图 {yt}", yt);
            if (isHX == "1" && !File.Exists(crjzp))
                return new EmpTechResult(false, "出入境图片为空");
            if (isHZ == "1" && !File.Exists(sfzzp))
                return new EmpTechResult(false, "身份证图片为空");
            if (isJG == "1" && !File.Exists(jgzp))
                return new EmpTechResult(false, "交管图片为空");
            if (!File.Exists(ytzp))
                return new EmpTechResult(false, "母片图片为空");
            if (!File.Exists(yt))
                return new EmpTechResult(false, "原图图片为空");

            var cropbase64_hx = PluginConstants.ConvertImageToBase64(crjzp);
            var cropbase64_sfz = PluginConstants.ConvertImageToBase64(sfzzp);
            var cropbase64_jg = PluginConstants.ConvertImageToBase64(jgzp);
            var origbase64 = PluginConstants.ConvertImageToBase64(ytzp);
            var orgbase64 = PluginConstants.ConvertImageToJpegBase64(yt);

            var ja = new JArray
            {
                new JObject
                {
                    ["qtzplb"] = "",
                    ["qtzplbmc"] = "",
                    ["qtzpnr"] = ""
                }
            };

            var (sign, timestamp) = this.GetSign();
            var xm = args.IdCardName;
            if (string.IsNullOrEmpty(xm))
            {
                xm = "佚名";
            }

            var zjzl = args.BackImage switch
            {
                "inputhz" => this._option.CurrentValue.PassportTypeCode,
                "inputga" => this._option.CurrentValue.PermitTypeCode,
                "inputjgz" => this._option.CurrentValue.MilitaryOfficerTypeCode,
                _ => ""
            };

            var joParam = new JObject
            {
                ["appkey"] = this._option.CurrentValue.AppKey,
                ["sign"] = sign,
                ["timestamp"] = timestamp,
                ["zjhm"] = args.IdCardNo,
                ["zjxm"] = xm,
                ["gjdq"] = "中国",
                ["gjdqdm"] = "CHN",
                ["zjzl"] = zjzl,
                ["pzblzjlbdm"] = lb.bzlx,
                ["pzblzjlbmc"] = lb.GetBZLXMC(),
                ["sjfl"] = this._option.CurrentValue.DataType,
                ["zply"] = "1",
                ["cjdbh"] = this._option.CurrentValue.CollectionSiteNo,
                ["pscjsj"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ["yt"] = lb.GetBZLXMC(),
                ["xpgs"] = "jpg",
                ["ysmpzp"] = origbase64,
                ["jszzp"] = cropbase64_jg,
                ["sfzzp"] = cropbase64_sfz,
                ["crjzp"] = cropbase64_hx,
                ["qtzp"] = ja,
                ["xpyxq"] = DateTime.Now.AddDays(1798).ToString("yyyy-MM-dd HH:mm:ss"),
                ["zpzjjg"] = "1",
                ["sfrkcrj"] = isHX,
                ["sfrkhj"] = isHZ,
                ["sfrkjsz"] = isJG,
                ["ssckyw"] = this._option.CurrentValue.BusinessType,
                ["cjfs"] = "3",
                ["cjsbxh"] = this._option.CurrentValue.CollectionDeviceType,
                ["cjsbmc"] = this._option.CurrentValue.CollectionDeviceName,
                ["cjrjbbh"] = this._option.CurrentValue.CollectionSoftwareVersion,
                ["ysxpdt"] = orgbase64,
                ["slbn"] = "",
                ["rkcrjjg"] = "",
                ["rkhjjg"] = "",
                ["rkjsz"] = ""
            };

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var response =
                await client.PostAsJsonAsync(this._option.CurrentValue.Url, joParam);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();

            var result = JObject.Parse(responseStr);
            return result["code"].ToString() == "0"
                ? new EmpTechResult(true)
                : new EmpTechResult(false, result["message"].ToString());
        }

        private async Task<EmpTechResult> UploadCSJDriverPhotoAsync(UploadPhotoArgs args)
        {
            var (sign, timestamp) = this.GetSign();
            var ImgArr = args.PhotoPath;
            var Img = ImgArr.Split(',');
            var jgzp = Img[2];
            var joParam = new JObject
            {
                ["appkey"] = this._option.CurrentValue.AppKey,
                ["sign"] = sign,
                ["timestamp"] = timestamp,
                ["gmsfhm"] = args.IdCardNo,
                ["jszzp"] = PluginConstants.ConvertImageToBase64(jgzp),
                ["ywid"] = "Emperor" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                ["cjdbh"] = this._option.CurrentValue.CollectionSiteNo,
                ["czygmsfhm"] = this._option.CurrentValue.DeviceManagerIdCardNo,
                ["czyxm"] = this._option.CurrentValue.DeviceManagerName
            };

            var client = this.HttpClientFactory.CreateClient(this.PluginMetadata.Name);
            using var response =
                await client.PostAsJsonAsync(this._option.CurrentValue.DrivingLicenceUploadAddress, joParam);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();

            var jObj = JObject.Parse(responseStr);
            return jObj["success"].ToString().ToLower() == "false"
                ? new EmpTechResult(false, jObj["message"].ToString())
                : new EmpTechResult(true);
        }
    }
}