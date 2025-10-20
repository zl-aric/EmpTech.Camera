using EmpTech.Core.Exceptions;

namespace EmpTech.Camera.Service.DISWrapper.Exceptions;

public class DisWebSocketTimeOutException() :
    EmpTechException(DisWebSocketConstants.DisWebSocketTimeOut, true)
{
}