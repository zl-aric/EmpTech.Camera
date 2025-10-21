using EmpTech.Core.Exceptions;

namespace EmpTech.DisService.Exceptions;

public class DisWebSocketTimeOutException() :
    EmpTechException(DisWebSocketConstants.DisWebSocketTimeOutError, true)
{
}