using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Interfaces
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
        /// 调用插件的功能方法，func参数指定要调用的功能名称，args参数为调用该功能所需的参数，返回一个包含调用结果的EmpTechGenericityResult对象
        /// </summary>
        /// <param name="func"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public Task<EmpTechResult> InvokeAsync(string func, object args);
    }
}