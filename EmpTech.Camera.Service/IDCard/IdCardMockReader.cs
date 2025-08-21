using EmpTech.Camera.Service.Lifetime;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.IDCard
{
    public class IdCardMockReader(ILogger<IdCardMockReader> logger) : IIdCardReader
    {
        public async Task<bool> CloseAsync(int? timeout = null)
        {
            logger.LogDebug("CloseAsync executed");
            await Task.Delay(100);
            return true;
        }

        public async Task<bool> OpenAsync(int? timeout = null)
        {
            logger.LogDebug("OpenAsync executed");
            await Task.Delay(100);
            return true;
        }

        public Task<JObject> ReadAsync(int? timeout = null)
        {
            logger.LogDebug("ReadAsync executed");
            throw new NotImplementedException();
        }

        public async Task<bool> StopAsync(int? timeout = null)
        {
            logger.LogDebug("StopAsync executed");
            await Task.Delay(100);
            return true;
        }
    }
}
