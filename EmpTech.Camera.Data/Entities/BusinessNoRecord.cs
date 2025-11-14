using EmpTech.Camera.Data.Base;

namespace EmpTech.Camera.Data.Entities;

public class BusinessNoRecord : BaseEntity
{
    public string Key { get; set; }
    public int Value { get; set; }
}