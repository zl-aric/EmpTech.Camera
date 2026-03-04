using EmpTech.Core.Option;

namespace EmpTech.PhotoStore.Implementations.CRJ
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

        /// <summary>
        /// 转调地址
        /// </summary>
        public string TransfersUrl { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string User { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 管控平台版本
        /// </summary>
        public string NewControlPlatform { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        public string DeviceType { get; set; }
        
        /// <summary>
        /// 智慧大厅ID
        /// </summary>
        public string OrganizationSerialNumber { get; set; }
    }
}
