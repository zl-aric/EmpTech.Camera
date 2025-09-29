using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Dialogs.Views;
using EmpTech.Camera.App.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.App.Dialogs
{
    public class OverlayDialogService(IServiceProvider rootProvider) : IDialogService
    {
        private readonly IServiceProvider _rootProvider = rootProvider;
        private Window _owner = null!;

        public async Task<DialogResult> ShowDialogAsync<T>() where T : DialogModelBase
        {
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");

            var viewModel = _rootProvider.GetRequiredService<T>();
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

            if (viewModel is IDialogResultProvider resultProvider)
                return await resultProvider.Result;

            return DialogResult.None;
        }

        public async Task<DialogResult> ShowDialogAsync(DialogModelBase model)
        {
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");

            var viewModel = model;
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

            if (viewModel is IDialogResultProvider resultProvider)
            {
                return await resultProvider.Result;
            }

            return DialogResult.None;
        }


        public void SetOwner(Window window)
        {
            _owner = window ?? throw new ArgumentNullException(nameof(window));
        }

        public async Task ShowSuccessAsync(string message)
        {
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");

            var viewModel = _rootProvider.GetRequiredService<MessageDialogModel>();
            viewModel.Message = message;
            viewModel.DialogType = MessageDialogType.Successful;
            viewModel.ButtonType = MessageDialogButtonType.Yes;
            var control = (Control)Activator.CreateInstance(typeof(MessageDialog))!;
            control.DataContext = viewModel;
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
        }

        public async Task ShowWaringAsync(string message)
        {
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");

            var viewModel = _rootProvider.GetRequiredService<MessageDialogModel>();
            viewModel.Message = message;
            viewModel.DialogType = MessageDialogType.Warning;
            viewModel.ButtonType = MessageDialogButtonType.Yes;
            var control = (Control)Activator.CreateInstance(typeof(MessageDialog))!;
            control.DataContext = viewModel;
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
        }

        public async Task ShowErrorAsync(string message)
        {
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");

            var viewModel = _rootProvider.GetRequiredService<MessageDialogModel>();
            viewModel.Message = message;
            viewModel.DialogType = MessageDialogType.Error;
            viewModel.ButtonType = MessageDialogButtonType.Yes;
            var control = (Control)Activator.CreateInstance(typeof(MessageDialog))!;
            control.DataContext = viewModel;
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
        }

        public async Task<DialogResult> ShowConfirmAsync(string message, MessageDialogType type)
        {
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");

            var viewModel = _rootProvider.GetRequiredService<MessageDialogModel>();
            viewModel.Message = message;
            viewModel.DialogType = type;
            viewModel.ButtonType = MessageDialogButtonType.YesOrNo;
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
            return result;
        }

        public async Task<DialogResult> ShowPhotoManualAysnc(string message)
        {
            if (_owner == null)
                throw new InvalidOperationException("Owner window is not set.");

            var viewModel = _rootProvider.GetRequiredService<PhotoManualDialogModel>();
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
            return result;
        }
    }
}