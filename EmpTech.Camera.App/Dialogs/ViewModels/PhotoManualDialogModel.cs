using CommunityToolkit.Mvvm.ComponentModel;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class PhotoManualDialogModel : DialogModelBase
{
    [ObservableProperty] private string _message = "人检未通过，请取下项链，  但是申请人没戴项链";
}