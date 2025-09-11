using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class DialogModelBase : ObservableObject, IDialogResultProvider
{
    private readonly TaskCompletionSource<DialogResult> _tcs = new();

    public Task<DialogResult> Result => _tcs.Task;

    // 可选的子类回调
    public Action? OnOkAction { get; set; }
    public Action? OnCancelAction { get; set; }

    [RelayCommand]
    public void Ok()
    {
        OnOkAction?.Invoke();
        _tcs.SetResult(DialogResult.Ok);
    }

    [RelayCommand]
    public void Cancel()
    {
        OnCancelAction?.Invoke();
        _tcs.SetResult(DialogResult.Cancel);
    }
}