﻿using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Services.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels;

public partial class BusinessTypeSelectViewModel : ViewModelBase
{
    public BusinessTypeSelectViewModel()
    {
    }

    public BusinessTypeSelectViewModel(INavigationService navigationService, ILanguageService languageService, FlowData flowData) : base(
        navigationService, languageService, flowData)
    {
    }

    [RelayCommand]
    private void GoToNotification(BusinessType type)
    {
        this.FlowData!.BusinessType = type;
        CanNextStep = true;
        this.NavigationService!.NavigateTo(typeof(NotificationViewModel));
    }
}