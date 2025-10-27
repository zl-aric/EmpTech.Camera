namespace EmpTech.DisIOControl
{
    public interface IIOControl
    {
        ///// <summary>
        ///// 打开控制板
        ///// </summary>
        ///// <param name="timeout"></param>
        ///// <param name="cancellationToken"></param>
        ///// <returns></returns>
        //Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取LED灯的状态
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        Task<LedStatusModel?> GetLedStatusAsync(int index, CancellationToken cancellationToken = default);

        /// <summary>
        /// 闪烁LED灯
        /// </summary>
        /// <returns></returns>
        Task<bool> BlinkLedAsync(List<LedBLinkModel> models, CancellationToken cancellationToken = default);

        /// <summary>
        /// 打开LED灯
        /// </summary>
        /// <returns></returns>
        Task<bool> OpenLedAsync(List<LedOperationModel> models, CancellationToken cancellationToken = default);

        /// <summary>
        /// 关闭Led灯
        /// </summary>
        /// <returns></returns>
        Task<bool> CloseLedAsync(List<LedOperationModel> models, CancellationToken cancellationToken = default);

        /// <summary>
        /// 增加等亮度
        /// </summary>
        /// <returns></returns>
        Task<bool> IncreaseBrightnessLedAsync(LedOperationModel model, CancellationToken cancellationToken = default);

        /// <summary>
        /// 减少灯亮度
        /// </summary>
        /// <returns></returns>
        Task<bool> DecreaseBrightnessLedAsync(LedOperationModel model, CancellationToken cancellationToken = default);
    }
}