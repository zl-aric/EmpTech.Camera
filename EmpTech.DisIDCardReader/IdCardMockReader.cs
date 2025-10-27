using EmpTech.Core.Enums;
using Microsoft.Extensions.Logging;

namespace EmpTech.DisIDCardReader
{
    public class IdCardMockReader(ILogger<IdCardMockReader> logger)
        : IIdCardReader
    {
        public async Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("OpenAsync executed");
            await Task.Delay(100, cancellationToken);
            return true;
        }

        public async Task<IdCardEntity?> ReadAsync(int? timeout = null, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("ReadAsync executed");

            //10秒后返回一个身份证号码
            await Task.Delay(10000, cancellationToken);
            IdCardEntity entity = new()
            {
                Department = "测试机关",
                Address = "测试地址",
                No = "43252419920829084X",
                ExpiryDate = DateTime.Now.AddYears(10),
                Name = "李四",
                Sex = SexType.Man,
                Nation = "汉族"
            };
            return entity;
        }

        public Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("StopAsync executed");
            return Task.FromResult(true);
        }

        public async Task<bool> CloseAsync(int? timeout = null, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("CloseAsync executed");
            return await Task.FromResult(true);
        }
    }
}