using System.Threading.Tasks;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.GlobalException
{
    /// <summary>
    /// 异常对话框助手类
    /// </summary>
    public static class ExceptionDialogHelper
    {
        /// <summary>
        /// 在UI线程中显示异常对话框
        /// </summary>
        public static async Task<DialogResult> ShowExceptionDialogAsync(
            string errorCode,
            string message,
            string details,
            string solution)
        {
            if (App.Services == null)
            {
                return DialogResult.None;
            }

            var dialogModel = App.Services.GetService(typeof(ExceptionDialogModel)) as ExceptionDialogModel;
            if (dialogModel == null)
            {
                return DialogResult.None;
            }

            dialogModel.SetExceptionInfo(errorCode, message, details, solution);
            var dialogService = App.Services.GetRequiredService<IDialogService>();
            var result = await dialogService.ShowDialogAsync(dialogModel);
            return result;
        }
    }
}