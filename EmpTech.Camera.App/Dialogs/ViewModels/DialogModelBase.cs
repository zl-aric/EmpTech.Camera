using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace EmpTech.Camera.App.Dialogs.ViewModels;

public partial class DialogModelBase : ObservableObject, IDialogResultProvider
{
    private readonly TaskCompletionSource<DialogResult> _tcs = new();
    private readonly TaskCompletionSource<object?> _uiCleanupTcs = new();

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
        _tcs.SetResult(DialogResult.Yes);
    }

    [RelayCommand]
    public void Cancel()
    {
        OnCancel();
        _tcs.SetResult(DialogResult.No);
    }

    /// <summary>
    /// 关闭对话框并等待 UI 清理完成
    /// </summary>
    public async Task CloseAsync()
    {
        _tcs.SetResult(DialogResult.None);
        // 等待 OverlayDialogService 完成 UI 清理（隐藏 overlay），超时 2 秒自动放行
        await Task.WhenAny(_uiCleanupTcs.Task, Task.Delay(2000));
    }

    /// <summary>
    /// 由 OverlayDialogService 在 UI 清理完成后调用
    /// </summary>
    internal void NotifyUICleanupCompleted()
    {
        _uiCleanupTcs.TrySetResult(null);
    }
}