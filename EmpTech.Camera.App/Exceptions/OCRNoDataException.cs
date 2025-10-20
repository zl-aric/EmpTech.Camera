using EmpTech.Core.Exceptions;

namespace EmpTech.Camera.App.Exceptions;

public class OCRNoDataException() : EmpTechException(ErrorCodeUnity.OCRNoDataError, true)
{
}