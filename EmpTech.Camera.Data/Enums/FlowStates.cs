namespace EmpTech.Camera.Data.Enums;

public enum FlowStates
{
    /// <summary>
    /// 流程进行中
    /// </summary>
    InProgress,

    /// <summary>
    /// 流程结束
    /// </summary>
    Completed,

    /// <summary>
    /// 流程自动取消
    /// </summary>
    AutoCancelled,

    /// <summary>
    /// 流程手动取消
    /// </summary>
    ManualCancelled,

    /// <summary>
    /// 失败
    /// </summary>
    Failed
}