using EmpTech.Core;
using Microsoft.Extensions.Logging;

namespace EmpTech.PhotoStore.Bases
{
    /// <summary>
    /// 照片存储接口，定义了照片存储相关的操作和功能
    /// </summary>
    public interface IPhotoStorePlugin
    {
        IHttpClientFactory HttpClientFactory { get; init; }
        ILogger Logger { get; init; }

        /// <summary>
        /// 插件元数据，由实现类通过 <see cref="IPhotoStorePlugin.GetMetadata{T}"/> 一行实现。
        /// </summary>
        PluginMetadata PluginMetadata { get; }

        /// <summary>
        /// 通过反射从 <see cref="PluginMetadataAttribute"/> 读取元数据的静态辅助方法。
        /// 实现类的 PluginMetadata 属性只需写：
        /// <code>public PluginMetadata PluginMetadata => IPhotoStorePlugin.GetMetadata&lt;PluginService&gt;();</code>
        /// </summary>
        static PluginMetadata GetMetadata<T>() where T : IPhotoStorePlugin
            => typeof(T)
                .GetCustomAttributes(typeof(PluginMetadataAttribute), false)
                .OfType<PluginMetadataAttribute>()
                .FirstOrDefault()
                ?.ToMetadata()
                ?? throw new InvalidOperationException(
                    $"插件 {typeof(T).FullName} 未标注 [PluginMetadata] Attribute");

        /// <summary>
        /// 上传照片，参数统一使用 UploadArgs，返回一个包含上传结果的 EmpTechResult 对象
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public Task<EmpTechResult> UploadAsync(UploadArgs args);
    }
}