using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotographSelectViewModel : ViewModelBase
{
    public ObservableCollection<PhotoItem> Photos { get; } = [];

    public PhotographSelectViewModel()
    {
        this.CanNextStep = false;
        this.Photos.Clear();
        this.Photos.Add(new PhotoItem()
        {
            Validated = true,
            NotValidatedReason = "不符合要求，不符合要求，不符合要求不符合要求不符合要求不符合要求不符合要求，不符合要求",
            OriginalPath = @"C:\Users\sz03852\Pictures\1231.jpg",
            PhotoPath = @"C:\Users\sz03852\Pictures\1231.jpg"
        });
        this.Photos.Add(new PhotoItem()
        {
            Validated = true,
            NotValidatedReason = "不符合要求，不符合要求，不符合要求不符合要求不符合要求不符合要求不符合要求，不符合要求",
            OriginalPath = @"C:\Users\sz03852\Pictures\1231.jpg",
            PhotoPath = @"C:\Users\sz03852\Pictures\1231.jpg"
        });
        this.SelectedPhoto = this.Photos.FirstOrDefault(r => r.Validated);
    }

    public PhotographSelectViewModel(INavigationService navigationService,
        FlowData flowData, ILogger<PhotographSelectViewModel> logger) : base(navigationService, flowData)
    {
        this.CanNextStep = false;
        this.Photos.Clear();
        foreach (var photo in flowData.Photos)
            this.Photos.Add(photo);
        this.SelectedPhoto = this.Photos.FirstOrDefault(r => r.Validated);
    }

    [ObservableProperty] private PhotoItem? selectedPhoto;

    partial void OnSelectedPhotoChanged(PhotoItem? value)
    {
        CanNextStep = value != null;
    }
}