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
using EmpTech.Camera.App.Settings.PhotoPrint;
using EmpTech.Camera.App.Settings.SlipPrint;
using EmpTech.Camera.App.Settings.PhotoQualityValidate;
using EmpTech.Camera.App.Settings.PhotoStore;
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
        /// 是否可用,原始机检 是否已经通过
        /// </summary>
        [ObservableProperty] private bool _isAvailable;

        /// <summary>
        /// 是否已经质检
        /// </summary>
        public bool HasValidated { get; set; }

        /// <summary>
        /// 质量检测是否已经通过
        /// </summary>
        public bool ValidateResult { get; set; }

        /// <summary>
        /// 是否被选中
        /// </summary>
        [ObservableProperty] private bool isSelected;
    }

    private readonly IOptionsMonitor<PhotoQualityValidateExtenOption>? _photoQualityValidateOption;
    private readonly IOptionsMonitor<TakePhotoOption>? _option;
    private readonly IOptionsMonitor<PhotoPrinterExtenOption>? _photoPrintOption;
    private readonly IOptionsMonitor<EntrySlipExtenOption>? _entrySlipOption;
    private readonly IOptionsMonitor<PhotoStoreExtenOption>? _photoStoreOption;
    private MessengerCountdownTimer? _autoConfirmTimer;

    /// <summary>
    /// 业务类型照片列表
    /// </summary>
    public ObservableCollection<BusinessTypePhotoItem> BusinessTypePhotos { get; } = [];

    public PhotographMultipleViewModel()
    {
    }

    public PhotographMultipleViewModel(IServiceProvider provider) : base(provider)
    {
        this._photoQualityValidateOption =
            provider.GetRequiredService<IOptionsMonitor<PhotoQualityValidateExtenOption>>();
        this._option = provider.GetRequiredService<IOptionsMonitor<TakePhotoOption>>();
        this._photoPrintOption = provider.GetRequiredService<IOptionsMonitor<PhotoPrinterExtenOption>>();
        this._entrySlipOption = provider.GetRequiredService<IOptionsMonitor<EntrySlipExtenOption>>();
        this._photoStoreOption = provider.GetRequiredService<IOptionsMonitor<PhotoStoreExtenOption>>();
        this.Init();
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
            p.IsAvailable && p.BusinessType == this.GeneralOption!.CurrentValue.DefaultBusinessType);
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

        if (!cropPhotos.TryGetValue(photoTypeKey, out var photos) || photos.Count <= 0) return;
        var photo = photos.FirstOrDefault();
        if (photo == null) return;
        var item = new BusinessTypePhotoItem
        {
            BusinessType = businessType.Value,
            DisplayName = GetLocalizedString(displayNameKey),
            WarningText = photo.Validated ? GetLocalizedString(warningTextKey) : photo.NotValidatedReason,
            PhotoPath = photo.PhotoPath,
            IsAvailable = photo.Validated,
            IsSelected = false
        };
        item.PropertyChanged += OnItemPropertyChanged;
        this.BusinessTypePhotos.Add(item);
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
        if (item is not { IsAvailable: true }) return;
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

        var combinedType = selectedItems.Aggregate((BusinessType)0, (acc, t) => acc | t.BusinessType);
        this.FlowData!.SelectedBusinessType = combinedType;
        var firstPhotoTypeKey = MapBusinessTypeToPhotoTypeKey(selectedItems[0].BusinessType);
        this.FlowData!.SelectedPhoto = this.FlowData.PhotoRecord.CropPhotos[firstPhotoTypeKey][0];

        if (selectedItems.All(p => p is { HasValidated: true, ValidateResult: true }))
        {
            GotoNext();
        }
        else
        {
            //照片质检
            var validateResult = await PhotoQualityValidateAsync();
            if (validateResult)
            {
                GotoNext();
            }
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

            var config = this._photoQualityValidateOption!.CurrentValue.BusinessTypeConfigs
                .FirstOrDefault(c => c.BusinessType == bt);
            if (config is not { SelectedPluginKeys.Count: > 0 }) continue;

            var photoItem = this.BusinessTypePhotos.FirstOrDefault(p => p.BusinessType == bt);
            if (photoItem is not { IsAvailable: true }) continue;

            // 已验证通过的项跳过
            if (photoItem.HasValidated && photoItem.ValidateResult) continue;

            var pluginKeys = this._photoQualityValidateOption.CurrentValue.Runtime == PeripheralDeviceRuntime.Mock
                ? [PluginConstants.MockPlugin]
                : config.SelectedPluginKeys;

            var photoType = MapBusinessTypeToPhotoTypeKey(bt);

            foreach (var pluginKey in pluginKeys)
            {
                var plugin = this.ServiceProvider!.GetRequiredKeyedService<IPhotoQualityValidate>(pluginKey);
                validationItems.Add((bt, photoItem, plugin, photoType));
            }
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

                var result = await item.Plugin.ValidateAsync(args);
                var validateResult = result is { Successed: true, Data.DetectType: DetectType.OK };
                item.PhotoItem.HasValidated = true;
                item.PhotoItem.ValidateResult = validateResult;
                //图片替换
                if (!string.IsNullOrEmpty(result.Data?.PhotoReceivePath))
                {
                    item.PhotoItem.PhotoPath = result.Data.PhotoReceivePath;
                }

                //如果质检未通过
                if (!item.PhotoItem.ValidateResult)
                {
                    var reason = result.ErrorMessage;
                    item.PhotoItem.WarningText = reason;
                    item.PhotoItem.IsAvailable = false;
                    item.PhotoItem.IsSelected = false;
                }

                return (Item: item, Result: result);
            }).ToArray();

            var results = await Task.WhenAll(tasks);

            // 检查质检结果
            var failedResults = results.Where(r => r.Result is not { Successed: true, Data.DetectType: DetectType.OK })
                .ToList();

            if (failedResults.Count == 0)
            {
                await dialog.CloseAsync();
                return true;
            }

            await dialog.CloseAsync();
            return false;
        }
        catch (Exception ex)
        {
            this.Logger?.LogError(ex, "照片质检并行执行异常");
            await dialog.CloseAsync();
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