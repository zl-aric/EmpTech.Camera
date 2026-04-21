using EmpTech.Core;
using Microsoft.Extensions.Logging;

namespace EmpTech.QualityValidate.Bases;

/// <summary>
/// 照片质量验证接口
/// </summary>
public interface IPhotoQualityValidate
{
    IHttpClientFactory HttpClientFactory { get; init; }
    ILogger Logger { get; init; }

    /// <summary>
    /// 插件元数据，由实现类通过 <see cref="IPhotoQualityValidate.GetMetadata{T}"/> 一行实现。
    /// </summary>
    PluginMetadata PluginMetadata { get; }

    /// <summary>
    /// 通过反射从 <see cref="PluginMetadataAttribute"/> 读取元数据的静态辅助方法。
    /// 实现类的 PluginMetadata 属性只需写：
    /// <code>public PluginMetadata PluginMetadata => IPhotoQualityValidate.GetMetadata&lt;PluginService&gt;();</code>
    /// </summary>
    static PluginMetadata GetMetadata<T>() where T : IPhotoQualityValidate
        => typeof(T)
               .GetCustomAttributes(typeof(PluginMetadataAttribute), false)
               .OfType<PluginMetadataAttribute>()
               .FirstOrDefault()
               ?.ToMetadata()
           ?? throw new InvalidOperationException(
               $"插件 {typeof(T).FullName} 未标注 [PluginMetadata] Attribute");
    
    
    /// <summary>
    /// 照片质量检测
    /// </summary>
    /// <param name="args"></param>
    /// <returns></returns>
    public Task<EmpTechGenericityResult<DetectModel>> ValidateAsync(ValidateArgs args);


    /// <summary>
    /// 强制通过,当照片质量检测失败时，可以调用此方法强制通过 目前只有雄帝检测平台使用
    /// </summary>
    /// <returns></returns>
    public Task<EmpTechResult> ForceThroughAsync();
    
    /// <summary>
    /// 确认,当照片质量检测失败时，可以调用此方法确认 目前只有雄帝检测平台使用
    /// </summary>
    /// <returns></returns>
    public Task<EmpTechResult> ConfirmAsync();
}