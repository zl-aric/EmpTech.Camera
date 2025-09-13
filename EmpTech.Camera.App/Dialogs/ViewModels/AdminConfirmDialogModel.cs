using CommunityToolkit.Mvvm.ComponentModel;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class AdminConfirmDialogModel : DialogModelBase
{
    [ObservableProperty] private bool? isValid;
}