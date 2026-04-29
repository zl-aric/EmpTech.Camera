using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.Messaging;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Dialogs.Views;
using EmpTech.Camera.App.Enums;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Timer;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Dialogs
{
    public class OverlayDialogService(IServiceProvider rootProvider) : IDialogService
    {
        private Window _owner = null!;

        public async Task<DialogResult> ShowDialogAsync<T>() where T : DialogModelBase
        {
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");

            var viewModel = rootProvider.GetRequiredService<T>();

            //倒计时暂停
            WeakReferenceMessenger.Default.Send(new PauseCountdownMessage());

            var name = typeof(T).FullName!
                .Replace("ViewModel", "View", StringComparison.Ordinal)
                .Replace("DialogModel", "Dialog", StringComparison.Ordinal);
            var type = Type.GetType(name);

            Control? control = null;
            if (type != null)
            {
                control = (Control)Activator.CreateInstance(type)!;
            }

            switch (control)
            {
                case null:
                    throw new InvalidOperationException("The Dialog cannot be generated");

                case Window window:
                    window.DataContext = viewModel;
                    await window.ShowDialog(_owner);
                    break;
                case UserControl userControl:
                {
                    userControl.DataContext = viewModel;
                    var overlay = _owner.FindControl<Grid>("Overlay");
                    var overlayContent = _owner.FindControl<ContentControl>("OverlayContent");

                    if (overlay == null || overlayContent == null)
                        throw new InvalidOperationException(
                            "Overlay or OverlayContent not found. Please ensure that the main window has added Overlay.");

                    overlayContent.Content = control;
                    overlay.IsVisible = true;

                    if (viewModel is IDialogResultProvider provider)
                        await provider.Result;

                    overlayContent.Content = null;
                    overlay.IsVisible = false;
                    break;
                }
            }

            if (viewModel is not IDialogResultProvider resultProvider) return DialogResult.None;

            WeakReferenceMessenger.Default.Send(new ResumeCountdownMessage());
            return await resultProvider.Result;
        }

        public async Task<DialogResult> ShowDialogAsync(DialogModelBase model)
        {
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");

            var viewModel = model;

            //倒计时暂停
            WeakReferenceMessenger.Default.Send(new PauseCountdownMessage());

            var name = viewModel.GetType().FullName!
                .Replace("ViewModel", "View", StringComparison.Ordinal)
                .Replace("DialogModel", "Dialog", StringComparison.Ordinal);

            var type = Type.GetType(name);

            Control? control = null;
            if (type != null)
            {
                control = (Control)Activator.CreateInstance(type)!;
            }


            switch (control)
            {
                case null:
                    throw new InvalidOperationException("The Dialog cannot be generated");

                case Window window:
                    window.DataContext = viewModel;
                    await window.ShowDialog(_owner);
                    break;

                case UserControl userControl:
                {
                    Console.WriteLine("Control is UserControl, showing in overlay");
                    userControl.DataContext = viewModel;
                    var overlay = _owner.FindControl<Grid>("Overlay");
                    var overlayContent = _owner.FindControl<ContentControl>("OverlayContent");

                    if (overlay == null || overlayContent == null)
                        throw new InvalidOperationException(
                            "Overlay or OverlayContent not found. Please ensure that the main window has added Overlay.");

                    overlayContent.Content = control;
                    overlay.IsVisible = true;

                    if (viewModel is IDialogResultProvider provider)
                        await provider.Result;

                    overlayContent.Content = null;
                    overlay.IsVisible = false;
                    break;
                }
            }

            if (viewModel is not IDialogResultProvider resultProvider) return DialogResult.None;
            WeakReferenceMessenger.Default.Send(new ResumeCountdownMessage());
            return await resultProvider.Result;
        }


        public void SetOwner(Window window)
        {
            _owner = window ?? throw new ArgumentNullException(nameof(window));
        }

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
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");

            return await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(async () =>
            {
                var viewModel = rootProvider.GetRequiredService<MessageDialogModel>();
                viewModel.Message = message;
                viewModel.DialogType = type;
                viewModel.ButtonType = buttonType;

                WeakReferenceMessenger.Default.Send(new PauseCountdownMessage());

                if (!string.IsNullOrEmpty(YesButtonText))
                    viewModel.YesButtonText = YesButtonText;
                if (!string.IsNullOrEmpty(NoButtonText))
                    viewModel.NoButtonText = NoButtonText;

                var control = (Control)Activator.CreateInstance(typeof(MessageDialog))!;
                control.DataContext = viewModel;

                var overlay = _owner.FindControl<Grid>("Overlay");
                var overlayContent = _owner.FindControl<ContentControl>("OverlayContent");

                if (overlay == null || overlayContent == null)
                    throw new InvalidOperationException(
                        "Overlay or OverlayContent not found. Please ensure that the main window has added Overlay.");

                overlayContent.Content = control;
                overlay.IsVisible = true;

                var result = DialogResult.None;
                if (viewModel is IDialogResultProvider provider)
                    result = await provider.Result;

                overlayContent.Content = null;
                overlay.IsVisible = false;
                WeakReferenceMessenger.Default.Send(new ResumeCountdownMessage());
                return result;
            });
        }

        public async Task<DialogResult> ShowRetryAsync(string message, MessageDialogType type,
            string YesButtonText = "",
            string NoButtonText = "")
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
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");
            return await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(async () =>
            {
                //倒计时暂停
                WeakReferenceMessenger.Default.Send(new PauseCountdownMessage());

                var viewModel = rootProvider.GetRequiredService<PhotoManualDialogModel>();
                viewModel.Message = message;
                var control = (Control)Activator.CreateInstance(typeof(PhotoManualDialog))!;
                control.DataContext = viewModel;
                var overlay = _owner.FindControl<Grid>("Overlay");
                var overlayContent = _owner.FindControl<ContentControl>("OverlayContent");

                if (overlay == null || overlayContent == null)
                    throw new InvalidOperationException(
                        "Overlay or OverlayContent not found. Please ensure that the main window has added Overlay.");

                overlayContent.Content = control;
                overlay.IsVisible = true;

                var result = DialogResult.None;
                if (viewModel is IDialogResultProvider provider)
                    result = await provider.Result;

                overlayContent.Content = null;
                overlay.IsVisible = false;
                WeakReferenceMessenger.Default.Send(new ResumeCountdownMessage());
                return result;
            });
        }

        public async Task<DialogModelBase> ShowNonInteractiveDialogAsync<T>() where T : DialogModelBase
        {
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");

            return await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                //倒计时暂停
                WeakReferenceMessenger.Default.Send(new PauseCountdownMessage());
                var viewModel = rootProvider.GetRequiredService<T>();
                var name = typeof(T).FullName!
                    .Replace("ViewModel", "View", StringComparison.Ordinal)
                    .Replace("DialogModel", "Dialog", StringComparison.Ordinal);
                var type = Type.GetType(name);
                var control = (Control)Activator.CreateInstance(type)!;
                control.DataContext = viewModel;
                var overlay = _owner.FindControl<Grid>("Overlay");
                var overlayContent = _owner.FindControl<ContentControl>("OverlayContent");
                if (overlay == null || overlayContent == null)
                    throw new InvalidOperationException(
                        "Overlay or OverlayContent not found. Please ensure that the main window has added Overlay.");
                overlayContent.Content = control;
                overlay.IsVisible = true;

                // 订阅对话框关闭事件
                if (viewModel is IDialogResultProvider provider)
                {
                    _ = provider.Result.ContinueWith(task =>
                    {
                        Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                        {
                            overlayContent.Content = null;
                            overlay.IsVisible = false;
                            WeakReferenceMessenger.Default.Send(new ResumeCountdownMessage());
                            // 通知 CloseAsync 可以返回，确保 UI 清理在后续导航前完成
                            if (viewModel is DialogModelBase db)
                                db.NotifyUICleanupCompleted();
                        });
                    });
                }

                // 返回viewModel实例，调用者可以通过viewModel.Close()来关闭对话框
                return viewModel;
            });
        }
    }
}