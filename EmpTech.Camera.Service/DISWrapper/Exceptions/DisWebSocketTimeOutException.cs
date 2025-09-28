using EmpTech.Camera.Utils.Exceptions;

namespace EmpTech.Camera.Service.DISWrapper.Exceptions;

public class DisWebSocketTimeOutException() :
    EmpTechException(DisWebSocketConstants.DisWebSocketTimeOut, true)
{
}