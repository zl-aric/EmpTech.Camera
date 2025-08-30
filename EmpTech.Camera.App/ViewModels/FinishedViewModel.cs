﻿using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Services.Localization;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class FinishedViewModel : ViewModelBase
{
    public FinishedViewModel()
    {
    }

    public FinishedViewModel(INavigationService navigationService, ILanguageService languageService, FlowData flowData) : base(navigationService,
        languageService, flowData)
    {
        
    }
}