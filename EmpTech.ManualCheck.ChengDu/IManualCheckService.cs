namespace EmpTech.ManualCheck.ChengDu
{
    public interface IManualCheckService
    {
        /// <summary>
        /// 成都人检上传照片进行审核
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        Task<ManualCheckResult> UploadPhotoForCheckAsync(UploadParameters args);
    }

    /// <summary>
    /// 如果 Success 为 true，则 Content 为审核结果内容；
    /// 如果 Success 为 false，则 Content 为错误代码。
    /// MC0001: 上传请求失败
    /// MC0002: 上传成功,但是其响应格式不符合预期
    /// MC0003: 上传生成,响应结果格式也符合预期,但是返回错误代码
    /// MC0004: 上传成功,响应结果格式也符合预期,但是缺少 FILE_ID
    /// MC0010: 查询请求失败
    /// MC0011: 查询超时或未返回成功状态
    /// </summary>
    /// <param name="Success"></param>
    /// <param name="Content"></param>
    /// <param name="FileId"></param>
    public record ManualCheckResult(bool Success, string Content, string FileId);
}