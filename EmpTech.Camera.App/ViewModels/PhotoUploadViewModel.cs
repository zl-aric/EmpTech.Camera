using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.WebSockets;
using System.Threading.Tasks;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.App.Settings.PhotoPrint;
using EmpTech.Camera.App.Settings.SlipPrint;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;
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
    private readonly IOptionsMonitor<PhotoPrinterExtenOption>? _photoPrintOption;
    private readonly IOptionsMonitor<EntrySlipExtenOption> _entrySlipOption;
    private readonly IHXWebService? _hxWebService;
    private readonly ResiliencePipeline? _compositePipeline;


    public PhotoUploadViewModel()
    {
        CacheEnable = false;
    }

    public PhotoUploadViewModel(
        IServiceProvider serviceProvider,
        INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        IOptionsMonitor<PhotoPrinterExtenOption> photoPrintOption,
        IOptionsMonitor<EntrySlipExtenOption> entrySlipOption,
        IOptionsMonitor<GeneralOption> generalOption,
        IDialogService dialogService,
        ILogger<PhotoUploadViewModel> logger)
        : base(generalOption, navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        var key = HXWebServiceConstants.GetServiceKey(generalOption.CurrentValue.HXWebServiceRuntime);
        _hxWebService = serviceProvider.GetRequiredKeyedService<IHXWebService>(key);
        this._entrySlipOption = entrySlipOption;
        this._photoPrintOption = photoPrintOption;
        this._compositePipeline = CreateCompositePipeline();
        CacheEnable = false;
    }


    protected override async Task OnLoaded()
    {
        if (this.FlowData!.BusinessType == BusinessType.ExitAndEntry)
            await UploadPhoto();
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
        builder.AddRetry(new RetryStrategyOptions //重试3次
        {
            ShouldHandle = new PredicateBuilder()
                .Handle<HttpRequestException>()
                .Handle<WebSocketException>()
                .Handle<EmpTechException>(),
            MaxRetryAttempts = 3
        });
        return builder.Build();
    }

    private async Task UploadPhoto()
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
                await this._hxWebService!.SavePaperPhotoAsync(model));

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
            if (!string.IsNullOrEmpty(message))
                await this.DialogService?.ShowErrorAsync(message);
        }
        catch (Exception e)
        {
            this.Logger?.LogError(e, "照片上传失败");
            if (AudioService != null)
                await AudioService.PlayAsync("照片上传失败提示");

            var message =
                this.LocalizationService?.GetErrorString(EmpTech.Camera.App.Exceptions.ErrorCodeUnity.SystemError);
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