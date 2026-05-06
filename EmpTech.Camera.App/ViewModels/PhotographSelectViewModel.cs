using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Settings.PhotoPrint;
using EmpTech.Camera.App.Settings.PhotoQualityValidate;
using EmpTech.Camera.App.Settings.PhotoStore;
using EmpTech.Camera.App.Settings.SlipPrint;
using EmpTech.Camera.App.Timer;
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Core.Enums;
using EmpTech.Core.Exceptions;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.ViewModels;

/// <summary>
/// 照片选择页面-只有单功能照相才会进入到这个页面
/// </summary>
public partial class PhotographSelectViewModel : ViewModelBase
{
    private long _eventId;
    private MessengerCountdownTimer? _autoSelectPhotoTimer;
    private readonly IOptionsMonitor<TakePhotoOption>? _option;
    private readonly IOptionsMonitor<PhotoPrinterExtenOption>? _photoPrintOption;
    private readonly IOptionsMonitor<EntrySlipExtenOption>? _entrySlipOption;
    private readonly IOptionsMonitor<PhotoStoreExtenOption>? _photoStoreOption;
    private readonly IOptionsMonitor<PhotoQualityValidateExtenOption>? _photoQualityValidateOption;
    private readonly IPhotoQualityValidate? _iPhotoQualityValidate;
    public ObservableCollection<PhotoItem> Photos { get; } = [];

    public PhotographSelectViewModel()
    {
        this.DesignInit();
    }

    public PhotographSelectViewModel(IServiceProvider provider) : base(provider)
    {
        this._photoQualityValidateOption =
            provider.GetRequiredService<IOptionsMonitor<PhotoQualityValidateExtenOption>>();

        // 根据当前业务类型从 PhotoQualityValidateExtenOption 配置中读取对应的质检插件 Key
        var currentBusinessType = FlowData?.BusinessType ?? BusinessType.ExitAndEntry;
        var pluginConfig = _photoQualityValidateOption?.CurrentValue.BusinessTypeConfigs
            .FirstOrDefault(c => c.BusinessType == currentBusinessType);
        var pluginKeys = _photoQualityValidateOption.CurrentValue.Runtime == PeripheralDeviceRuntime.Mock
            ? [PluginConstants.MockPlugin]
            : pluginConfig?.SelectedPluginKeys ?? [];
        var firstPluginKey = pluginKeys.FirstOrDefault() ?? PluginConstants.MockPlugin;
        _iPhotoQualityValidate = provider.GetRequiredKeyedService<IPhotoQualityValidate>(firstPluginKey);

        this._photoPrintOption = provider.GetRequiredService<IOptionsMonitor<PhotoPrinterExtenOption>>();
        this._entrySlipOption = provider.GetRequiredService<IOptionsMonitor<EntrySlipExtenOption>>();
        this._photoStoreOption = provider.GetRequiredService<IOptionsMonitor<PhotoStoreExtenOption>>();
        this._option = provider.GetRequiredService<IOptionsMonitor<TakePhotoOption>>();
        this.Init();
    }

    private void DesignInit()
    {
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testphoto.jpg");
        this.CanConfirm = false;
        this.Photos.Clear();
        this.Photos.Add(new PhotoItem()
        {
            Validated = false,
            NotValidatedReason = "错误1",
            OriginalPath = path,
            PhotoPath = path
        });
        this.Photos.Add(new PhotoItem()
        {
            Validated = false,
            NotValidatedReason = "错误2",
            OriginalPath = path,
            PhotoPath = path
        });
        RecalculateSelectable();
        this.SelectedPhoto = this.Photos.FirstOrDefault(r => r.Validated);
        this.CanRetake = true;
        this.TipText = "对照片不满意？您还有1次重拍机会重拍";
        this.SubTitleContent = "请选择照片";
    }

    private void Init()
    {
        this.CanConfirm = false;
        this.Photos.Clear();
        foreach (var photo in this.FlowData!.PhotoRecord.CropPhotos.Values.SelectMany(r => r))
            this.Photos.Add(photo);
        RecalculateSelectable();
        this.SelectedPhoto = this.Photos.FirstOrDefault(r => r.Validated);
        if (this.SelectedPhoto != null)
        {
            StartCountdown();
        }
        else
        {
            SubTitleContent = GetLocalizedString("PhotographSelect.NoQalifiedPhotoSubTitle");
        }

        //拍照限制已经开启
        if (this._option!.CurrentValue.RestrictionEnable)
        {
            //有合格的照片
            if (this.SelectedPhoto != null)
            {
                var records = this.TakePhotoRecordService!
                    .GetLastRecordCountAsync(this.FlowData!.No, this._option!.CurrentValue.IntervalTime)
                    .GetAwaiter().GetResult();
                this.FlowData!.ReTakeTimes = Math.Max(0, this._option!.CurrentValue.TakePhotoTimes - records);
                this.CanRetake = this.FlowData!.ReTakeTimes > 0 && this._option!.CurrentValue.ShowReTakeButton;
                this.TipText = string.Format(GetLocalizedString("PhotographSelect.LimitedTipText"),
                    this.FlowData.ReTakeTimes);
                this.SubHeaderTextState = SubHeaderTextState.Successful;
            }
            else
            {
                //无合格的照片
                this.CanRetake = true;
                this.TipText = GetLocalizedString("PhotographSelect.NoLimitedTipText");
                this.SubHeaderTextState = SubHeaderTextState.Failed;
            }
        }
        else
        {
            //拍照限制未开启
            this.FlowData!.ReTakeTimes = 1;
            this.CanRetake = true;
            this.TipText = GetLocalizedString("PhotographSelect.NoLimitedTipText");
            //有合格的照片
            this.SubHeaderTextState =
                this.SelectedPhoto != null ? SubHeaderTextState.Successful : SubHeaderTextState.Failed;
        }
    }

    protected override Task OnLoaded()
    {
        AudioService?.PlayAsync(this.SelectedPhoto != null ? "选择照片提示" : "需要重拍提示");
        return Task.CompletedTask;
    }

    [ObservableProperty] private bool canRetake;
    [ObservableProperty] private PhotoItem? selectedPhoto;
    [ObservableProperty] private string subTitleContent = string.Empty;
    [ObservableProperty] private string tipText = string.Empty;
    [ObservableProperty] private SubHeaderTextState subHeaderTextState;

    [RelayCommand]
    public async Task ReTake()
    {
        SyncActivityContext();
        this.Logger?.LogInformation("用户选择重拍");
        StopAutoSelectPhotoTimer();
        await this.NavigationService!.NavigateToAsync(typeof(PhotographViewModel));
    }

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(ConfirmCommand))]
    private bool canConfirm = true;

    [RelayCommand(CanExecute = nameof(CanConfirm))]
    public async Task Confirm()
    {
        SyncActivityContext();
        this.Logger?.LogInformation("用户已经选择照片");
        if (this.SelectedPhoto == null) return;
        StopAutoSelectPhotoTimer();

        if (this.SelectedPhoto.Validated)
        {
            var validateResult = await PhotoQualityValidateAsync();
            if (validateResult)
            {
                this.Logger?.LogInformation("照片检测通过,进入下一步");
                GotoNext();
            }
            else
            {
                //流程异常
            }
        }
        else
        {
            this.Logger?.LogInformation("照片检测未通过,需要管理员处理");
            var result = await this.DialogService?.ShowPhotoManualAsync(this.SelectedPhoto.NotValidatedReason);
            this.Logger?.LogInformation($"管理员处理结果:{result}", result.ToString());
            if (result == DialogResult.Yes)
            {
                result = await this.DialogService?.ShowDialogAsync<AdminConfirmDialogModel>();
                this.Logger?.LogInformation($"管理员身份证验证结果:{result}", result.ToString());
                if (result == DialogResult.Yes)
                {
                    GotoNext();
                }
            }
        }
    }

    private async Task<bool> PhotoQualityValidateAsync()
    {
        //进行人检
        if (!this._photoQualityValidateOption!.CurrentValue.Enable) return true;
        //当前业务类型是否需要进行质检
        var config = this._photoQualityValidateOption!.CurrentValue.BusinessTypeConfigs
            .FirstOrDefault(c => c.BusinessType == this.FlowData!.BusinessType);
        if (config is not { SelectedPluginKeys.Count: > 0 }) return true;

        if (this._photoQualityValidateOption!.CurrentValue.BusinessTypeConfigs.All(c => c.BusinessType != this.FlowData!.BusinessType))
            return true;
        var dialog = await DialogService!.ShowNonInteractiveDialogAsync<ManualCheckDialogModel>();
        try
        {
            var photoType = this.FlowData!.BusinessType switch
            {
                BusinessType.ExitAndEntry => _option!.CurrentValue.PhotoBackgroundIsBlue
                    ? EmpTechUnity.ExitAndEntryBluePhotoType
                    : EmpTechUnity.ExitAndEntryPhotoType,
                BusinessType.IDCard => EmpTechUnity.IDCardPhotoType,
                BusinessType.DriverLicense => EmpTechUnity.DriverLicensePhotoType,
                _ => EmpTechUnity.ExitAndEntryPhotoType
            };

            var args = new ValidateArgs
            {
                DocumentNo = FlowData!.No,
                PhotoType = photoType,
                PhotoPath = SelectedPhoto!.PhotoPath
            };

            _eventId = await BusinessFlowService!.RecordEventStartAsync(PageId, "ManualCheck");
            var result = await _iPhotoQualityValidate!.ValidateAsync(args);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Success);
            if (result is { Successed: true, Data.DetectType: DetectType.OK })
            {
                if (!string.IsNullOrEmpty(result.Data.PhotoReceivePath))
                {
                    SelectedPhoto.PhotoPath = result.Data.PhotoReceivePath;
                }

                await dialog.CloseAsync();
                return true;
            }
            else
            {
                var errorMessage = result.ErrorMessage;
                var reason = this.LocalizationService!.GetErrorString("ManualCheckFailed");
                SelectedPhoto.NotValidatedReason = string.IsNullOrEmpty(errorMessage) ? reason : errorMessage;
                SelectedPhoto.Validated = false;
                await this.NavigationService!.RefreshAsync();
                await dialog.CloseAsync();
                return false;
            }
        }
        catch (EmpTechException ex)
        {
            this.Logger?.LogError(ex, ex.Message);
            var message = this.LocalizationService?.GetErrorString(ex.ErrorCode);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure, ex.ErrorCode, message);
            await BusinessFlowService!.FailFlowAsync(this.FlowData!.FlowId!.Value, ex.ErrorCode, ex.ToString());
            if (!string.IsNullOrEmpty(message))
                await this.DialogService!.ShowErrorAsync(message!);
            return false;
        }
        catch (Exception ex)
        {
            this.Logger?.LogError(ex, ex.Message);
            var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.SystemError);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure, ErrorCodeUnity.SystemError,
                message);
            await BusinessFlowService!.FailFlowAsync(this.FlowData!.FlowId!.Value, ErrorCodeUnity.SystemError,
                ex.ToString());
            if (!string.IsNullOrEmpty(message))
                await this.DialogService!.ShowErrorAsync(message!);
            return false;
        }
    }

    private void GotoNext()
    {
        // 从配置判断是否需要照片存储（上传）
        if (IsPhotoStoreEnabled())
        {
            NextStepCommand.Execute(typeof(PhotoUploadViewModel));
            return;
        }

        // 不需要上传，跳过上传页面，直接进入下一步
        if (_photoPrintOption!.CurrentValue.Enabled)
        {
            NextStepCommand.Execute(typeof(PhotoTemplateSelectViewModel));
        }
        else if (_entrySlipOption!.CurrentValue.Enabled)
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

    /// <summary>
    /// 判断选中业务类型是否需要照片存储（上传）
    /// </summary>
    private bool IsPhotoStoreEnabled()
    {
        // 全局照片存储开关
        if (!_photoStoreOption!.CurrentValue.Enable) return false;

        // 检查选中业务类型中是否有任一开启了照片存储
        return _photoStoreOption!.CurrentValue.PhotoStoreConfigs
            .Any(c => c.SelectedPluginKeys.Count > 0 && FlowData!.SelectedBusinessType.HasFlag(c.BusinessType));
    }
    
    /// <summary>
    /// 计算照片是否可以选择
    /// </summary>
    private void RecalculateSelectable()
    {
        if (this.Photos.Any(r => r.Validated))
        {
            foreach (var photo in this.Photos)
            {
                photo.IsSelectable = photo.Validated;
            }
        }
        else
        {
            foreach (var photo in this.Photos)
            {
                if (photo.PhotoPathExists)
                    photo.IsSelectable = true;
            }
        }
    }

    protected override async Task OnPageClosingAsync()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
        StopAutoSelectPhotoTimer();
    }

    private void StopAutoSelectPhotoTimer()
    {
        if (_autoSelectPhotoTimer == null) return;
        _autoSelectPhotoTimer?.Stop();
        _autoSelectPhotoTimer = null;
    }

    partial void OnSelectedPhotoChanged(PhotoItem? value)
    {
        if (value == null) return;
        if (this.FlowData == null) return;
        this.FlowData!.SelectedPhoto = value;
        EmpTechUnity.RunOnUIThread(() => { CanConfirm = true; });
    }

    private void StartCountdown()
    {
        var countdown = 15;
        if (this._option != null)
            countdown = this._option.CurrentValue.AutoSelectPhotoTime;

        _autoSelectPhotoTimer = new MessengerCountdownTimer(countdown);
        var subTitle = GetLocalizedString("PhotographSelect.SubTitle");
        _autoSelectPhotoTimer.Tick += async (_, remaining) =>
        {
            EmpTechUnity.RunOnUIThread(() => { SubTitleContent = string.Format(subTitle, remaining); });
        };
        _autoSelectPhotoTimer.Expired += async (_, _) =>
        {
            var manualCheck = await PhotoQualityValidateAsync();
            if (manualCheck)
                GotoNext();
        };
        _autoSelectPhotoTimer.Start();
        EmpTechUnity.RunOnUIThread(() => { SubTitleContent = string.Format(subTitle, countdown); });
    }
}