using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class IdentitySelectViewModel : ViewModelBase
{
    public IdentitySelectViewModel()
    {
    }

    public IdentitySelectViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData)
        : base(navigationService, localizationService, audioService, flowData)
    {
    }

    [RelayCommand]
    private void ChangedIdentity(IdentityType identity)
    {
        this.FlowData!.IdentityType = identity;
        this.NavigationService!.NavigateTo<AuthTypeViewModel>();
    }

    [RelayCommand]
    private async Task AudioPlay()
    {
        await Task.Delay(1000);
        this.AudioService?.Play("请选择办理人类型");
    }
}