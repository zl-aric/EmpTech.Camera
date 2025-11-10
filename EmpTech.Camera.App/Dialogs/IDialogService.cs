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
    /// 显示错误的消息，只有确认按钮
    /// </summary>
    /// <param name="message"></param>
    /// <param name="YesButtonText"></param>
    /// <returns></returns>
    Task ShowErrorAsync(string message, string YesButtonText = "");

    Task<DialogResult> ShowConfirmAsync(string message, MessageDialogType type, string YesButtonText = "",
        string NoButtonText = "", MessageDialogButtonType buttonType = MessageDialogButtonType.Yes);

    Task<DialogResult> ShowRetryAsync(string message, MessageDialogType type, string YesButtonText = "",
        string NoButtonText = "");

    Task<DialogResult> ShowPhotoManualAsync(string message);

    /// <summary>
    /// 显示无交互按钮的对话框
    /// </summary>
    /// <returns>返回对话框模型实例，可用于关闭对话框</returns>
    Task<DialogModelBase> ShowNonInteractiveDialogAsync<T>() where T : DialogModelBase;
}