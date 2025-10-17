using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Localization;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class MessageDialogModel : DialogModelBase
{
    public MessageDialogModel()
    {
    }

    public MessageDialogModel(ILocalizationService localizationService)
    {
        this.NoButtonText = localizationService.GetString("MessageDialog.NoText");
        this.YesButtonText= localizationService.GetString("MessageDialog.YesText");
    }

    [ObservableProperty] private MessageDialogType _dialogType = MessageDialogType.Warning;

    [ObservableProperty] private string _message = "人检未通过，请取下项链，  但是申请人没戴项链";

    [ObservableProperty] private MessageDialogButtonType _buttonType = MessageDialogButtonType.YesOrNo;

    [ObservableProperty] private string _noButtonText = "取消";
    [ObservableProperty] private string _yesButtonText = "确认";

    public bool ShowNoButton => ButtonType != MessageDialogButtonType.Yes;
    public bool ShowYesButton => ButtonType != MessageDialogButtonType.No;
}