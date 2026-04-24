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
using EmpTech.Camera.App.Timer;
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Camera.App.Enums;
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
        public string WarningText { get; set; } = string.Empty;

        /// <summary>
        /// 照片路径
        /// </summary>
        public string PhotoPath { get; set; } = string.Empty;

        /// <summary>
        /// 是否可用（有照片）
        /// </summary>
        public bool IsAvailable { get; set; }

        /// <summary>
        /// 是否被选中
        /// </summary>
        [ObservableProperty]
        private bool isSelected;
    }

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
            var k when k == EmpTechUnity.IDCardPhotoType
                => (BusinessType.IDCard, "PhotographMultiple.IDCardPhoto", "PhotographMultiple.IDCardWarning"),
            var k when k == EmpTechUnity.ExitAndEntryPhotoType
                => (BusinessType.ExitAndEntry, "PhotographMultiple.ExitAndEntryPhoto", "PhotographMultiple.ExitAndEntryWarning"),
            var k when k == EmpTechUnity.ExitAndEntryBluePhotoType
                => (BusinessType.ExitAndEntry, "PhotographMultiple.ExitAndEntryPhoto", "PhotographMultiple.ExitAndEntryWarning"),
            var k when k == EmpTechUnity.DriverLicensePhotoType
                => (BusinessType.DriverLicense, "PhotographMultiple.DriverLicensePhoto", "PhotographMultiple.DriverLicenseWarning"),
            var k when k == EmpTechUnity.SocialSecurityPhotoType
                => (BusinessType.SocialSecurity, "PhotographMultiple.SocialSecurityPhoto", "PhotographMultiple.SocialSecurityWarning"),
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

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ConfirmCommand))]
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
        this.FlowData!.BusinessType = combinedType;

        // 设置 SelectedPhoto 为第一个选中的业务类型对应的照片
        var firstItem = selectedItems.First();
        var cropPhotos = this.FlowData.PhotoRecord.CropPhotos;
        var photoTypeKey = firstItem.BusinessType switch
        {
            BusinessType.IDCard => EmpTechUnity.IDCardPhotoType,
            BusinessType.ExitAndEntry => cropPhotos.ContainsKey(EmpTechUnity.ExitAndEntryPhotoType)
                ? EmpTechUnity.ExitAndEntryPhotoType
                : EmpTechUnity.ExitAndEntryBluePhotoType,
            BusinessType.DriverLicense => EmpTechUnity.DriverLicensePhotoType,
            BusinessType.SocialSecurity => EmpTechUnity.SocialSecurityPhotoType,
            _ => EmpTechUnity.ExitAndEntryPhotoType
        };

        if (cropPhotos.TryGetValue(photoTypeKey, out var photos))
        {
            this.FlowData.SelectedPhoto = photos.FirstOrDefault(p => p.PhotoPathExists);
        }

        GotoNext();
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
