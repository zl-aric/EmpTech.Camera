using EmpTech.Printer.Abstractions;
using Newtonsoft.Json;
using System;
using System.IO;

namespace EmpTech.Camera.App.Print;

/// <summary>
/// A4打印模板业务模型
/// </summary>
public class A4PrinterModel : ECLPrinterModel
{
    /// <summary>
    /// 照片编号
    /// </summary>
    public string PhotoSerialNumber { get; set; }

    /// <summary>
    /// 照片地址路径
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    [JsonProperty("xm")]
    public string Name { get; set; }

    /// <summary>
    /// 身份证号码
    /// </summary>
    public string IdCardNo { get; set; }

    /// <summary>
    /// 身份证号码
    /// </summary>
    [JsonProperty("sfzhm1")]
    public string IdCardNoA => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[0..1] : string.Empty;
    [JsonProperty("sfzhm2")] public string IdCardNoB => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[1..2] : string.Empty;
    [JsonProperty("sfzhm3")] public string IdCardNoC => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[2..3] : string.Empty;
    [JsonProperty("sfzhm4")] public string IdCardNoD => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[3..4] : string.Empty;
    [JsonProperty("sfzhm5")] public string IdCardNoE => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[4..5] : string.Empty;
    [JsonProperty("sfzhm6")] public string IdCardNoF => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[5..6] : string.Empty;
    [JsonProperty("sfzhm7")] public string IdCardNoG => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[6..7] : string.Empty;
    [JsonProperty("sfzhm8")] public string IdCardNoH => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[7..8] : string.Empty;
    [JsonProperty("sfzhm9")] public string IdCardNoI => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[8..9] : string.Empty;

    [JsonProperty("sfzhm10")]
    public string IdCardNoJ => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[9..10] : string.Empty;

    [JsonProperty("sfzhm11")]
    public string IdCardNoK => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[10..11] : string.Empty;

    [JsonProperty("sfzhm12")]
    public string IdCardNoL => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[11..12] : string.Empty;

    [JsonProperty("sfzhm13")]
    public string IdCardNoM => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[12..13] : string.Empty;

    [JsonProperty("sfzhm14")]
    public string IdCardNoN => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[13..14] : string.Empty;

    [JsonProperty("sfzhm15")]
    public string IdCardNoO => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[14..15] : string.Empty;

    [JsonProperty("sfzhm16")]
    public string IdCardNoP => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[15..16] : string.Empty;

    [JsonProperty("sfzhm17")]
    public string IdCardNoQ => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[16..17] : string.Empty;

    [JsonProperty("sfzhm18")]
    public string IdCardNoR => !string.IsNullOrEmpty(IdCardNo) ? IdCardNo[17..] : string.Empty;

    public override string CfgName => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Print", "A4Printer.ecl");
}