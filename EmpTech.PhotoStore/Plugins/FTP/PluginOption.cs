using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.FTP
{
    /// <summary>
    /// FTP上传插件配置项
    /// </summary>
    public class PluginOption : BaseOption<PluginOption>
    {
        [JsonIgnore]
        public override string ConfigFilePath { get; } = "Configs/PhotoStore/FTP.json";

        /// <summary>
        /// FTP服务器IP地址
        /// </summary>
        [OptionDisplay("FTP服务器IP")]
        public string Ip { get; set; }

        /// <summary>
        /// FTP端口号
        /// </summary>
        [OptionDisplay("FTP端口")]
        public int Port { get; set; }

        /// <summary>
        /// FTP登录用户名
        /// </summary>
        [OptionDisplay("登录用户名")]
        public string User { get; set; }

        /// <summary>
        /// FTP登录密码
        /// </summary>
        [OptionDisplay("登录密码")]
        public string Password { get; set; }

        /// <summary>
        /// 目标文件夹
        /// </summary>
        [OptionDisplay("目标文件夹")]
        public string TagetFolder { get; set; }

        /// <summary>
        /// 加密模式
        /// </summary>
        [OptionDisplay("加密模式")]
        public int EncryptionMode { get; set; }

        /// <summary>
        /// 目录格式
        /// </summary>
        [OptionDisplay("目录格式")]
        public string FolderType { get; set; }

        /// <summary>
        /// 传输文件类型
        /// </summary>
        [OptionDisplay("传输文件类型")]
        public string PhotoType { get; set; }

        /// <summary>
        /// 照片命名方式
        /// </summary>
        [OptionDisplay("照片命名方式")]
        public string NameType { get; set; }
    }
}
