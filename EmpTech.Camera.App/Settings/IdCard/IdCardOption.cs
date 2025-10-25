using EmpTech.Core.Enums;
using EmpTech.Core.Option;

namespace EmpTech.Camera.App.Settings.IdCard;

public class IdCardOption : BaseOption<IdCardOption>
{
    public IdCardOption()
    {
        Runtime = PeripheralDeviceRuntime.Mock;
        RetryTimes = 2;
        ExpiryDateValidated = true;
        MinAge = 0;
        EnableInputName = false;
        LedIndex = 9;
    }

    /// <summary>
    /// 运行时
    /// </summary>
    public PeripheralDeviceRuntime Runtime { get; set; }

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

    /// <summary>
    /// LED灯位
    /// </summary>
    public int LedIndex { get; set; }
}