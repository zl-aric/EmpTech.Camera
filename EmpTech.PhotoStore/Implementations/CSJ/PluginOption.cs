using EmpTech.Core.Option;

namespace EmpTech.PhotoStore.Implementations.CSJ
{
    /// <summary>
    /// 安徽统一照片库平台配置项
    /// </summary>
    public class PluginOption : BaseOption<PluginOption>
    {
        /// <summary>
        /// 地址信息
        /// </summary>
        public string Url { get; set; }

        public string AppKey { get; set; }

        public string AppSecret { get; set; }

        /// <summary>
        /// 数据分类
        /// </summary>
        public string DataType { get; set; }

        /// <summary>
        /// 采集点编号
        /// </summary>
        public string CollectionSiteNo { get; set; }

        /// <summary>
        /// 所属窗口业务
        /// </summary>
        public string BusinessType { get; set; }

        /// <summary>
        /// 采集设备型号
        /// </summary>
        public string CollectionDeviceType { get; set; }

        /// <summary>
        /// 采集设备名称
        /// </summary>
        public string CollectionDeviceName { get; set; }
        
        /// <summary>
        /// 采集软件版本号
        /// </summary>
        public string CollectionSoftwareVersion { get; set; }


        /// <summary>
        /// 驾驶证上传地址
        /// </summary>
        public string DrivingLicenceUploadAddress { get; set; }

        /// <summary>
        /// 驾驶证业务ID
        /// </summary>
        public string DrivingLicenceBusinessId { get; set; }

        /// <summary>
        /// 设备管理员身份证号码
        /// </summary>
        public string DeviceManagerIdCardNo { get; set; }

        /// <summary>
        /// 设备管理员姓名
        /// </summary>
        public string DeviceManagerName { get; set; }
        
        /// <summary>
        /// 护照类型编码
        /// </summary>
        public string PassportTypeCode { get; set; }

        /// <summary>
        /// 港澳证类型编码
        /// </summary>
        public string PermitTypeCode { get; set; }
        
        /// <summary>
        /// 军官证类型编码
        /// </summary>
        public string MilitaryOfficerTypeCode { get; set; }

        /// <summary>
        /// 人像对比地址
        /// </summary>
        public string CompareAddress { get; set; }

        /// <summary>
        /// 用户Id
        /// </summary>
        public string UserId { get; set; }
        
        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 组织机构名称
        /// </summary>
        public string OrganizationName { get; set; }

        /// <summary>
        /// 组织机构ID
        /// </summary>
        public string OrganizationId { get; set; }

        /// <summary>
        /// 终端IP地址
        /// </summary>
        public string TerminalIPAddress { get; set; }

        /// <summary>
        /// 对比合格分数，即阈值
        /// </summary>
        public string CompareThreshold { get; set; }
    }
}