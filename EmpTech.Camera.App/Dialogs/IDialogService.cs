using System.Threading.Tasks;
using Avalonia.Controls;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Enums;

namespace EmpTech.Camera.App.Dialogs;

public interface IDialogService
{
    Task<DialogResult> ShowDialogAsync<T>() where T : DialogModelBase;

    Task<DialogResult> ShowDialogAsync(DialogModelBase model);

    void SetOwner(Window window);

    /// <summary>
    /// 显示成功的消息，只有确认按钮
    /// </summary>
    /// <param name="message"></param>
    /// <param name="YesButtonText"></param>
    /// <returns></returns>
    Task ShowSuccessAsync(string message, string YesButtonText = "");

    /// <summary>
    /// 显示警告的消息，只有确认按钮
    /// </summary>
    /// <param name="message"></param>
    /// <param name="YesButtonText"></param>
    /// <returns></returns>
    Task ShowWaringAsync(string message, string YesButtonText = "");

    /// <summary>
    /// 显示错误的消息，只有确认按钮
    /// </summary>
    /// <param name="message"></param>
    /// <param name="YesButtonText"></param>
    /// <returns></returns>
    Task ShowErrorAsync(string message, string YesButtonText = "");

    Task<DialogResult> ShowConfirmAsync(string message, MessageDialogType type, string YesButtonText = "",
        string NoButtonText = "");

    Task<DialogResult> ShowRetryAsync(string message, MessageDialogType type, string YesButtonText = "",
        string NoButtonText = "");

    Task<DialogResult> ShowPhotoManualAysnc(string message);
}