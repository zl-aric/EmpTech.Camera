using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.Service.IDCard;

public class IdCardOption : BaseOption<IdCardOption>
{
    public IdCardOption()
    {
        this.Runtime = PeripheralDeviceRuntime.Mock;
        this.MockTime = 10;
        this.Retryable = true;
        this.RetryTimes = 2;
        this.ExpiryDateValidated = true;
        this.MinAge = 0;
        this.EnableInputName = false;
    }

    /// <summary>
    /// 运行时
    /// </summary>
    public PeripheralDeviceRuntime Runtime { get; set; }

    /// <summary>
    /// 运行时为模拟时才生效 秒
    /// </summary>
    public int MockTime { get; set; }

    /// <summary>
    /// 失败时是否重试
    /// </summary>
    public bool Retryable { get; set; }

    /// <summary>
    /// 最多重试次数
    /// </summary>
    public int RetryTimes { get; set; }

    /// <summary>
    /// 是否校验身份证有效期
    /// </summary>
    public bool ExpiryDateValidated { get; set; }

    /// <summary>
    /// 最小年龄
    /// </summary>
    public int MinAge { get; set; }

    /// <summary>
    /// 是否可以输入姓名
    /// </summary>
    public bool EnableInputName { get; set; }
}