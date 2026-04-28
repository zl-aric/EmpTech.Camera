using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.CSJ
{
    /// <summary>
    /// 长三角照片库配置项
    /// </summary>
    public class PluginOption : BaseOption<PluginOption>
    {
        [JsonIgnore]
        public override string ConfigFilePath { get; } = "Configs/PhotoStore/CSJ.json";

        /// <summary>
        /// 地址信息
        /// </summary>
        [OptionDisplay("地址信息")]
        public string Url { get; set; }

        /// <summary>
        /// 应用Key
        /// </summary>
        [OptionDisplay("应用Key (AppKey)")]
        public string AppKey { get; set; }

        /// <summary>
        /// 应用密钥
        /// </summary>
        [OptionDisplay("应用密钥 (AppSecret)")]
        public string AppSecret { get; set; }

        /// <summary>
        /// 数据分类
        /// </summary>
        [OptionDisplay("数据分类")]
        public string DataType { get; set; }

        /// <summary>
        /// 采集点编号
        /// </summary>
        [OptionDisplay("采集点编号")]
        public string CollectionSiteNo { get; set; }

        /// <summary>
        /// 所属窗口业务
        /// </summary>
        [OptionDisplay("所属窗口业务")]
        public string BusinessType { get; set; }

        /// <summary>
        /// 采集设备型号
        /// </summary>
        [OptionDisplay("采集设备型号")]
        public string CollectionDeviceType { get; set; }

        /// <summary>
        /// 采集设备名称
        /// </summary>
        [OptionDisplay("采集设备名称")]
        public string CollectionDeviceName { get; set; }

        /// <summary>
        /// 采集软件版本号
        /// </summary>
        [OptionDisplay("采集软件版本")]
        public string CollectionSoftwareVersion { get; set; }

        /// <summary>
        /// 驾驶证上传地址
        /// </summary>
        [OptionDisplay("驾驶证上传地址")]
        public string DrivingLicenceUploadAddress { get; set; }

        /// <summary>
        /// 驾驶证业务ID
        /// </summary>
        [OptionDisplay("驾驶证业务ID")]
        public string DrivingLicenceBusinessId { get; set; }

        /// <summary>
        /// 设备管理员身份证号码
        /// </summary>
        [OptionDisplay("管理员身份证号")]
        public string DeviceManagerIdCardNo { get; set; }

        /// <summary>
        /// 设备管理员姓名
        /// </summary>
        [OptionDisplay("管理员姓名")]
        public string DeviceManagerName { get; set; }

        /// <summary>
        /// 护照类型编码
        /// </summary>
        [OptionDisplay("护照类型编码")]
        public string PassportTypeCode { get; set; }

        /// <summary>
        /// 港澳证类型编码
        /// </summary>
        [OptionDisplay("港澳证类型编码")]
        public string PermitTypeCode { get; set; }

        /// <summary>
        /// 军官证类型编码
        /// </summary>
        [OptionDisplay("军官证类型编码")]
        public string MilitaryOfficerTypeCode { get; set; }

        /// <summary>
        /// 人像对比地址
        /// </summary>
        [OptionDisplay("人像对比地址")]
        public string CompareAddress { get; set; }

        /// <summary>
        /// 用户Id
        /// </summary>
        [OptionDisplay("用户ID")]
        public string UserId { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        [OptionDisplay("用户姓名")]
        public string UserName { get; set; }

        /// <summary>
        /// 组织机构名称
        /// </summary>
        [OptionDisplay("组织机构名称")]
        public string OrganizationName { get; set; }

        /// <summary>
        /// 组织机构ID
        /// </summary>
        [OptionDisplay("组织机构ID")]
        public string OrganizationId { get; set; }

        /// <summary>
        /// 终端IP地址
        /// </summary>
        [OptionDisplay("终端IP地址")]
        public string TerminalIPAddress { get; set; }

        /// <summary>
        /// 对比合格分数，即阈値
        /// </summary>
        [OptionDisplay("对比阈値分数")]
        public string CompareThreshold { get; set; }
    }
}