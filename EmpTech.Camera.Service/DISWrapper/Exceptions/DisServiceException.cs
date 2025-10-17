using EmpTech.Camera.Utils.Exceptions;

namespace EmpTech.Camera.Service.DISWrapper.Exceptions;

/// <summary>
/// DIS服务原生错误码错误
/// </summary>
/// <param name="disErrorCode"></param>
/// <param name="disErrorMessage"></param>
public class DisServiceException(string disErrorCode, string? disErrorMessage = null) :
    EmpTechException(disErrorCode, false, disErrorMessage)
{
}