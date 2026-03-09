namespace EmpTech.PhotoStore.Implementations.XD;

public class UploadPhotoArgs
{
    /// <summary>
    /// 是否是特检
    /// </summary>
    public bool IsSpecial { get; set; } = false;
    public string IdCardNo { get; set; } = "";
    public string IdCardName { get; set; } = "";
    public string OrigPhotoPath { get; set; } = "";
    public string PhotoPath { get; set; } = "";
    public string PhotoType { get; set; } = "";
    public string PassportNo { get; set; } = "";
    public string PhotoMPPath { get; set; } = "";
}