using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class DialogModelBase : ObservableObject, IDialogResultProvider
{
    private readonly TaskCompletionSource<DialogResult> _tcs = new();

    public Task<DialogResult> Result => _tcs.Task;

    /// <summary>
    /// 由 OverlayDialogService 注入，调用后关闭 Window
    /// </summary>
    internal Action? CloseWindow { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OkCommand))]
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
        _tcs.TrySetResult(DialogResult.Yes);
        CloseWindow?.Invoke();
    }

    [RelayCommand]
    public void Cancel()
    {
        OnCancel();
        _tcs.TrySetResult(DialogResult.No);
        CloseWindow?.Invoke();
    }

    /// <summary>
    /// 以 DialogResult.None 关闭对话框（用于非交互式弹框）
    /// </summary>
    public Task CloseAsync()
    {
        _tcs.TrySetResult(DialogResult.None);
        CloseWindow?.Invoke();
        return Task.CompletedTask;
    }
}