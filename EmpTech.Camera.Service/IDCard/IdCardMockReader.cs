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

        public async Task<JObject> ReadAsync(int? timeout = null)
        {
            logger.LogDebug("ReadAsync executed");
            //一分钟后返回一个身份证号码
            await Task.Delay(1000 * 60);
            return new JObject() { ["zjhm"] = "43252419920829084X" };
        }

        public async Task<bool> StopAsync(int? timeout = null)
        {
            logger.LogDebug("StopAsync executed");
            await Task.Delay(100);
            return true;
        }
    }
}