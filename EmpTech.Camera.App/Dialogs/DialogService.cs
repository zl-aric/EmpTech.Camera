using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Messaging;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Timer;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Dialogs
{
    public class DialogService(IServiceProvider rootProvider) : IDialogService
    {
        private Window _owner = null!;

        /// <summary>
        /// ViewModel → View 类型缓存，避免每次反射 Type.GetType
        /// </summary>
        private static readonly ConcurrentDictionary<Type, Type> ViewTypeCache = new();

        public void SetOwner(Window window)
        {
            _owner = window ?? throw new ArgumentNullException(nameof(window));
        }

        // ─────────────── 核心方法 ───────────────

        public async Task<DialogResult> ShowDialogAsync<T>() where T : DialogModelBase
        {
            var viewModel = rootProvider.GetRequiredService<T>();
            return await ShowWindowAsync(viewModel);
        }

        public async Task<DialogResult> ShowDialogAsync(DialogModelBase model)
        {
            return await ShowWindowAsync(model);
        }

        // ─────────────── 便捷方法 ───────────────

        public async Task ShowSuccessAsync(string message, string YesButtonText = "")
        {
            _ = await ShowConfirmAsync(message, MessageDialogType.Successful, YesButtonText);
        }

        public async Task ShowErrorAsync(string message, string YesButtonText = "")
        {
            _ = await ShowConfirmAsync(message, MessageDialogType.Warning, YesButtonText);
        }

        public async Task<DialogResult> ShowConfirmAsync(string message, MessageDialogType type,
            string YesButtonText = "", string NoButtonText = "",
            MessageDialogButtonType buttonType = MessageDialogButtonType.Yes)
        {
            var viewModel = rootProvider.GetRequiredService<MessageDialogModel>();
            viewModel.Message = message;
            viewModel.DialogType = type;
            viewModel.ButtonType = buttonType;
            if (!string.IsNullOrEmpty(YesButtonText))
                viewModel.YesButtonText = YesButtonText;
            if (!string.IsNullOrEmpty(NoButtonText))
                viewModel.NoButtonText = NoButtonText;

            return await ShowWindowAsync(viewModel);
        }

        public async Task<DialogResult> ShowRetryAsync(string message, MessageDialogType type,
            string YesButtonText = "", string NoButtonText = "")
        {
            var localService = rootProvider.GetRequiredService<ILocalizationService>();
            if (string.IsNullOrEmpty(YesButtonText))
                YesButtonText = localService.GetString("MessageDialog.RetryText");
            if (string.IsNullOrEmpty(NoButtonText))
                NoButtonText = localService.GetString("MessageDialog.SkipText");
            return await ShowConfirmAsync(message, type, YesButtonText, NoButtonText, MessageDialogButtonType.YesOrNo);
        }

        public async Task<DialogResult> ShowPhotoManualAsync(string message)
        {
            var viewModel = rootProvider.GetRequiredService<PhotoManualDialogModel>();
            viewModel.Message = message;
            return await ShowWindowAsync(viewModel);
        }

        // ─────────────── 非交互弹框（无按钮，调用者自行关闭） ───────────────

        public async Task<DialogModelBase> ShowNonInteractiveDialogAsync<T>() where T : DialogModelBase
        {
            var viewModel = rootProvider.GetRequiredService<T>();
            var window = CreateWindow(viewModel);

            // CloseAsync 调用时关闭窗口 + 恢复倒计时
            viewModel.CloseWindow = () => Dispatcher.UIThread.InvokeAsync(() =>
            {
                window.Close();
                WeakReferenceMessenger.Default.Send(new ResumeCountdownMessage());
            });

            WeakReferenceMessenger.Default.Send(new PauseCountdownMessage());

            // 非模态显示，调用者通过 CloseAsync 关闭
            window.Show(_owner);

            return viewModel;
        }

        // ─────────────── 私有辅助 ───────────────

        /// <summary>
        /// 核心：创建 Window、绑定 ViewModel、模态显示、返回结果
        /// </summary>
        private async Task<DialogResult> ShowWindowAsync(DialogModelBase viewModel)
        {
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");

            var window = CreateWindow(viewModel);

            // ViewModel 的 Ok/Cancel 触发时自动关闭窗口
            viewModel.CloseWindow = () => Dispatcher.UIThread.InvokeAsync(() => window.Close());

            // 倒计时暂停
            WeakReferenceMessenger.Default.Send(new PauseCountdownMessage());

            // 原生模态弹框
            await window.ShowDialog(_owner);

            // 恢复倒计时
            WeakReferenceMessenger.Default.Send(new ResumeCountdownMessage());

            if (viewModel is not IDialogResultProvider provider)
                return DialogResult.None;

            // 窗口被外部关闭（如 Alt+F4）时 Result 可能未完成，兜底返回 None
            if (!provider.Result.IsCompleted)
                return DialogResult.None;

            return await provider.Result;
        }

        /// <summary>
        /// 根据 ViewModel 类型通过命名约定创建对应的 Window，带缓存
        /// </summary>
        private static Window CreateWindow(DialogModelBase viewModel)
        {
            var vmType = viewModel.GetType();
            var viewType = ViewTypeCache.GetOrAdd(vmType, static vmT =>
            {
                var name = vmT.FullName!
                    .Replace("ViewModel", "View", StringComparison.Ordinal)
                    .Replace("DialogModel", "Dialog", StringComparison.Ordinal);
                return Type.GetType(name)
                       ?? throw new InvalidOperationException($"Dialog View not found for: {name}");
            });

            var window = (Window)Activator.CreateInstance(viewType)!;
            window.DataContext = viewModel;
            return window;
        }
    }
}