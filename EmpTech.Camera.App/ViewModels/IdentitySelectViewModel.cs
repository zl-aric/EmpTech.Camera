﻿using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Services.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class IdentitySelectViewModel : ViewModelBase
{
    public IdentitySelectViewModel()
    {
    }

    public IdentitySelectViewModel(INavigationService navigationService, ILanguageService languageService, FlowData flowData) : base(navigationService,
        languageService, flowData)
    {
    }

    [RelayCommand]
    private void ChangedIdentity(IdentityType identity)
    {
        this.FlowData!.IdentityType = identity;
        this.NavigationService!.NavigateTo<AuthTypeViewModel>();
    }
}