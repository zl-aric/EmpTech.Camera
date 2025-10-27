using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.Utils;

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
        EmpTechUnity.RunOnUIThread(() =>
        {
            if (value.HasValue && value.Value)
                CanOk = true;
            else
                CanOk = false;
        });
    }
}