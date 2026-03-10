namespace EmpTech.PhotoStore.Bases;

/// <summary>
/// 照片存储插件元数据标注，用于描述插件的基本信息。
/// 在实现 <see cref="Interfaces.IPhotoStorePlugin"/> 的类上使用此 Attribute，
/// 接口的 <c>PluginMetadata</c> 属性会通过反射自动读取此标注，无需手动实例化。
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class PluginMetadataAttribute : Attribute
{
    /// <summary>插件名称，同时作为服务注册 Key</summary>
    public string Name { get; }

    /// <summary>插件版本号，格式建议：主版本.年份.月日.修订号（如 1.24.0613.1）</summary>
    public string Version { get; }

    /// <summary>插件描述</summary>
    public string Description { get; }

    /// <summary>
    /// 插件支持的功能列表，取值参见 <see cref="PluginConstants"/>
    /// （如 QueryPhoto、UploadPhoto、ComparePhoto 等）
    /// </summary>
    public string[] Functions { get; }

    /// <summary>
    /// 插件支持的照片类型列表（如 ExitAndEntry、IDCard、DriverLicense 等），
    /// 为空时表示支持所有类型
    /// </summary>
    public string[] PhotoTypes { get; }

    /// <param name="name">插件名称</param>
    /// <param name="version">版本号</param>
    /// <param name="description">描述</param>
    /// <param name="functions">支持的功能，使用 <see cref="PluginConstants"/> 中的常量</param>
    /// <param name="photoTypes">支持的照片类型，为空时传入空数组</param>
    public PluginMetadataAttribute(
        string name,
        string version,
        string description,
        string[] functions,
        string[] photoTypes)
    {
        Name = name;
        Version = version;
        Description = description;
        Functions = functions;
        PhotoTypes = photoTypes;
    }

    /// <summary>
    /// 将 Attribute 转换为 <see cref="PluginMetadata"/> 对象
    /// </summary>
    internal PluginMetadata ToMetadata() => new()
    {
        Name = Name,
        Version = Version,
        Description = Description,
        Functions = [.. Functions],
        PhotoTypes = [.. PhotoTypes],
    };
}
