using System.Collections.Generic;

namespace EmpTech.Camera.App.GlobalException
{
    /// <summary>
    /// 异常信息服务接口
    /// </summary>
    public interface IExceptionInfoService
    {
        /// <summary>
        /// 根据错误码获取异常信息
        /// </summary>
        /// <param name="errorCode">错误码</param>
        /// <returns>异常信息</returns>
        ExceptionInfo GetExceptionInfo(string errorCode);
        
        /// <summary>
        /// 获取所有异常信息
        /// </summary>
        /// <returns>异常信息字典</returns>
        Dictionary<string, ExceptionInfo> GetAllExceptionInfos();
    }
}