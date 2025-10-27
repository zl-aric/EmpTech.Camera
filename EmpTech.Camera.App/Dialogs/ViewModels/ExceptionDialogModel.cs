using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class ExceptionDialogModel : DialogModelBase
{
    [ObservableProperty] private string _errorCode = string.Empty;

    [ObservableProperty] private string _message = string.Empty;

    [ObservableProperty] private string _details = string.Empty;

    [ObservableProperty] private string _solution = string.Empty;

    [ObservableProperty] private bool _showDetails = false;

    public void SetExceptionInfo(
        string errorCode,
        string message,
        string details,
        string solution)
    {
        ErrorCode = errorCode;
        Message = message;
        Details = details;
        Solution = solution;
    }

    [RelayCommand]
    public void ToggleDetails()
    {
        EmpTechUnity.RunOnUIThread(() => { ShowDetails = !ShowDetails; });
    }
}