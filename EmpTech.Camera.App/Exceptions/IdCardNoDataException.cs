using EmpTech.Camera.Utils.Exceptions;

namespace EmpTech.Camera.App.Exceptions;

public class IdCardNoDataException() : EmpTechException(ErrorCodeUnity.IdCardNoDataError, true)
{
}