using EmpTech.Camera.App.Localization;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class LangChangedDialogModel : DialogModelBase
{
    private readonly ILocalizationService _languageService;

    // 弹窗打开时的初始语言
    private string _initialLanguageKey = "";

    public LangChangedDialogModel()
    {
    }

    public LangChangedDialogModel(ILocalizationService languageService)
    {
        _languageService = languageService;
        _initialLanguageKey = _languageService.CurrentCulture.Name;

        OnCancelAction = () =>
        {
            // 回退到初始语言
            _languageService.ChangeLanguage(_initialLanguageKey);
        };
    }
}