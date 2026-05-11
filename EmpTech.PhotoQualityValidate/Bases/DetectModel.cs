namespace EmpTech.QualityValidate.Bases;

/// <summary>
/// 校验结果
/// </summary>
public class DetectModel
{
    public string PhotoReceiveNumber { get; set; } = "";
    public string PhotoReceivePath { get; set; } = "";
    public DetectType DetectType { get; set; } = DetectType.Detecting;
    public bool UsePltCode { get; set; } = false;
    public bool UsePltPhoto { get; set; } = false;
    public string ErrPhoto { get; set; } = "";
    public string CompositePhoto { get; set; } = "";
}