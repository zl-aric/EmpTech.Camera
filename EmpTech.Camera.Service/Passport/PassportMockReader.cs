using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.Passport;

public class PassportMockReader:IPassportReader
{
    public Task<bool> OpenAsync(int? timeout = null)
    {
        throw new NotImplementedException();
    }

    public Task<JObject> ReadAsync(int? timeout = null)
    {
        throw new NotImplementedException();
    }

    public Task<bool> StopAsync(int? timeout = null)
    {
        throw new NotImplementedException();
    }
}