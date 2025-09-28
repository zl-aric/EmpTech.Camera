using EmpTech.Camera.Utils.Exceptions;

namespace EmpTech.Camera.Service.DISWrapper.Exceptions;

public class DisWebSocketInnerException(Exception exception) :
    EmpTechException(DisWebSocketConstants.DisWebSocketInnerError, innerException: exception)
{
}