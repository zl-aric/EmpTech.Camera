using EmpTech.Core.Exceptions;

namespace EmpTech.DisService.Exceptions;

public class DisWebSocketInnerException(Exception exception) :
    EmpTechException(DisWebSocketConstants.DisWebSocketInnerError, innerException: exception)
{
}