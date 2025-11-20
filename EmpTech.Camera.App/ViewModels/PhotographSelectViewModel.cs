using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Settings.General;
using EmpTech.Camera.App.Settings.ManualCheck;
using EmpTech.Camera.App.Timer;
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Core.Exceptions;
using EmpTech.ManualCheck.ChengDu;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotographSelectViewModel : ViewModelBase
{
    private long _eventId;
    private MessengerCountdownTimer? _autoSelectPhotoTimer;
    private readonly IOptionsMonitor<TakePhotoOption>? _option;
    private readonly IOptionsMonitor<ManualCheckExtenOption>? _manualCheckOption;
    private readonly IManualCheckService? _manualCheckService;
    public ObservableCollection<PhotoItem> Photos { get; } = [];

    public PhotographSelectViewModel()
    {
        this.DesignInit();
    }

    public PhotographSelectViewModel(IServiceProvider provider) : base(provider)
    {
        this._manualCheckOption = provider.GetRequiredService<IOptionsMonitor<ManualCheckExtenOption>>();
        var manualCheckKey = ManualCheckConstants.GetServiceKey(_manualCheckOption.CurrentValue.Runtime);
        _manualCheckService = provider.GetRequiredKeyedService<IManualCheckService>(manualCheckKey);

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
        foreach (var photo in this.FlowData!.Photos)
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
    public void ReTake()
    {
        SyncActivityContext();
        this.Logger?.LogInformation("用户选择重拍");
        StopAutoSelectPhotoTimer();
        this.NavigationService?.NavigateTo(typeof(PhotographViewModel));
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
            var manualCheckResult = await GoManualCheckAsync();
            if (manualCheckResult)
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

    private async Task<bool> GoManualCheckAsync()
    {
        //进行人检
        if (!this._manualCheckOption!.CurrentValue.Enabled) return true;
        var dialog = await DialogService!.ShowNonInteractiveDialogAsync<ManualCheckDialogModel>();
        try
        {
            var filename = Path.GetFileName(SelectedPhoto!.PhotoPath);
            var imageBytes = await File.ReadAllBytesAsync(SelectedPhoto.PhotoPath);
            var imageBase64Str = Convert.ToBase64String(imageBytes);
            var args = new UploadParameters
            {
                FileBaseInfo = imageBase64Str,
                FileName = filename,
                Sfzhm = FlowData!.No
            };

            //照片使用类型：成都只有出入境业务，身份证，驾驶证其实用不上
            args.UseType = this.FlowData.BusinessType switch
            {
                BusinessType.ExitAndEntry => _option!.CurrentValue.PhotoBackgroundIsBlue ? 1 : 2,
                BusinessType.IDCard => 0,
                BusinessType.DriverLicense => 4,
                _ => args.UseType
            };

            _eventId = await BusinessFlowService!.RecordEventStartAsync(PageId, "ManualCheck");
            var result = await _manualCheckService!.UploadPhotoForCheckAsync(args);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Success);
            if (result.Success)
            {
                //将文件保存到本地
                var newPath = EmpTechUnity.SaveBase64Image(result.Content,
                    this._manualCheckOption!.CurrentValue.StoragePath, result.FileId);
                SelectedPhoto.PhotoPath = newPath;
                dialog.CancelCommand?.Execute(null);

                return true;
            }
            else
            {
                var errorMessage = result.Content;
                var reason = this.LocalizationService!.GetErrorString("ManualCheckFailed");
                SelectedPhoto.NotValidatedReason = string.IsNullOrEmpty(errorMessage) ? reason : errorMessage;
                SelectedPhoto.Validated = false;
                this.NavigationService!.Refresh();
                dialog.CancelCommand?.Execute(null);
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
        NextStepCommand.Execute(typeof(PhotoUploadViewModel));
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

    protected override async Task OnDetachedFromVisualTree()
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
            var manualCheck = await GoManualCheckAsync();
            if (manualCheck)
                GotoNext();
        };
        _autoSelectPhotoTimer.Start();
        EmpTechUnity.RunOnUIThread(() => { SubTitleContent = string.Format(subTitle, countdown); });
    }
}