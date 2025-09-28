using EmpTech.Camera.App.Exceptions.IdCard;
using EmpTech.Camera.Utils.Exceptions;

namespace EmpTech.Camera.App.Exceptions;

public class IdCardAgeLimitedException() :
    EmpTechException(ErrorCodeUnity.IdCardAgeLimitedError, retryEnabled: true)
{
}