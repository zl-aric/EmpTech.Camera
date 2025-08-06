// CommandExtensions.cs

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Serilog;

namespace EmpTech.Camera.App.Trace;

public static class CommandExtensions
{
    private static readonly ActivitySource ActivitySource = new("Camera.Commands");

    // 同步命令的追踪扩展（支持 ICommand 和 IRelayCommand）
    public static ICommand WithTracing(this ICommand command)
    {
        return new TracedCommandWrapper(command);
    }

    // 泛型同步命令的追踪扩展（支持 IRelayCommand<T>）
    public static IRelayCommand<T> WithTracing<T>(this IRelayCommand<T> command)
    {
        return new TracedRelayCommandWrapper<T>(command);
    }

    // 异步命令的追踪扩展（支持 IAsyncRelayCommand）
    public static IAsyncRelayCommand WithAsyncTracing(this IAsyncRelayCommand command)
    {
        return new TracedAsyncRelayCommandWrapper(command);
    }

    // 泛型异步命令的追踪扩展（支持 IAsyncRelayCommand<T>）
    public static IAsyncRelayCommand<T> WithAsyncTracing<T>(this IAsyncRelayCommand<T> command)
    {
        return new TracedAsyncRelayCommandWrapper<T>(command);
    }

    // 同步命令的包装器（非泛型）
    private sealed class TracedCommandWrapper : ICommand
    {
        private readonly ICommand _innerCommand;

        public TracedCommandWrapper(ICommand innerCommand) => _innerCommand = innerCommand;

        public bool CanExecute(object? parameter) => _innerCommand.CanExecute(parameter);

        public void Execute(object? parameter)
        {
            var parentContext = Activity.Current?.Context ?? default;
            using var activity = StartActivity(_innerCommand.GetType().Name, parameter);
            try
            {
                Log.Logger.Information("{CommandName} execution started", _innerCommand.GetType().Name);
                _innerCommand.Execute(parameter);
                activity?.SetStatus(ActivityStatusCode.Ok);
                Log.Logger.Information("{CommandName} execution completed", _innerCommand.GetType().Name);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                Log.Logger.Error(ex, "{CommandName} execution failed", _innerCommand.GetType().Name);
                throw;
            }
        }

        public event EventHandler? CanExecuteChanged
        {
            add => _innerCommand.CanExecuteChanged += value;
            remove => _innerCommand.CanExecuteChanged -= value;
        }
    }

    // 同步命令的包装器（泛型）
    private sealed class TracedRelayCommandWrapper<T> : IRelayCommand<T>
    {
        private readonly IRelayCommand<T> _innerCommand;

        public TracedRelayCommandWrapper(IRelayCommand<T> innerCommand) => _innerCommand = innerCommand;

        public bool CanExecute(T? parameter) => _innerCommand.CanExecute(parameter);

        public void Execute(T? parameter)
        {
            using var activity = StartActivity(_innerCommand.GetType().Name, parameter);
            try
            {
                Log.Logger.Information("{CommandName} execution started", _innerCommand.GetType().Name);
                _innerCommand.Execute(parameter);
                activity?.SetStatus(ActivityStatusCode.Ok);
                Log.Logger.Information("{CommandName} execution completed", _innerCommand.GetType().Name);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                Log.Logger.Error(ex, "{CommandName} execution failed", _innerCommand.GetType().Name);
                throw;
            }
        }

        // 显式实现非泛型接口
        bool ICommand.CanExecute(object? parameter) => CanExecute((T?)parameter);

        void ICommand.Execute(object? parameter) => Execute((T?)parameter);

        public void NotifyCanExecuteChanged()
        {
            _innerCommand.NotifyCanExecuteChanged();
        }

        public event EventHandler? CanExecuteChanged
        {
            add => _innerCommand.CanExecuteChanged += value;
            remove => _innerCommand.CanExecuteChanged -= value;
        }
    }

    // 异步命令的包装器（非泛型）
    private sealed class TracedAsyncRelayCommandWrapper : IAsyncRelayCommand
    {
        private readonly IAsyncRelayCommand _innerCommand;

        public event PropertyChangedEventHandler? PropertyChanged;

        public Task? ExecutionTask => _innerCommand.ExecutionTask;

        public bool CanBeCanceled => _innerCommand.CanBeCanceled;

        public bool IsCancellationRequested => _innerCommand.IsCancellationRequested;

        public bool IsRunning => _innerCommand.IsRunning;

        public TracedAsyncRelayCommandWrapper(IAsyncRelayCommand innerCommand) => _innerCommand = innerCommand;

        public bool CanExecute(object? parameter) => _innerCommand.CanExecute(parameter);

        public void Execute(object? parameter)
        {
            using var activity = StartActivity(_innerCommand.GetType().Name, parameter);
            try
            {
                Log.Logger.Information("{CommandName}  execution started", _innerCommand.GetType().Name);
                _innerCommand.Execute(parameter);
                activity?.SetStatus(ActivityStatusCode.Ok);
                Log.Logger.Information("{CommandName}  execution completed", _innerCommand.GetType().Name);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                Log.Logger.Error(ex, "{CommandName}  execution failed", _innerCommand.GetType().Name);
                throw;
            }
        }

        public Task ExecuteAsync(object? parameter)
        {
            using var activity = StartActivity(_innerCommand.GetType().Name, parameter);
            try
            {
                Log.Logger.Information("{CommandName} async execution started", _innerCommand.GetType().Name);
                return _innerCommand.ExecuteAsync(parameter);
            }
            finally
            {
                activity?.SetStatus(ActivityStatusCode.Ok);
                Log.Logger.Information("{CommandName} async execution completed", _innerCommand.GetType().Name);
            }
        }

        public void Cancel()
        {
            _innerCommand.Cancel();
        }

        public void NotifyCanExecuteChanged()
        {
            _innerCommand.NotifyCanExecuteChanged();
        }

        public event EventHandler? CanExecuteChanged
        {
            add => _innerCommand.CanExecuteChanged += value;
            remove => _innerCommand.CanExecuteChanged -= value;
        }
    }

    // 异步命令的包装器（泛型）
    private sealed class TracedAsyncRelayCommandWrapper<T> : IAsyncRelayCommand<T>
    {
        private readonly IAsyncRelayCommand<T> _innerCommand;

        public event PropertyChangedEventHandler? PropertyChanged;

        public Task? ExecutionTask => _innerCommand.ExecutionTask;

        public bool CanBeCanceled => _innerCommand.CanBeCanceled;

        public bool IsCancellationRequested => _innerCommand.IsCancellationRequested;

        public bool IsRunning => _innerCommand.IsRunning;

        public TracedAsyncRelayCommandWrapper(IAsyncRelayCommand<T> innerCommand) => _innerCommand = innerCommand;

        public bool CanExecute(T? parameter) => _innerCommand.CanExecute(parameter);

        public void Execute(T? parameter)
        {
            using var activity = StartActivity(_innerCommand.GetType().Name, parameter);
            try
            {
                Log.Logger.Information("{CommandName}  execution started", _innerCommand.GetType().Name);
                _innerCommand.Execute(parameter);
                activity?.SetStatus(ActivityStatusCode.Ok);
                Log.Logger.Information("{CommandName}  execution completed", _innerCommand.GetType().Name);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                Log.Logger.Error(ex, "{CommandName} async execution failed", _innerCommand.GetType().Name);
                throw;
            }
        }

        // 显式实现非泛型接口
        bool ICommand.CanExecute(object? parameter) => CanExecute((T?)parameter);

        void ICommand.Execute(object? parameter)
        {
            using var activity = StartActivity(_innerCommand.GetType().Name, parameter);
            try
            {
                Log.Logger.Information("{CommandName}  execution started", _innerCommand.GetType().Name);
                _innerCommand.Execute(parameter);
                activity?.SetStatus(ActivityStatusCode.Ok);
                Log.Logger.Information("{CommandName}  execution completed", _innerCommand.GetType().Name);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                Log.Logger.Error(ex, "{CommandName} async execution failed", _innerCommand.GetType().Name);
                throw;
            }
        }

        public Task ExecuteAsync(T? parameter)
        {
            using var activity = StartActivity(_innerCommand.GetType().Name, parameter);
            try
            {
                Log.Logger.Information("{CommandName} async execution started", _innerCommand.GetType().Name);
                return _innerCommand.ExecuteAsync(parameter);
            }
            finally
            {
                activity?.SetStatus(ActivityStatusCode.Ok);
                Log.Logger.Information("{CommandName} async execution completed", _innerCommand.GetType().Name);
            }
        }

        public Task ExecuteAsync(object? parameter)
        {
            using var activity = StartActivity(_innerCommand.GetType().Name, parameter);
            try
            {
                Log.Logger.Information("{CommandName} async execution started", _innerCommand.GetType().Name);
                return _innerCommand.ExecuteAsync(parameter);
            }
            finally
            {
                activity?.SetStatus(ActivityStatusCode.Ok);
                Log.Logger.Information("{CommandName} async execution completed", _innerCommand.GetType().Name);
            }
        }

        public void Cancel() => _innerCommand.Cancel();

        public void NotifyCanExecuteChanged() => _innerCommand.NotifyCanExecuteChanged();

        public event EventHandler? CanExecuteChanged
        {
            add => _innerCommand.CanExecuteChanged += value;
            remove => _innerCommand.CanExecuteChanged -= value;
        }
    }

    // 创建 Activity 的辅助方法
    private static Activity? StartActivity(string commandName, object? parameter)
    {
        var parentContext = Activity.Current?.Context ?? default;
        return ActivitySource.StartActivity(
            $"Command.Execute.{commandName}",
            ActivityKind.Internal,
            parentContext,
            [new KeyValuePair<string, object?>("messaging.parameter", parameter?.ToString())]
        );
    }
}