namespace EmpTech.DisIOControl
{
    public class IOMockControl : IIOControl
    {
        public async Task<bool> BlinkLedAsync(List<LedBLinkModel> models)
        {
            return await Task.FromResult(true);
        }

        public async Task<bool> CloseLedAsync(List<LedOperationModel> models)
        {
            return await Task.FromResult(true);
        }

        public async Task<bool> DecreaseBrightnessLedAsync(LedOperationModel model)
        {
            return await Task.FromResult(true);
        }

        public async Task<LedStatusModel?> GetLedStatusAsync(int index)
        {
            return await Task.FromResult<LedStatusModel?>(default);
        }

        public async Task<bool> IncreaseBrightnessLedAsync(LedOperationModel model)
        {
            return await Task.FromResult(true);
        }

        public async Task<bool> OpenLedAsync(List<LedOperationModel> models)
        {
            return await Task.FromResult(true);
        }
    }
}