using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;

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
            NotValidatedReason = "不符合要求，不符合要求，不符合要求不符合要求不符合要求不符合要求不符合要求，不符合要求",
            OriginalPath = path,
            PhotoPath = path
        });
        this.Photos.Add(new PhotoItem()
        {
            Validated = true,
            NotValidatedReason = "不符合要求，不符合要求，不符合要求不符合要求不符合要求不符合要求不符合要求，不符合要求",
            OriginalPath = path,
            PhotoPath = path
        });
        this.SelectedPhoto = this.Photos.FirstOrDefault(r => r.Validated);
        this.CanRetake = true;
    }

    public PhotographSelectViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData,
        ILogger<PhotographSelectViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData)
    {
        this.CanNextStep = false;
        this.Photos.Clear();
        foreach (var photo in flowData.Photos)
            this.Photos.Add(photo);
        this.SelectedPhoto = this.Photos.FirstOrDefault(r => r.Validated);
        this.CanRetake = this.FlowData!.ReTakeTimes > 0;
    }

    [ObservableProperty] private bool canRetake;
    [ObservableProperty] private PhotoItem? selectedPhoto;

    [RelayCommand]
    public void ReTake()
    {
        this.FlowData!.ReTakeTimes--;
        this.NavigationService?.GoBack();
    }

    partial void OnSelectedPhotoChanged(PhotoItem? value)
    {
        if (value is not { Validated: true }) return;
        if (this.FlowData != null)
        {
            this.FlowData!.SelectedPhoto = value;
            CanNextStep = true;
        }
    }
}