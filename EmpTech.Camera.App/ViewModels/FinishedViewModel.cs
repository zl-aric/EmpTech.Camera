using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class FinishedViewModel : ViewModelBase
{
    public FinishedViewModel()
    {
    }

    public FinishedViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IAudioService audioService,
        FlowData flowData) :
        base(navigationService, localizationService, audioService, flowData)
    {
    }
}