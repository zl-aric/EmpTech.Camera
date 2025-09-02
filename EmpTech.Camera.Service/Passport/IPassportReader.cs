using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.Passport;

public interface IPassportReader
{
    Task<bool> OpenAsync(int? timeout = null);

    Task<JObject> ReadAsync(int? timeout = null);
    
    Task<bool> StopAsync(int? timeout = null);
}