namespace EmpTech.PhotoStore.Implementations.XD;

public class DetectResult
{
    public string PhotoReceiveNumber { get; set; } = "";
    public string PhotoReceivePath { get; set; } = "";
    public DetectType DetectType { get; set; } = DetectType.Detecting;
    public string Message { get; set; } = "";
    public bool UsePltCode { get; set; } = false;
    public bool UsePltPhoto { get; set; } = false;
    public string errPhoto { get; set; } = "";
    public string compositePhoto { get; set; } = "";
}