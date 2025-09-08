using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.GlobalException;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.WorkFlow;

namespace EmpTech.Camera.App.ViewModels
{
    /// <summary>
    /// 异常通知视图模型
    /// </summary>
    public partial class ExceptionNotifyViewModel : ViewModelBase
    {
        private string _errorCode = string.Empty;
        private string _details = string.Empty;
        private ExceptionNotifyType _notifyType;

        public ExceptionNotifyViewModel()
        {
        }

        public ExceptionNotifyViewModel(
            INavigationService navigationService,
            ILocalizationService localizationService,
            IAudioService audioService,
            FlowData flowData)
            : base(navigationService, localizationService, audioService, flowData)
        {
        }

        /// <summary>
        /// 错误消息
        /// </summary>
        [ObservableProperty]
        private string _message = string.Empty;

        /// <summary>
        /// 解决方案
        /// </summary>
        [ObservableProperty]
        private string _solution = string.Empty;

        /// <summary>
        /// 错误码
        /// </summary>
        public string ErrorCode => _errorCode;

        /// <summary>
        /// 详细信息
        /// </summary>
        public string Details => _details;

        /// <summary>
        /// 通知类型
        /// </summary>
        public ExceptionNotifyType NotifyType => _notifyType;

        /// <summary>
        /// 是否显示详细信息
        /// </summary>
        [ObservableProperty]
        private bool _showDetails = false;

        /// <summary>
        /// 设置异常信息
        /// </summary>
        /// <param name="message">错误消息</param>
        /// <param name="errorCode">错误码</param>
        /// <param name="solution">解决方案</param>
        /// <param name="details">详细信息</param>
        /// <param name="notifyType">通知类型</param>
        public void SetExceptionInfo(
            string message,
            string errorCode,
            string solution,
            string details,
            ExceptionNotifyType notifyType)
        {
            Message = message;
            _errorCode = errorCode;
            Solution = solution;
            _details = details;
            _notifyType = notifyType;
            
            OnPropertyChanged(nameof(ErrorCode));
            OnPropertyChanged(nameof(Details));
            OnPropertyChanged(nameof(NotifyType));
        }

        /// <summary>
        /// 返回首页命令
        /// </summary>
        [RelayCommand]
        private void GoHome()
        {
            NavigationService?.NavigateTo<MainViewModel>();
        }

        /// <summary>
        /// 重试命令
        /// </summary>
        [RelayCommand]
        private void Retry()
        {
            NavigationService?.GoBack();
        }

        /// <summary>
        /// 联系管理员命令
        /// </summary>
        [RelayCommand]
        private void ContactAdmin()
        {
            // 这里可以实现联系管理员的逻辑
        }

        /// <summary>
        /// 切换详细信息显示状态
        /// </summary>
        [RelayCommand]
        private void ToggleDetails()
        {
            ShowDetails = !ShowDetails;
        }
    }
}