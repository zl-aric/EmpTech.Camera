using EmpTech.Camera.Service.Lifetime;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.IDCard
{
    public class IdCardMockReader(ILogger<IdCardMockReader> logger) : IIdCardReader, ISingletonService
    {
        public Task<bool> CloseAsync()
        {
            logger.LogDebug("CloseAsync excuting");
            return Task.FromResult(true);
        }

        public Task<bool> OpenAsync()
        {
            logger.LogDebug("OpenAsync excuting");
            return Task.FromResult(true);
        }

        public Task<JObject> ReadAsync()
        {
            throw new NotImplementedException();
        }

        public Task<bool> StopAsync()
        {
            throw new NotImplementedException();
        }
    }
}
