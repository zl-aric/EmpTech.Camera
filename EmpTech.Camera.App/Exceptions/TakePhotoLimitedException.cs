using EmpTech.Camera.Utils.Exceptions;

namespace EmpTech.Camera.App.Exceptions;

public class TakePhotoLimitedException() :
    EmpTechException(ErrorCodeUnity.TakePhotoLimitedError, retryEnabled: false)
{
}