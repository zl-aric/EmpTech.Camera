using EmpTech.DisService;
using Microsoft.Extensions.Logging;

namespace EmpTech.DisIOControl
{
    /// <summary>
    /// implements IIOControl to manage IO operations such as LED control via DIS WebSocket.
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="disWebSocketWrapper"></param>
    public class IOControl(
        ILogger<IOControl> logger,
        DisWebSocketWrapper disWebSocketWrapper) : IIOControl
    {
        //public Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
        //{
        //    throw new NotImplementedException();
        //}

        public async Task<bool> BlinkLedAsync(List<LedBLinkModel> models, CancellationToken cancellationToken = default)
        {
            int[] status = new int[models.Count];
            Array.Fill(status, 1);
            var prams = new LedOperationParam
            {
                LedNo = string.Join(",", models.Select(r => r.Index)),
                Status = string.Join(",", status),
                Brightness = string.Join(",", models.Select(r => r.Brightness)),
                BlinkTime = string.Join(",", models.Select(r => r.BlinkTime)),
                BlinkTimes = string.Join(",", models.Select(r => r.BlinkTimes))
            };

            var responseModel = await disWebSocketWrapper.RequestWithParamAsync(IOControlConstants.DeviceName,
                IOControlConstants.OpLedCmd, prams);
            return responseModel.IsSuccess;
        }

        public async Task<bool> CloseLedAsync(List<LedOperationModel> models,
            CancellationToken cancellationToken = default)
        {
            int[] status = new int[models.Count];
            Array.Fill(status, 0);
            var prams = new LedOperationParam
            {
                LedNo = string.Join(",", models.Select(r => r.Index)),
                Status = string.Join(",", status),
                Brightness = string.Join(",", models.Select(r => r.Brightness))
            };

            var responseModel = await disWebSocketWrapper.RequestWithParamAsync(IOControlConstants.DeviceName,
                IOControlConstants.OpLedCmd, prams, cancellationToken: cancellationToken);
            return responseModel.IsSuccess;
        }

        public async Task<bool> DecreaseBrightnessLedAsync(LedOperationModel model,
            CancellationToken cancellationToken = default)
        {
            var prams = new LedBrightnessParam
            {
                Brightness = model.Brightness.ToString(),
                LedNo = model.Index.ToString()
            };
            var responseModel = await disWebSocketWrapper.RequestWithParamAsync(IOControlConstants.DeviceName,
                IOControlConstants.DecreaseBrightnessCmd, prams, cancellationToken: cancellationToken);
            return responseModel.IsSuccess;
        }

        public async Task<LedStatusModel?> GetLedStatusAsync(int index, CancellationToken cancellationToken = default)
        {
            var prams = new LedParam
            {
                LedNo = index.ToString()
            };
            var responseModel = await disWebSocketWrapper.RequestWithParamAsync(IOControlConstants.DeviceName,
                IOControlConstants.GetLedCmd, prams, cancellationToken: cancellationToken);
            if (responseModel.IsSuccess && responseModel.Data != null)
            {
                LedStatusModel result = new LedStatusModel();
                result.Status = (LedStatusType)responseModel.Data.Value<int>("status");
                result.Brightness = responseModel.Data.Value<int>("brightness");
                result.Index = index;
                return result;
            }
            else
                return null;
        }

        public async Task<bool> IncreaseBrightnessLedAsync(LedOperationModel model,
            CancellationToken cancellationToken = default)
        {
            var prams = new LedBrightnessParam
            {
                Brightness = model.Brightness.ToString(),
                LedNo = model.Index.ToString()
            };
            var responseModel = await disWebSocketWrapper.RequestWithParamAsync(IOControlConstants.DeviceName,
                IOControlConstants.IncreaseBrightnessCmd, prams, cancellationToken: cancellationToken);
            return responseModel.IsSuccess;
        }

        public async Task<bool> OpenLedAsync(List<LedOperationModel> models,
            CancellationToken cancellationToken = default)
        {
            int[] status = new int[models.Count];
            Array.Fill(status, 1);
            var prams = new LedOperationParam
            {
                LedNo = string.Join(",", models.Select(r => r.Index)),
                Status = string.Join(",", status),
                Brightness = string.Join(",", models.Select(r => r.Brightness))
            };

            var responseModel = await disWebSocketWrapper.RequestWithParamAsync(IOControlConstants.DeviceName,
                IOControlConstants.OpLedCmd, prams, cancellationToken: cancellationToken);
            return responseModel.IsSuccess;
        }
    }
}