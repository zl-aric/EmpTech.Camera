using EmpTech.Camera.Service.DISWrapper;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.Passport;

public class PassportReader(ILogger<PassportReader> logger, DisWebSocketWrapper disWebSocketWrapper) : IPassportReader
{
    private string BuildSeq(string cmd)
    {
        return $"{PassportConstants.DeviceName}_{cmd}_{DateTime.Now.Ticks}";
    }
    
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