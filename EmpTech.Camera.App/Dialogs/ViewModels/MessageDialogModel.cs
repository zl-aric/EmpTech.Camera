using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Enums;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class MessageDialogModel : DialogModelBase
{
    [ObservableProperty] private MessageDialogType _dialogType = MessageDialogType.Warning;

    [ObservableProperty] private string _message = "人检未通过，请取下项链，  但是申请人没戴项链";

    [ObservableProperty] private MessageDialogButtonType _buttonType = MessageDialogButtonType.YesOrNo;

    public bool ShowNoButton => ButtonType != MessageDialogButtonType.Yes;
    public bool ShowYesButton => ButtonType != MessageDialogButtonType.No;
}