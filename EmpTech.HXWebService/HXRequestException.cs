using EmpTech.Core.Exceptions;

namespace EmpTech.HXWebService
{
    /// <summary>
    /// 航信SOAP调用异常
    /// </summary>
    public class HXRequestException : EmpTechException
    {
        public string SoapAction { get; }

        public HXRequestException(string action, string message, Exception? inner = null)
            : base(ErrorCodeUnity.HXRequestError, false, message, inner)
        {
            SoapAction = action;
        }

        public override string ToString()
        {
            return $"{SoapAction} {base.ToString()}";
        }
    }
}
