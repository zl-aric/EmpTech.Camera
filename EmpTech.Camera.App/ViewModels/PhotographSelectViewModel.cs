using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Service.Logic;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotographSelectViewModel : ViewModelBase
{
    public ObservableCollection<PhotoItem> Photos { get; } = [];

    public PhotographSelectViewModel()
    {
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testphoto.jpg");
        this.CanNextStep = false;
        this.Photos.Clear();
        this.Photos.Add(new PhotoItem()
        {
            Validated = true,
            NotValidatedReason = "错误1",
            OriginalPath = path,
            PhotoPath = path
        });
        this.Photos.Add(new PhotoItem()
        {
            Validated = true,
            NotValidatedReason = "错误2",
            OriginalPath = path,
            PhotoPath = path
        });
        this.SelectedPhoto = this.Photos.FirstOrDefault(r => r.Validated);
        this.CanRetake = true;
    }

    public PhotographSelectViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        TakePhotoRecordService recordService,
        FlowData flowData,
        IOptionsMonitor<TakePhotoOption> option,
        ILogger<PhotographSelectViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData)
    {
        this.CanNextStep = false;
        this.Photos.Clear();
        foreach (var photo in flowData.Photos)
            this.Photos.Add(photo);
        this.SelectedPhoto = this.Photos.FirstOrDefault(r => r.Validated);
        if (option.CurrentValue.RestrictionEnable)
        {
            var records = recordService.GetLastRecordCountAsync(this.FlowData!.No, option.CurrentValue.IntervalTime)
                .GetAwaiter().GetResult();
            this.FlowData!.ReTakeTimes = Math.Max(0, option.CurrentValue.TakePhotoTimes - records);
            this.CanRetake = this.FlowData!.ReTakeTimes > 0 && option.CurrentValue.ShowReTakeButton;
        }
        else
        {
            this.CanRetake = option.CurrentValue.ShowReTakeButton;
        }
    }

    [ObservableProperty] private bool canRetake;
    [ObservableProperty] private PhotoItem? selectedPhoto;

    [RelayCommand]
    public void ReTake()
    {
        this.NavigationService?.NavigateTo(typeof(PhotographViewModel));
    }

    partial void OnSelectedPhotoChanged(PhotoItem? value)
    {
        if (value is not { Validated: true }) return;
        if (this.FlowData == null) return;
        this.FlowData!.SelectedPhoto = value;
        CanNextStep = true;
    }
}