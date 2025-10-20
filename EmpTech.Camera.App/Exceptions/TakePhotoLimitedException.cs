using EmpTech.Core.Exceptions;

namespace EmpTech.Camera.App.Exceptions;

public class TakePhotoLimitedException() :
    EmpTechException(ErrorCodeUnity.TakePhotoLimitedError, retryEnabled: false)
{
}