using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Print;
using EmpTech.Camera.App.Settings.DisWebSocket;
using EmpTech.Camera.App.Settings.PhotoPrint;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Camera.Utils;
using EmpTech.Core.Exceptions;
using EmpTech.Printer.Abstractions;
using EmpTech.Printer.DisPhotoPrint;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using Polly.Timeout;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Service.Logic;
using EmpTech.DisIOControl;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotoPrinterViewModel : ViewModelBase
{
    private long _eventId;
    private readonly IOptionsMonitor<PhotoPrinterExtenOption>? _option;
    private readonly IPrinter? _printer;
    private readonly ResiliencePipeline? _compositePipeline;
    private readonly IIOControl? _ioControl;
    private readonly IOptionsMonitor<DisWebSocketExtenOption>? _disWebSocketOption;
    private CancellationTokenSource? _cts;

    //照片打印机中可以被人工处理的异常
    private string[] enableManualErrors = [];

    public PhotoPrinterViewModel()
    {
    }

    public PhotoPrinterViewModel(IServiceProvider provider) : base(provider)
    {
        this._cts = new CancellationTokenSource();
        _option = provider.GetRequiredService<IOptionsMonitor<PhotoPrinterExtenOption>>();
        _disWebSocketOption = provider.GetRequiredService<IOptionsMonitor<DisWebSocketExtenOption>>();;
        _compositePipeline = CreateCompositePipeline();

        var ioKey = IOControlConstants.GetServiceKey(GeneralOption.CurrentValue.IOControlRuntime);
        this._ioControl = provider.GetRequiredKeyedService<IIOControl>(ioKey);

        var key = PhotoPrinterConstants.GetPhotoServiceKey(_option.CurrentValue.Runtime);
        this._printer = provider.GetRequiredKeyedService<IPrinter>(key);
    }

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(GotToNextCommand))]
    private bool canGoToNext = false;

    public async Task LedOperationAsync(bool on)
    {
        try
        {
            var ledIndex = _option?.CurrentValue.LedIndex;
            if (ledIndex == null) return;
            if (_ioControl == null) return;
            if (on)
                await this._ioControl.OpenLedAsync([new LedOperationModel() { Index = ledIndex.Value }]);
            else
                await this._ioControl.CloseLedAsync([new LedOperationModel() { Index = ledIndex.Value }]);
        }
        catch (Exception e)
        {
            this.Logger?.LogWarning("操作Led灯失败,忽略该错误");
        }
    }

    protected override async Task OnLoaded()
    {
        AudioService?.PlayAsync("照片领取提示");
        await LedOperationAsync(true);
        await StartPrinting();
    }

    public async Task StartPrinting()
    {
        try
        {
            this.Logger?.LogInformation("开始照片打印");
            if (this._printer != null && _compositePipeline != null)
            {
                await _compositePipeline.ExecuteAsync(async token =>
                {
                    var model = new PhotoPrinterModel
                    {
                        PicPath = this.FlowData!.SelectedPhoto.PhotoPath
                    };
                    model.SetPhotoTemplate(this.FlowData.TemplateType!.Value);
                    _eventId = await BusinessFlowService!.RecordEventStartAsync(this.PageId, "PhotoPrint");
                    await _printer.PrintByEclAsync(model, cancellationToken: token);
                    await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Success);
                }, _cts?.Token ?? CancellationToken.None);
                if (_option!.CurrentValue.PrintTime > 0)
                    await Task.Delay(_option!.CurrentValue.PrintTime * 1000);
            }
        }
        catch (OperationCanceledException)
        {
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Canceled);
            this.Logger?.LogInformation("照片打印失败,指令被取消,继续下一步");
        }
        catch (SkipException)
        {
            //do nothing
            this.Logger?.LogInformation("照片打印失败,用户选择跳过打印,继续下一步");
        }
        catch (EmpTechException ex)
        {
            this.Logger?.LogError(ex.ToString());
            var message = this.LocalizationService?.GetErrorString(ex.ErrorCode);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure, ex.ErrorCode, message);
            if (!string.IsNullOrEmpty(message) && this.DialogService != null)
                await this.DialogService.ShowErrorAsync(message);
        }
        catch (Exception ex)
        {
            this.Logger?.LogError(ex.ToString());
            var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.SystemError);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure, ErrorCodeUnity.SystemError,
                message);
            if (!string.IsNullOrEmpty(message))
                await this.DialogService?.ShowErrorAsync(message);
        }

        //不管打印成功与否都需要可以进入下一步,不影响主流程
        CanGoToNext = true;
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
        await LedOperationAsync(false);
        if (_cts != null)
            await this._cts.CancelAsync();
    }

    private ResiliencePipeline CreateCompositePipeline()
    {
        var builder = new ResiliencePipelineBuilder();
        if (_option!.CurrentValue.RetryTimes <= 0) return builder.Build();
        builder.AddRetry(new RetryStrategyOptions //重试2次
        {
            ShouldHandle = new PredicateBuilder()
                .Handle<HttpRequestException>()
                .Handle<WebSocketException>()
                .Handle<EmpTechException>()
                .Handle<TimeoutRejectedException>(),
            MaxRetryAttempts = _option!.CurrentValue.RetryTimes,
            DelayGenerator = (args) =>
            {
                var delay = TimeSpan.FromSeconds(Math.Pow(2, args.AttemptNumber));
                return ValueTask.FromResult<TimeSpan?>(delay);
            },
            OnRetry = async (args) =>
            {
                switch (args.Outcome.Exception)
                {
                    case HttpRequestException:
                    case WebSocketException:
                        //重启DIS服务
                        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                        {
                            ProcessHelper.ReStartDisServiceOnLinux(_disWebSocketOption!.CurrentValue.DisAppName);
                            if (_disWebSocketOption.CurrentValue.RestartDelayMs > 0)
                                await Task.Delay(_disWebSocketOption.CurrentValue.RestartDelayMs * 1000);
                        }
                        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                        {
                            ProcessHelper.ReStartDisServiceOnWindows(_disWebSocketOption!.CurrentValue.DisAppName);
                            if (_disWebSocketOption.CurrentValue.RestartDelayMs > 0)
                                await Task.Delay(_disWebSocketOption.CurrentValue.RestartDelayMs * 1000);
                        }

                        await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure,
                            errorMessage: "DIS无法连接,已经重启DIS");
                        this.Logger?.LogWarning("照片打印失败，原因是DIS服务链接异常,已经重启DIS服务,将再次尝试");
                        break;

                    case EmpTechException exception:
                        var message = LocalizationService?.GetErrorString(exception.ErrorCode) ?? exception.Message;
                        await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure,
                            exception.ErrorCode, message);
                        
                        if (enableManualErrors.Contains(exception.ErrorCode))
                        {
                            var result = await DialogService?.ShowRetryAsync(message, MessageDialogType.Error);
                            if (result != DialogResult.Yes) //跳过凭条打印
                                throw new SkipException();
                        }
                        break;
                }

                this.Logger?.LogWarning("照片打印失败，正在进行第 {RetryAttempt} 次重试", args.AttemptNumber + 1);
                await ValueTask.CompletedTask;
            }
        });

        return builder.Build();
    }

    [RelayCommand(CanExecute = nameof(CanGoToNext))]
    public void GotToNext()
    {
        if (this._option!.CurrentValue.Enabled)
        {
            this.Logger?.LogInformation("凭条打印开启");
            NextStepCommand.Execute(FlowData!.EntrySlipEnablePrint
                ? typeof(EntrySlipPrinterViewModel)
                : typeof(ElectronicSlipViewModel));
        }
        else
        {
            this.Logger?.LogInformation("凭条打印未开启");
            this.NavigationService?.NavigateTo<FinishedViewModel>();
        }
    }
}