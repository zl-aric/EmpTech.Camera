using CommunityToolkit.Mvvm.ComponentModel;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class AdminConfirmDialogModel : DialogModelBase
{
    public AdminConfirmDialogModel()
    {
        CanOk = false;
    }

    [ObservableProperty] private bool? isValid;

    partial void OnIsValidChanged(bool? value)
    {
        if (value.HasValue && value.Value)
            CanOk = true;
        else
            CanOk = false;
    }
}