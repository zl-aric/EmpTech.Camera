using EmpTech.Core.Exceptions;

namespace EmpTech.Camera.App.Exceptions;

public class IdCardNoDataException() : EmpTechException(ErrorCodeUnity.IdCardNoDataError, true)
{
}