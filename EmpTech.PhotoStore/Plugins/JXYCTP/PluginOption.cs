using EmpTech.Core.Option;
using EmpTech.PhotoStore.Bases;
using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.JXYCTP;

/// <summary>
/// 江西一窗通拍照片平台配置项
/// </summary>
public class PluginOption : BaseOption<PluginOption>
{
    [JsonIgnore]
    public override string ConfigFilePath { get; } = "Configs/PhotoStore/JXYCTP.json";

    /// <summary>
    /// CSJ平台接口地址
    /// </summary>
    [OptionDisplay("接口地址")]
    public string Url { get; set; }

    /// <summary>
    /// 应用名称
    /// </summary>
    [OptionDisplay("应用名称")]
    public string AppName { get; set; }

    /// <summary>
    /// 机构名称
    /// </summary>
    [OptionDisplay("机构名称")]
    public string JgdmMc { get; set; }

    /// <summary>
    /// 机构代码
    /// </summary>
    [OptionDisplay("机构代码")]
    public string Jgdm { get; set; }

    /// <summary>
    /// 区县代码
    /// </summary>
    [OptionDisplay("区县代码")]
    public string Xzqxdm { get; set; }

    /// <summary>
    /// 区县名称
    /// </summary>
    [OptionDisplay("区县名称")]
    public string Xzqxmc { get; set; }

    /// <summary>
    /// 终端标识
    /// </summary>
    [OptionDisplay("终端标识")]
    public string Zdbs { get; set; }

    /// <summary>
    /// 请求标识ID
    /// </summary>
    [OptionDisplay("请求标识ID")]
    public string RequestId { get; set; }

    /// <summary>
    /// 采集软件版本号
    /// </summary>
    [OptionDisplay("采集软件版本号")]
    public string Cjrjbbh { get; set; }

    /// <summary>
    /// 采集地址
    /// </summary>
    [OptionDisplay("采集地址")]
    public string Cjddz { get; set; }

    /// <summary>
    /// 采集设备名称
    /// </summary>
    [OptionDisplay("采集设备名称")]
    public string Cjsbmc { get; set; }

    /// <summary>
    /// 采集设备型号
    /// </summary>
    [OptionDisplay("采集设备型号")]
    public string Cjsbxh { get; set; }

    /// <summary>
    /// 采集方式 1:手机端 2:电脑端 3:一体机 4:其它
    /// </summary>
    [OptionDisplay("采集方式")]
    public string Cjfs { get; set; }

    /// <summary>
    /// 所属窗口业务 1出入境 2治安 3交管 4派出所 5行政服务中心 6其它
    /// </summary>
    [OptionDisplay("所属窗口业务")]
    public string Ssckyw { get; set; }

    /// <summary>
    /// 设备点位编号
    /// </summary>
    [OptionDisplay("设备点位编号")]
    public string Sbdwbh { get; set; }

    /// <summary>
    /// 操作员公民身份证号（用于请求者身份）
    /// </summary>
    [OptionDisplay("操作员身份证号")]
    public string GmsfhM { get; set; }

    /// <summary>
    /// 操作员姓名
    /// </summary>
    [OptionDisplay("操作员姓名")]
    public string Name { get; set; }
}
