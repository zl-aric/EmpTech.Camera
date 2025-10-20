using EmpTech.Core.Exceptions;

namespace EmpTech.Camera.App.Exceptions;

public class IdCardAgeLimitedException() :
    EmpTechException(ErrorCodeUnity.IdCardAgeLimitedError, retryEnabled: true)
{
}