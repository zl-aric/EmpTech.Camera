using System.Collections.Generic;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Utils.Exceptions;

namespace EmpTech.Camera.App.GlobalException
{
    /// <summary>
    /// 异常信息服务实现
    /// </summary>
    public class ExceptionInfoService : IExceptionInfoService
    {
        private readonly ILocalizationService _languageService;
        private readonly Dictionary<string, ExceptionInfo> _exceptionInfos;
        
        public ExceptionInfoService(ILocalizationService languageService)
        {
            _languageService = languageService;
            _exceptionInfos = LoadExceptionInfos();
        }
        
        /// <summary>
        /// 根据错误码获取异常信息
        /// </summary>
        /// <param name="errorCode">错误码</param>
        /// <returns>异常信息</returns>
        public ExceptionInfo GetExceptionInfo(string errorCode)
        {
            if (_exceptionInfos.TryGetValue(errorCode, out var info))
            {
                return info;
            }
            
            // 返回默认异常信息
            return new ExceptionInfo
            {
                ErrorCode = errorCode,
                Message = _languageService.GetString("Error.UnknownError") ?? "未知错误",
                Solution = _languageService.GetString("Error.NoSolution") ?? "请联系技术支持",
                Severity = ExceptionNotifyType.AdminRequired
            };
        }
        
        /// <summary>
        /// 获取所有异常信息
        /// </summary>
        /// <returns>异常信息字典</returns>
        public Dictionary<string, ExceptionInfo> GetAllExceptionInfos()
        {
            return _exceptionInfos;
        }
        
        /// <summary>
        /// 加载异常信息
        /// </summary>
        /// <returns>异常信息字典</returns>
        private Dictionary<string, ExceptionInfo> LoadExceptionInfos()
        {
            // // 从JSON配置文件加载异常信息
            // // 或者硬编码常用的异常信息
            // var infos = new Dictionary<string, ExceptionInfo>
            // {
            //     {
            //         ErrorCodeUnity.DisWebSocketTimeOut,
            //         new ExceptionInfo
            //         {
            //             ErrorCode = ErrorCodeUnity.DisWebSocketTimeOut,
            //             Message = "WebSocket响应超时",
            //             Solution = "请检查网络连接或联系管理员",
            //             Severity = ExceptionNotifyType.AdminRequired
            //         }
            //     },
            //     {
            //         ErrorCodeUnity.DisWebSocketResponseFormatError,
            //         new ExceptionInfo
            //         {
            //             ErrorCode = ErrorCodeUnity.DisWebSocketResponseFormatError,
            //             Message = "WebSocket响应格式错误",
            //             Solution = "系统无法解析服务器响应，请联系管理员",
            //             Severity = ExceptionNotifyType.SystemUnavailable
            //         }
            //     }
            //     // 可以继续添加更多异常信息
            // };
            //
            // return infos;
            return default;
        }
    }
}