namespace EmpTech.DisIOControl
{
    public class IOMockControl : IIOControl
    {
        public async Task<bool> BlinkLedAsync(List<LedBLinkModel> models, CancellationToken cancellationToken = default)
        {
            return await Task.FromResult(true);
        }

        public async Task<bool> CloseLedAsync(List<LedOperationModel> models,
            CancellationToken cancellationToken = default)
        {
            return await Task.FromResult(true);
        }

        public async Task<bool> DecreaseBrightnessLedAsync(LedOperationModel model,
            CancellationToken cancellationToken = default)
        {
            return await Task.FromResult(true);
        }

        public async Task<LedStatusModel?> GetLedStatusAsync(int index, CancellationToken cancellationToken = default)
        {
            return await Task.FromResult<LedStatusModel?>(null);
        }

        public async Task<bool> IncreaseBrightnessLedAsync(LedOperationModel model,
            CancellationToken cancellationToken = default)
        {
            return await Task.FromResult(true);
        }

        public async Task<bool> OpenLedAsync(List<LedOperationModel> models,
            CancellationToken cancellationToken = default)
        {
            return await Task.FromResult(true);
        }
    }
}