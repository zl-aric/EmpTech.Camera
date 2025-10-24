namespace EmpTech.Core;

public class EnumItem<T>
{
    public T Value { get; }
    public string Description { get; }

    public EnumItem(T value, string description)
    {
        Value = value;
        Description = description;
    }

    public override string ToString() => Description;
}
