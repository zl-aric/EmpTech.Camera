namespace EmpTech.Camera.Utils.Exceptions;

public class DisWebSocketTimeOutException() : EmpTechException("The dis websocket request was successful, but the message response timed out.", ErrorCodeUnity.DisWebSocketTimeOut)
{
}