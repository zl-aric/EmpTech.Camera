using EmpTech.Camera.App.Exceptions.IdCard;
using EmpTech.Camera.Utils.Exceptions;

namespace EmpTech.Camera.App.Exceptions;

public class IdCardNoDataException() : EmpTechException(ErrorCodeUnity.IdCardNoDataError, true)
{
}