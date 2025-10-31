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

    [ObservableProperty] private string _message = "本机凭条打印功能暂不可用,您可以领取电子凭条,继续办理业务;如需纸质凭证，请联系工作人员处理";

    [ObservableProperty] private MessageDialogButtonType _buttonType = MessageDialogButtonType.YesOrNo;

    [ObservableProperty] private string _noButtonText = "取消";
    [ObservableProperty] private string _yesButtonText = "确认";

    public bool ShowNoButton => ButtonType != MessageDialogButtonType.Yes;
    public bool ShowYesButton => ButtonType != MessageDialogButtonType.No;
}