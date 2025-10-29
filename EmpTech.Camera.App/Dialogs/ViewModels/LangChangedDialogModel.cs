using EmpTech.Camera.App.Localization;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class LangChangedDialogModel : DialogModelBase
{
    private readonly ILocalizationService _languageService;

    public LangChangedDialogModel()
    {
    }
}