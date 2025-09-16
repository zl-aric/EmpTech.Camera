using EmpTech.Camera.Service.Enums;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.Service.IDCard
{
    public class IdCardMockReader(ILogger<IdCardMockReader> logger) : IIdCardReader
    {
        private CancellationTokenSource? _cts;


        public async Task<bool> OpenAsync(int? timeout = null)
        {
            logger.LogDebug("OpenAsync executed");
            await Task.Delay(100);
            _cts = new CancellationTokenSource();
            return true;
        }

        public async Task<IdCardEntity?> ReadAsync(int? timeout = null)
        {
            logger.LogDebug("ReadAsync executed");

            if (_cts == null)
                throw new InvalidOperationException("Reader not opened.");
            try
            {
                using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
                if (timeout.HasValue)
                {
                    linkedCts.CancelAfter(timeout.Value);
                }

                //一分钟后返回一个身份证号码
                await Task.Delay(1000 * 60, linkedCts.Token);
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

        public async Task<bool> StopAsync(int? timeout = null)
        {
            logger.LogDebug("StopAsync executed");
            await _cts?.CancelAsync();
            await Task.Delay(100);
            return true;
        }

        public async Task<bool> CloseAsync(int? timeout = null)
        {
            logger.LogDebug("CloseAsync executed");
            await _cts?.CancelAsync();
            _cts?.Dispose();
            _cts = null;
            await Task.Delay(100);
            return true;
        }
    }
}