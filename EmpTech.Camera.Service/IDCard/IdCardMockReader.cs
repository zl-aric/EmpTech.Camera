using EmpTech.Camera.Service.Enums;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.Service.IDCard
{
    public class IdCardMockReader(ILogger<IdCardMockReader> logger) : IIdCardReader
    {
        public async Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("OpenAsync executed");
            await Task.Delay(4000, cancellationToken);
            return true;
        }

        public async Task<IdCardEntity?> ReadAsync(int? timeout = null, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("ReadAsync executed");
            try
            {
                //一分钟后返回一个身份证号码
                await Task.Delay(1000 * 30, cancellationToken);
                IdCardEntity entity = new()
                {
                    Address = "测试地址",
                    No = "43252419920829084X",
                    ExpiryDate = "2016.08.22-2036.08.22]",
                    Name = "李四",
                    Sex = SexType.Man,
                    Nation = "汉"
                };
                return entity;
            }
            catch (TaskCanceledException)
            {
                logger.LogWarning("ReadAsync was canceled.");
                return null;
            }
        }

        public async Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("StopAsync executed");
            await Task.Delay(100, cancellationToken);
            return true;
        }

        public async Task<bool> CloseAsync(int? timeout = null, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("CloseAsync executed");
            await Task.Delay(100, cancellationToken);
            return true;
        }
    }
}