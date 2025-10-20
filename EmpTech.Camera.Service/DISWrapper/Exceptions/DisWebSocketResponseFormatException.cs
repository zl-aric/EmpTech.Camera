using EmpTech.Core.Exceptions;

namespace EmpTech.Camera.Service.DISWrapper.Exceptions;

public class DisWebSocketResponseFormatException() :
    EmpTechException(DisWebSocketConstants.DisWebSocketResponseFormatError, true)
{
}