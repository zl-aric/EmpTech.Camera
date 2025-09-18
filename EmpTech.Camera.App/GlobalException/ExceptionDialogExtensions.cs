using System.Threading.Tasks;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.GlobalException;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.GlobalException
{
    public static class ExceptionDialogExtensions
    {
        /// <summary>
        /// 注册异常对话框服务
        /// </summary>
        /// <param name="services">服务集合</param>
        public static void AddExceptionDialog(this IServiceCollection services)
        {
            services.AddTransient<ExceptionDialogModel>();
        }
    }
}