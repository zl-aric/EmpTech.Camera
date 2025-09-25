using EmpTech.Camera.Service.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.Service.IDCard
{
    public class IdCardMockReader(ILogger<IdCardMockReader> logger, IOptionsMonitor<IdCardOption> options)
        : IIdCardReader
    {
        private CancellationTokenSource? _cts;

        public async Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("OpenAsync executed");
            _cts = new CancellationTokenSource();
            await Task.Delay(100, cancellationToken);
            return true;
        }

        public async Task<IdCardEntity?> ReadAsync(int? timeout = null, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("ReadAsync executed");

            // 合并外部传入的 token 和 StopAsync 的 token
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                _cts?.Token ?? CancellationToken.None);

            //10秒后返回一个身份证号码
            await Task.Delay(options.CurrentValue.MockTime * 1000, linkedCts.Token);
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

        public async Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("StopAsync executed");
            if (_cts != null)
            {
                await _cts.CancelAsync();
                _cts.Dispose();
                _cts = null;
            }

            return true;
        }

        public async Task<bool> CloseAsync(int? timeout = null, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("CloseAsync executed");
            return await Task.FromResult(true);
        }
    }
}