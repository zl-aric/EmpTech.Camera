namespace EmpTech.Camera.Service.WorkFlow;

public class PhotoItem
{
    /// <summary>
    /// 是否已经通过验证
    /// </summary>
    public bool Validated { get; set; }
    
    /// <summary>
    /// 原始照片路径
    /// </summary>
    public string OriginalPath { get; set; }
    
    /// <summary>
    /// 裁切之后的照片路径
    /// </summary>
    public string PhotoPath { get; set; }
    
    /// <summary>
    /// 裁切图是否真的存在,不存在时，PhotoPath的值是 母片
    /// </summary>
    public bool PhotoPathExists { get; set; }

    /// <summary>
    /// 母片
    /// </summary>
    public string MasterPhotoPath { get; set; }
    
    /// <summary>
    /// 未通过检查的原因
    /// </summary>
    public string NotValidatedReason { get; set; }
    
    /// <summary>
    /// 是否可以选择
    /// </summary>
    public bool IsSelectable { get; set; }
}