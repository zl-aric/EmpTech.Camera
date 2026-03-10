using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;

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
        [OptionDisplay("服务地址")]
        public string Url { get; set; }

        /// <summary>
        /// 组织机构
        /// </summary>
        [OptionDisplay("组织机构代码")]
        public string Organization { get; set; }
    }
}
