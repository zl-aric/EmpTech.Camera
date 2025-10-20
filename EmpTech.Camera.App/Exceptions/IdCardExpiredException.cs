using EmpTech.Core.Exceptions;

namespace EmpTech.Camera.App.Exceptions;

public class IdCardExpiredException() : EmpTechException(ErrorCodeUnity.IdCardExpiredError, retryEnabled: true)
{
}