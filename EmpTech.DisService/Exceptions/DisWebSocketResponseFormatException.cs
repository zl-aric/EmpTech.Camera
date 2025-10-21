using EmpTech.Core.Exceptions;

namespace EmpTech.DisService.Exceptions;

public class DisWebSocketResponseFormatException() :
    EmpTechException(DisWebSocketConstants.DisWebSocketResponseFormatError, true)
{
}