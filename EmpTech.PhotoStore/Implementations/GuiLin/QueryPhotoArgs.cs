namespace EmpTech.PhotoStore.Implementations.GuiLin;

public class QueryPhotoArgs : XD.QueryPhotoArgs
{
    public required string IdCardNo { get; set; }

    public string PhotoType { get; set; } = "";
}