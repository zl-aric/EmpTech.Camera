using EmpTech.Core.Option;

namespace EmpTech.PhotoStore.Implementations.FTP
{
    /// <summary>
    /// FTP上传插件配置项
    /// </summary>
    public class PluginOption : BaseOption<PluginOption>
    {
        public string Ip { get; set; }

        public int Port { get; set; }

        public string User { get; set; }
        
        public string Password { get; set; }

        /// <summary>
        /// 目标文件夹
        /// </summary>
        public string TagetFolder { get; set; }

        /// <summary>
        /// 加密模式
        /// </summary>
        public int EncryptionMode { get; set; }

        /// <summary>
        /// 目录格式
        /// </summary>
        public string FolderType { get; set; }

        /// <summary>
        /// 传输文件类型
        /// </summary>
        public string PhotoType { get; set; }

        /// <summary>
        /// 照片命名方式
        /// </summary>
        public string NameType { get; set; }
    }
}
