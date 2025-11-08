using EmpTech.Core.Exceptions;

namespace EmpTech.ManualCheck.ChengDu
{
    public class ManualCheckException(string errorCode, string? errorMessage = null, Exception? exception = null) :
        EmpTechException(errorCode: errorCode, retryEnabled: false, message: errorMessage, innerException: exception)
    {
    }
}
