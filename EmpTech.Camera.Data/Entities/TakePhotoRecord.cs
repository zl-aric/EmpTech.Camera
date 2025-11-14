using EmpTech.Camera.Data.Base;

namespace EmpTech.Camera.Data.Entities;

/// <summary>
/// 拍照记录
/// </summary>
public class TakePhotoRecord : BaseEntity
{
    /// <summary>
    /// 证件号码
    /// </summary>
    public string DocumentNo { get; set; }
}