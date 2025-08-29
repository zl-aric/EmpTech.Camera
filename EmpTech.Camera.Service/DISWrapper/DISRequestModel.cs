﻿﻿﻿﻿﻿using EmpTech.Camera.Utils;
using Newtonsoft.Json;

namespace EmpTech.Camera.Service.DISWrapper;

/// <summary>
/// DIS请求对象
/// DIS接口代码规范,实属难见
/// </summary>
public class DisRequestModel : DisRequestModel<string>
{
}

public class DisRequestModel<TParam>
{
    /// <summary>
    ///  消息唯一标识符，必填。
    /// </summary>
    [JsonProperty("seq")]
    public string Seq { get; set; }

    /// <summary>
    /// 需要执行的指令类别，必填
    /// </summary>
    [JsonProperty("cmd")]
    public string Cmd { get; set; }

    /// <summary>
    /// 下发指令的日期时间，YYYYMMDDhhmmss，bcd 字符串格式；
    /// </summary>
    [JsonProperty("datetime")]
    public string Datetime { get; set; } = DateTime.Now.ToString("yyyyMMddHHmmss");

    /// <summary>
    /// 必填，多个同款设备的工位号；"00"~"99" 个，默认从"00"开始
    /// </summary>
    [JsonProperty("posidx")]
    public string Posidx { get; set; } = DisWebSocketConstants.DefaultPositionIndex;

    /// <summary>
    /// 请求指令的超时时间，必填，单位毫秒；
    /// </summary>
    [JsonProperty("Timeout")]
    public string Timeout { get; set; } = EmpTechUnity.DisWebSocketOutTime.ToString();

    /// <summary>
    /// 是测试模式的选择字段
    /// </summary>
    [JsonProperty("TestCase")]
    public string TestCase { get; set; } = DisWebSocketConstants.DefaultTestCase;

    /// <summary>
    /// "0" 同步队列模式（建议使用此种，除非确定外设硬件支持异步），"1"异步并发模式；Stop指令基本都需要异步模式
    /// </summary>
    [JsonProperty("ASYNC")]
    public string Async { get; set; } = DisWebSocketConstants.SyncMode;

    /// <summary>
    /// Json对象
    /// </summary>
    [JsonProperty("param")]
    public TParam? Param { get; set; } = default;
    
    /// <summary>
    /// 验证请求模型的必填字段
    /// </summary>
    /// <exception cref="ArgumentException">当必填字段为空或null时抛出</exception>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Seq))
            throw new ArgumentException("Sequence cannot be null or whitespace.", nameof(Seq));
        
        if (string.IsNullOrWhiteSpace(Cmd))
            throw new ArgumentException("Command cannot be null or whitespace.", nameof(Cmd));
        
        if (string.IsNullOrWhiteSpace(Timeout) || !int.TryParse(Timeout, out var timeoutValue) || timeoutValue <= 0)
            throw new ArgumentException("Timeout must be a positive integer.", nameof(Timeout));
    }
}