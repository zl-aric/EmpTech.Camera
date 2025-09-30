using EmpTech.Camera.Utils.Exceptions;

namespace EmpTech.Camera.App.Exceptions;

public class OCRNoDataException() : EmpTechException(ErrorCodeUnity.OCRNoDataError, true)
{
}