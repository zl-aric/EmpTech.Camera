using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.CRJ
{
    public class PluginOption : BaseOption<PluginOption>
    {
        [JsonIgnore]
        public override string ConfigFilePath { get; } = "Configs/PhotoStore/CRJ.json";

        /// <summary>
        /// 地址信息
        /// </summary>
        [OptionDisplay("地址信息")]
        public string Url { get; set; }

        /// <summary>
        /// 转调地址
        /// </summary>
        [OptionDisplay("转调地址")]
        public string TransfersUrl { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        [OptionDisplay("用户名")]
        public string User { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        [OptionDisplay("密码")]
        public string Password { get; set; }

        /// <summary>
        /// 管控平台版本
        /// </summary>
        [OptionDisplay("管控平台版本")]
        public string NewControlPlatform { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [OptionDisplay("设备类型")]
        public string DeviceType { get; set; }

        /// <summary>
        /// 智慧大厅ID
        /// </summary>
        [OptionDisplay("智慧大厅ID")]
        public string OrganizationSerialNumber { get; set; }
    }
}
