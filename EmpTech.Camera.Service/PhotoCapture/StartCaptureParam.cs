﻿using Newtonsoft.Json;

namespace EmpTech.Camera.Service.PhotoCapture;

public class StartCaptureParam
{
    /// <summary>
    /// photoType: 照片类型，具体值查看照相模块配置工具内的定义，目前预置类型有：ExitAndEntry，IDCard，DriverLicense，ExitAndEntry_Blue，ExitAndEntry_Reentry，ExitAndEntry_Foreigner，ExitAndEntry_Reentry_Blue，ExitAndEntry_Foreigner_Blue；
    /// </summary>
    [JsonProperty("photoType")]
    public required string PhotoType { get; set; }

    /// <summary>
    /// language: 提示信息和语音播放的语种，目前支持zh-CN, en；
    /// </summary>
    [JsonProperty("language")]
    public required string Language { get; set; }
}