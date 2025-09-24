using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class DialogModelBase : ObservableObject, IDialogResultProvider
{
    private readonly TaskCompletionSource<DialogResult> _tcs = new();

    public Task<DialogResult> Result => _tcs.Task;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(OkCommand))]
    private bool canOk = true;
    
    // 可被子类覆盖
    protected virtual void OnOk()
    {
    }

    protected virtual void OnCancel()
    {
    }

    [RelayCommand(CanExecute = nameof(CanOk))]
    public void Ok()
    {
        OnOk();
        _tcs.SetResult(DialogResult.Ok);
    }

    [RelayCommand]
    public void Cancel()
    {
        OnCancel();
        _tcs.SetResult(DialogResult.Cancel);
    }
}