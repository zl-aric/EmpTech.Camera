using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Timer;
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Settings.PhotoQualityValidate;
using EmpTech.Core;
using EmpTech.Core.Enums;
using EmpTech.Core.Exceptions;
using EmpTech.QualityValidate.Bases;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.ViewModels;

/// <summary>
/// 多业务类型照片选择页面
/// </summary>
public partial class PhotographMultipleViewModel : ViewModelBase
{
    /// <summary>
    /// 业务类型照片卡片项
    /// </summary>
    public partial class BusinessTypePhotoItem : ObservableObject
    {
        /// <summary>
        /// 业务类型
        /// </summary>
        public BusinessType BusinessType { get; set; }

        /// <summary>
        /// 显示名称
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>
        /// 警告提示文字
        /// </summary>
        [ObservableProperty] private string _warningText = string.Empty;

        /// <summary>
        /// 照片路径
        /// </summary>
        public string PhotoPath { get; set; } = string.Empty;

        /// <summary>
        /// 是否可用（有照片且未质检失败）
        /// </summary>
        [ObservableProperty] private bool _isAvailable;

        /// <summary>
        /// 是否被选中
        /// </summary>
        [ObservableProperty] private bool isSelected;
    }

    private readonly IOptionsMonitor<PhotoQualityValidateExtenOption>? _photoQualityValidateOption;
    private readonly IOptionsMonitor<TakePhotoOption>? _option;
    private MessengerCountdownTimer? _autoConfirmTimer;

    /// <summary>
    /// 业务类型照片列表
    /// </summary>
    public ObservableCollection<BusinessTypePhotoItem> BusinessTypePhotos { get; } = [];

    public PhotographMultipleViewModel()
    {
        this.DesignInit();
    }

    public PhotographMultipleViewModel(IServiceProvider provider) : base(provider)
    {
        this._photoQualityValidateOption =
            provider.GetRequiredService<IOptionsMonitor<PhotoQualityValidateExtenOption>>();
        this._option = provider.GetRequiredService<IOptionsMonitor<TakePhotoOption>>();
        this.Init();
    }

    private void DesignInit()
    {
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testphoto.jpg");
        this.BusinessTypePhotos.Clear();

        var idCardItem = new BusinessTypePhotoItem
        {
            BusinessType = BusinessType.IDCard,
            DisplayName = "身份证照片",
            WarningText = "将会覆盖您的原有身份证照片",
            PhotoPath = path,
            IsAvailable = true,
            IsSelected = true
        };
        idCardItem.PropertyChanged += OnItemPropertyChanged;
        this.BusinessTypePhotos.Add(idCardItem);

        var exitItem = new BusinessTypePhotoItem
        {
            BusinessType = BusinessType.ExitAndEntry,
            DisplayName = "出入境照片",
            WarningText = "将会覆盖您的原有护照照片",
            PhotoPath = path,
            IsAvailable = true,
            IsSelected = false
        };
        exitItem.PropertyChanged += OnItemPropertyChanged;
        this.BusinessTypePhotos.Add(exitItem);

        var driverItem = new BusinessTypePhotoItem
        {
            BusinessType = BusinessType.DriverLicense,
            DisplayName = "驾驶证照片",
            WarningText = "将会覆盖您的原有驾驶证照片",
            PhotoPath = path,
            IsAvailable = true,
            IsSelected = false
        };
        driverItem.PropertyChanged += OnItemPropertyChanged;
        this.BusinessTypePhotos.Add(driverItem);

        this.CanRetake = true;
        this.TipText = "对照片不满意？您还有1次重拍机会";
        this.SubTitleContent = GetLocalizedString("PhotographMultiple.SubTitle");
        UpdateCanConfirm();
    }

    private void Init()
    {
        this.BusinessTypePhotos.Clear();

        var cropPhotos = this.FlowData?.PhotoRecord.CropPhotos;
        if (cropPhotos != null)
        {
            foreach (var photoTypeKey in cropPhotos.Keys)
            {
                TryAddPhotoItem(cropPhotos, photoTypeKey);
            }
        }

        //默认选中主业务
        var mainBusiness = this.BusinessTypePhotos.FirstOrDefault(p =>
            p.IsAvailable && p.BusinessType == this.BTypeOption!.CurrentValue.DefaultBusinessType);
        if (mainBusiness != null)
        {
            mainBusiness.IsSelected = true;
        }

        // 拍照限制已经开启
        if (this._option!.CurrentValue.RestrictionEnable)
        {
            var records = this.TakePhotoRecordService!
                .GetLastRecordCountAsync(this.FlowData!.No, this._option.CurrentValue.IntervalTime)
                .GetAwaiter().GetResult();
            this.FlowData!.ReTakeTimes = Math.Max(0, this._option.CurrentValue.TakePhotoTimes - records);
            this.CanRetake = this.FlowData!.ReTakeTimes > 0 && this._option.CurrentValue.ShowReTakeButton;
            this.TipText = string.Format(GetLocalizedString("PhotographSelect.LimitedTipText"),
                this.FlowData.ReTakeTimes);
        }
        else
        {
            // 拍照限制未开启
            this.FlowData!.ReTakeTimes = 1;
            this.CanRetake = true;
            this.TipText = GetLocalizedString("PhotographSelect.NoLimitedTipText");
        }

        this.SubTitleContent = GetLocalizedString("PhotographMultiple.SubTitle");
        this.SubHeaderTextState = Enums.SubHeaderTextState.Default;
        UpdateCanConfirm();
    }

    private void TryAddPhotoItem(ReadOnlyDictionary<string, List<PhotoItem>> cropPhotos, string photoTypeKey)
    {
        var (businessType, displayNameKey, warningTextKey) = photoTypeKey switch
        {
            EmpTechUnity.IDCardPhotoType => (BusinessType.IDCard, "PhotographMultiple.IDCardPhoto",
                "PhotographMultiple.IDCardWarning"),
            EmpTechUnity.ExitAndEntryPhotoType => (BusinessType.ExitAndEntry, "PhotographMultiple.ExitAndEntryPhoto",
                "PhotographMultiple.ExitAndEntryWarning"),
            EmpTechUnity.ExitAndEntryBluePhotoType => (BusinessType.ExitAndEntry,
                "PhotographMultiple.ExitAndEntryPhoto", "PhotographMultiple.ExitAndEntryWarning"),
            EmpTechUnity.DriverLicensePhotoType => (BusinessType.DriverLicense, "PhotographMultiple.DriverLicensePhoto",
                "PhotographMultiple.DriverLicenseWarning"),
            EmpTechUnity.SocialSecurityPhotoType => (BusinessType.SocialSecurity,
                "PhotographMultiple.SocialSecurityPhoto", "PhotographMultiple.SocialSecurityWarning"),
            _ => ((BusinessType?)null, string.Empty, string.Empty)
        };

        if (businessType == null) return;
        if (this.BusinessTypePhotos.Any(p => p.BusinessType == businessType)) return;

        if (cropPhotos.TryGetValue(photoTypeKey, out var photos) && photos.Count > 0)
        {
            var photo = photos.FirstOrDefault(p => p.PhotoPathExists);
            if (photo != null)
            {
                var item = new BusinessTypePhotoItem
                {
                    BusinessType = businessType.Value,
                    DisplayName = GetLocalizedString(displayNameKey),
                    WarningText = GetLocalizedString(warningTextKey),
                    PhotoPath = photo.PhotoPath,
                    IsAvailable = true,
                    IsSelected = false
                };
                item.PropertyChanged += OnItemPropertyChanged;
                this.BusinessTypePhotos.Add(item);
            }
        }
    }

    private void OnItemPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(BusinessTypePhotoItem.IsSelected))
        {
            UpdateCanConfirm();
        }
    }

    private void UpdateCanConfirm()
    {
        CanConfirm = this.BusinessTypePhotos.Any(p => p.IsSelected);
    }

    protected override Task OnLoaded()
    {
        AudioService?.PlayAsync("选择照片提示");
        return Task.CompletedTask;
    }

    [ObservableProperty] private bool canRetake;
    [ObservableProperty] private string subTitleContent = string.Empty;
    [ObservableProperty] private string tipText = string.Empty;
    [ObservableProperty] private SubHeaderTextState subHeaderTextState;

    /// <summary>
    /// 切换业务类型选中状态
    /// </summary>
    [RelayCommand]
    public async Task ToggleSelect(BusinessTypePhotoItem? item)
    {
        if (item == null || !item.IsAvailable) return;
        item.IsSelected = !item.IsSelected;
        await Task.CompletedTask;
    }

    [RelayCommand]
    public async Task ReTake()
    {
        SyncActivityContext();
        this.Logger?.LogInformation("用户选择重拍");
        StopAutoConfirmTimer();
        await this.NavigationService!.NavigateToAsync(typeof(PhotographViewModel));
    }

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(ConfirmCommand))]
    private bool canConfirm = true;

    [RelayCommand(CanExecute = nameof(CanConfirm))]
    public async Task Confirm()
    {
        SyncActivityContext();
        this.Logger?.LogInformation("用户已确认业务类型选择");
        StopAutoConfirmTimer();

        var selectedItems = this.BusinessTypePhotos.Where(p => p.IsSelected).ToList();
        if (!selectedItems.Any())
        {
            var tip = GetLocalizedString("PhotographMultiple.NoSelectionTip");
            await this.DialogService!.ShowErrorAsync(tip);
            return;
        }

        // 更新 BusinessType 为选中的组合
        var combinedType = selectedItems.Aggregate((BusinessType)0, (acc, t) => acc | t.BusinessType);
        this.FlowData!.SelectedBusinessType = combinedType;
        // 设置 SelectedPhoto 为第一个选中业务类型对应的照片
        var firstPhotoTypeKey = MapBusinessTypeToPhotoTypeKey(selectedItems[0].BusinessType);
        this.FlowData!.SelectedPhoto =
            this.FlowData.PhotoRecord.CropPhotos.TryGetValue(firstPhotoTypeKey, out var firstPhotos)
                ? firstPhotos.FirstOrDefault(p => p.PhotoPathExists)
                : null;

        //照片质检
        var validateResult = await PhotoQualityValidateAsync();
        if (validateResult)
        {
            GotoNext();
        }
    }

    private async Task<bool> PhotoQualityValidateAsync()
    {
        // 全局质检开关
        if (!this._photoQualityValidateOption!.CurrentValue.Enable) return true;

        var selectedBusinessType = this.FlowData!.SelectedBusinessType;
        if (selectedBusinessType == (BusinessType)0) return true;

        // 收集需要质检的业务类型及其插件、照片路径
        var validationItems =
            new List<(BusinessType Type, BusinessTypePhotoItem PhotoItem, IPhotoQualityValidate Plugin, string PhotoType
                )>();

        foreach (BusinessType bt in Enum.GetValues(typeof(BusinessType)))
        {
            if (bt == (BusinessType)0 || !selectedBusinessType.HasFlag(bt)) continue;

            var config = this.BTypeOption!.CurrentValue.BusinessTypeConfigs
                .FirstOrDefault(c => c.BusinessType == bt);
            if (config is not { QualityValidateEnabled: true }) continue;

            var photoItem = this.BusinessTypePhotos.FirstOrDefault(p => p.BusinessType == bt);
            if (photoItem is not { IsAvailable: true }) continue;

            var pluginKey = this._photoQualityValidateOption.CurrentValue.Runtime == PeripheralDeviceRuntime.Mock
                ? "MockPlugin"
                : config.SelectedPluginKey ?? "MockPlugin";
            var plugin = this.ServiceProvider!.GetRequiredKeyedService<IPhotoQualityValidate>(pluginKey);

            var photoType = MapBusinessTypeToPhotoTypeKey(bt);

            validationItems.Add((bt, photoItem, plugin, photoType));
        }

        if (validationItems.Count == 0) return true;

        var dialog = await DialogService!.ShowNonInteractiveDialogAsync<ManualCheckDialogModel>();
        try
        {
            // 并行执行所有质检
            var tasks = validationItems.Select(async item =>
            {
                var args = new ValidateArgs
                {
                    DocumentNo = FlowData!.No,
                    PhotoType = item.PhotoType,
                    PhotoPath = item.PhotoItem.PhotoPath
                };

                var eventId = await BusinessFlowService!.RecordEventStartAsync(PageId, $"ManualCheck_{item.Type}");
                try
                {
                    var result = await item.Plugin.ValidateAsync(args);
                    await BusinessFlowService!.UpdateEventEndAsync(eventId, EventState.Success);
                    return (Item: item, Result: result, Exception: (Exception?)null);
                }
                catch (EmpTechException ex)
                {
                    this.Logger?.LogError(ex, ex.Message);
                    var message = this.LocalizationService?.GetErrorString(ex.ErrorCode);
                    await BusinessFlowService!.UpdateEventEndAsync(eventId, EventState.Failure, ex.ErrorCode, message);
                    return (Item: item, Result: (EmpTechGenericityResult<DetectModel>?)null, Exception: ex);
                }
                catch (Exception ex)
                {
                    this.Logger?.LogError(ex, ex.Message);
                    var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.SystemError);
                    await BusinessFlowService!.UpdateEventEndAsync(eventId, EventState.Failure,
                        ErrorCodeUnity.SystemError, message);
                    return (Item: item, Result: (EmpTechGenericityResult<DetectModel>?)null, Exception: ex);
                }
            }).ToArray();

            var results = await Task.WhenAll(tasks);

            // 处理异常
            var exceptionResult = results.FirstOrDefault(r => r.Exception != null);
            if (exceptionResult.Exception != null)
            {
                var ex = exceptionResult.Exception;
                if (ex is EmpTechException empEx)
                {
                    var message = this.LocalizationService?.GetErrorString(empEx.ErrorCode);
                    await BusinessFlowService!.FailFlowAsync(this.FlowData!.FlowId!.Value, empEx.ErrorCode,
                        empEx.ToString());
                    if (!string.IsNullOrEmpty(message))
                        await this.DialogService!.ShowErrorAsync(message!);
                }
                else
                {
                    var message = this.LocalizationService?.GetErrorString(ErrorCodeUnity.SystemError);
                    await BusinessFlowService!.FailFlowAsync(this.FlowData!.FlowId!.Value, ErrorCodeUnity.SystemError,
                        ex.ToString());
                    if (!string.IsNullOrEmpty(message))
                        await this.DialogService!.ShowErrorAsync(message!);
                }

                dialog.CancelCommand?.Execute(null);
                return false;
            }

            // 检查质检结果
            var failedResults = results.Where(r => r.Result is not { Successed: true, Data.DetectType: DetectType.OK })
                .ToList();

            if (failedResults.Count == 0)
            {
                // 全部通过，更新照片回传路径
                foreach (var r in results)
                {
                    if (!string.IsNullOrEmpty(r.Result!.Data?.PhotoReceivePath))
                    {
                        r.Item.PhotoItem.PhotoPath = r.Result.Data.PhotoReceivePath;
                    }
                }

                dialog.CancelCommand?.Execute(null);
                return true;
            }

            // 部分或全部未通过：将失败项标记为不可选，在提示文字处显示错误信息
            var reason = this.LocalizationService!.GetErrorString("ManualCheckFailed");
            foreach (var r in failedResults)
            {
                var errMsg = r.Result?.ErrorMessage;
                r.Item.PhotoItem.WarningText = string.IsNullOrEmpty(errMsg) ? reason : errMsg;
                r.Item.PhotoItem.IsAvailable = false;
                r.Item.PhotoItem.IsSelected = false;
            }

            // 更新通过项的照片回传路径
            var passedResults = results.Where(r => r.Result is { Successed: true, Data.DetectType: DetectType.OK })
                .ToList();
            foreach (var r in passedResults.Where(r => !string.IsNullOrEmpty(r.Result!.Data?.PhotoReceivePath)))
            {
                r.Item.PhotoItem.PhotoPath = r.Result!.Data!.PhotoReceivePath;
            }

            // 更新 SelectedBusinessType 为仍然选中的项
            var stillSelected = this.BusinessTypePhotos.Where(p => p.IsSelected).ToList();
            if (stillSelected.Count != 0)
            {
                this.FlowData!.SelectedBusinessType =
                    stillSelected.Aggregate((BusinessType)0, (acc, t) => acc | t.BusinessType);
                dialog.CancelCommand?.Execute(null);
                return true;
            }

            // 全部失败，无可用项
            this.FlowData!.SelectedBusinessType = (BusinessType)0;
            dialog.CancelCommand?.Execute(null);
            return false;
        }
        catch (Exception ex)
        {
            this.Logger?.LogError(ex, "照片质检并行执行异常");
            dialog.CancelCommand?.Execute(null);
            return false;
        }
    }

    /// <summary>
    /// 将业务类型映射为照片类型 Key（考虑蓝底配置）
    /// </summary>
    private string MapBusinessTypeToPhotoTypeKey(BusinessType businessType)
    {
        return businessType switch
        {
            BusinessType.ExitAndEntry => _option!.CurrentValue.PhotoBackgroundIsBlue
                ? EmpTechUnity.ExitAndEntryBluePhotoType
                : EmpTechUnity.ExitAndEntryPhotoType,
            BusinessType.IDCard => EmpTechUnity.IDCardPhotoType,
            BusinessType.DriverLicense => EmpTechUnity.DriverLicensePhotoType,
            BusinessType.SocialSecurity => EmpTechUnity.SocialSecurityPhotoType,
            _ => EmpTechUnity.ExitAndEntryPhotoType
        };
    }

    private void GotoNext()
    {
        NextStepCommand.Execute(typeof(PhotoUploadViewModel));
    }

    protected override async Task OnPageClosingAsync()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
        StopAutoConfirmTimer();
    }

    private void StopAutoConfirmTimer()
    {
        if (_autoConfirmTimer == null) return;
        _autoConfirmTimer?.Stop();
        _autoConfirmTimer = null;
    }
}