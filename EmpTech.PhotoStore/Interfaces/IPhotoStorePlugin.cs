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

        PluginMetadata PluginMetadata { get; }

        /// <summary>
        /// 调用插件的功能方法，func参数指定要调用的功能名称，args参数为调用该功能所需的参数，返回一个包含调用结果的EmpTechGenericityResult对象
        /// </summary>
        /// <param name="func"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public Task<EmpTechResult> InvokeAsync(string func, object args);
    }
}