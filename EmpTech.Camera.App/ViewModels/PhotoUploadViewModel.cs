using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EmpTech.Camera.App.Settings.PhotoPrint;
using EmpTech.Camera.App.Settings.SlipPrint;
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Core.Exceptions;
using EmpTech.HXWebService;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotoUploadViewModel : ViewModelBase
{
    private long _eventId;
    private readonly IOptionsMonitor<HXWebServiceOption> _hXWebServiceOption;
    private readonly IOptionsMonitor<PhotoPrinterExtenOption>? _photoPrintOption;
    private readonly IOptionsMonitor<EntrySlipExtenOption>? _entrySlipOption;
    private readonly IHXWebService? _hxWebService;
    private readonly ResiliencePipeline? _compositePipeline;


    public PhotoUploadViewModel()
    {
        CacheEnable = false;
    }

    public PhotoUploadViewModel(IServiceProvider provider) : base(provider)
    {
        var hXKey = HXWebServiceConstants.GetServiceKey(GeneralOption!.CurrentValue.HXWebServiceRuntime);
        _hxWebService = provider.GetRequiredKeyedService<IHXWebService>(hXKey);
        this._entrySlipOption = provider.GetRequiredService<IOptionsMonitor<EntrySlipExtenOption>>();
        this._photoPrintOption = provider.GetRequiredService<IOptionsMonitor<PhotoPrinterExtenOption>>();
        this._hXWebServiceOption = provider.GetRequiredService<IOptionsMonitor<HXWebServiceOption>>();
        this._compositePipeline = CreateCompositePipeline();
        CacheEnable = false;
    }


    protected override async Task OnLoaded()
    {
        if (this.FlowData!.BusinessType == BusinessType.ExitAndEntry)
            await UploadPhotoAsync();
        else
            GotoNext();
    }

    /// <summary>
    /// 重试三次
    /// </summary>
    /// <returns></returns>
    private ResiliencePipeline CreateCompositePipeline()
    {
        var builder = new ResiliencePipelineBuilder();
        builder.AddRetry(new RetryStrategyOptions //重试2次
        {
            ShouldHandle = new PredicateBuilder()
                .Handle<HttpRequestException>()
                .Handle<WebSocketException>()
                .Handle<EmpTechException>(),
            MaxRetryAttempts = 2,
            OnRetry = async (args) =>
            {
                switch (args.Outcome.Exception)
                {
                    case EmpTechException and HXGetCertException:
                        //启动探针服务
                        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                        {
                            ProcessHelper.RunLinuxShellDetached(_hXWebServiceOption.CurrentValue.CertStartPath);
                            await Task.Delay(500);
                            this.Logger?.LogInformation("获取证书失败,启动探针服务");
                        }
                        break;
                }

                await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure, "航信接口上传失败");
            }
        });
        return builder.Build();
    }

    private async Task UploadPhotoAsync()
    {
        try
        {
            if (AudioService != null)
                await AudioService.PlayAsync("照片上传提示");

            var model = new PhotoUploadModel
            {
                BusinessNo = this.FlowData!.BusinessNo,
                MandatoryPassed = !this.FlowData.SelectedPhoto.Validated,
                TakeDate = DateTime.Now,
                SysName = "相片平台"
            };

            //裁切照片
            if (File.Exists(this.FlowData.SelectedPhoto.PhotoPath))
            {
                var imageBytes = await File.ReadAllBytesAsync(this.FlowData.SelectedPhoto.PhotoPath);
                model.Content = Convert.ToBase64String(imageBytes);
            }

            //母片
            if (File.Exists(this.FlowData.SelectedPhoto.MasterPhotoPath))
            {
                var imageBytes = await File.ReadAllBytesAsync(this.FlowData.SelectedPhoto.MasterPhotoPath);
                model.OriginalContent = Convert.ToBase64String(imageBytes);
            }

            Stopwatch watch = new Stopwatch();
            watch.Start();

            await this._compositePipeline!.ExecuteAsync(async (token) =>
            {
                _eventId = await BusinessFlowService!.RecordEventStartAsync(this.PageId, "UploadPhotoToHX");
                await this._hxWebService!.SavePaperPhotoAsync(model);
                await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Success);
            });

            watch.Stop();
            //该页面至少要停留4s
            var duration = watch.ElapsedMilliseconds;
            var minDuration = 4000;
            var rDuration = (int)(minDuration - duration);
            if (rDuration > 0)
                await Task.Delay(rDuration);

            GotoNext();
        }
        catch (EmpTechException e)
        {
            this.Logger?.LogError(e, "照片上传失败");
            if (AudioService != null)
                await AudioService.PlayAsync("照片上传失败提示");
            var message = this.LocalizationService?.GetErrorString(e.ErrorCode);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure, e.ErrorCode, message);
            await BusinessFlowService.FailFlowAsync(this.FlowData!.FlowId!.Value, e.ErrorCode, e.ToString());
            if (!string.IsNullOrEmpty(message))
                await this.DialogService?.ShowErrorAsync(message);
        }
        catch (Exception e)
        {
            this.Logger?.LogError(e, "照片上传失败");
            if (AudioService != null)
                await AudioService.PlayAsync("照片上传失败提示");

            var message =
                this.LocalizationService?.GetErrorString(Exceptions.ErrorCodeUnity.SystemError);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure,
                Exceptions.ErrorCodeUnity.SystemError,
                message);
            await BusinessFlowService.FailFlowAsync(this.FlowData!.FlowId!.Value, Exceptions.ErrorCodeUnity.SystemError,
                e.ToString());
            if (!string.IsNullOrEmpty(message))
                await this.DialogService?.ShowErrorAsync(message);
        }
    }

    private void GotoNext()
    {
        if (_photoPrintOption!.CurrentValue.Enabled)
        {
            NextStepCommand.Execute(typeof(PhotoTemplateSelectViewModel));
        }
        else
        {
            if (_entrySlipOption!.CurrentValue.Enabled)
            {
                NextStepCommand.Execute(FlowData!.EntrySlipEnablePrint
                    ? typeof(EntrySlipPrinterViewModel)
                    : typeof(ElectronicSlipViewModel));
            }
            else
            {
                NextStepCommand.Execute(typeof(FinishedViewModel));
            }
        }
    }
}