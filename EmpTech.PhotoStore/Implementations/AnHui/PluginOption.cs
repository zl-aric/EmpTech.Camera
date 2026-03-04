using EmpTech.Core.Option;

namespace EmpTech.PhotoStore.Implementations.AnHui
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
        /// 组织机构
        /// </summary>
        public string Organization { get; set; }
    }
}
