namespace EmpTech.QualityValidate.Bases;

/// <summary>
/// 为配置项属性标注中文显示名称，供 UI 控件读取并展示给用户。
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class OptionDisplayAttribute : Attribute
{
    /// <summary>中文显示名称</summary>
    public string DisplayName { get; }

    public OptionDisplayAttribute(string displayName)
    {
        DisplayName = displayName;
    }
}
