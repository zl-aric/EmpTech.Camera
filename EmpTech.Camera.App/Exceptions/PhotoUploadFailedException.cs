using System;
using EmpTech.Core.Exceptions;

namespace EmpTech.Camera.App.Exceptions;

public class PhotoUploadFailedException(string? message = null, Exception? innerException = null) :
    EmpTechException(ErrorCodeUnity.PhotoUploadFailedError, retryEnabled: true, message, innerException)
{
}
