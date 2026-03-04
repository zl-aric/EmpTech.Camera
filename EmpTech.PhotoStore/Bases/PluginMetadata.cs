namespace EmpTech.PhotoStore.Bases
{
    /// <summary>
    /// 插件信息
    /// </summary>
    public class PluginMetadata
    {
        /// <summary>
        /// 插件名称
        /// </summary>
        public string Name { get; init; }
        /// <summary>
        /// 插件版本
        /// </summary>
        public string Version { get; init; }
        /// <summary>
        /// 插件描述
        /// </summary>
        public string Description { get; init; }

        /// <summary>
        /// 支持的功能列表，例如：照片存储、照片处理等
        /// </summary>
        public List<string> Functions { get; init; }

        /// <summary>
        /// 支持的照片类型列表，如：出入境，身份证。是否需要待定
        /// </summary>
        public List<string> PhotoTypes { get; init; }

    }
}
