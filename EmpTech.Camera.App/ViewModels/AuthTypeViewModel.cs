﻿using System;
 using System.Threading.Tasks;
 using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class AuthTypeViewModel : ViewModelBase
{
    public AuthTypeViewModel()
    {
    }

    public AuthTypeViewModel(INavigationService navigationService, ILanguageService languageService, FlowData flowData) : base(navigationService,
        languageService, flowData)
    {
    }

    protected override void OnBeforeNextStep(Type viewModelType)
    {
        this.FlowData!.AuthType = viewModelType switch
        {
            not null when viewModelType == typeof(AuthByScanIdCardViewModel) => AuthType.AuthByScanIdCard,
            not null when viewModelType == typeof(AuthByInputIdCardViewModel) => AuthType.AuthByInputIdCard,
            _ => AuthType.None
        };
    }
}