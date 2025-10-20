using EmpTech.Core.Exceptions;

namespace EmpTech.HXWebService
{
    /// <summary>
    /// 获取 cert 异常
    /// </summary>
    public class HXGetCertException : EmpTechException
    {
        public HXGetCertException(string message, Exception? inner = null)
            : base(ErrorCodeUnity.GetCertError, false, message, inner)
        {
        }

    }
}
