// CommandExtensions.cs
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Input;

public static class CommandExtensions
{
    private static readonly ActivitySource ActivitySource = new("Camera.Commands");

    public static ICommand WithTracing(this ICommand command)
    {
        return new TracedCommandWrapper(command);
    }

    private sealed class TracedCommandWrapper : ICommand
    {
        private readonly ICommand _innerCommand;

        public TracedCommandWrapper(ICommand innerCommand)
        {
            _innerCommand = innerCommand;
        }

        public bool CanExecute(object? parameter) => _innerCommand.CanExecute(parameter);

        public void Execute(object? parameter)
        {
            var parentContext = Activity.Current?.Context ?? default;
            using var activity = ActivitySource.StartActivity($"Command.Execute.{_innerCommand.GetType().Name}", ActivityKind.Internal, parentContext,
                 [
                    new KeyValuePair<string, object?>("messaging.parameter", parameter?.ToString())
                ]);

            try
            {
                _innerCommand.Execute(parameter);
                activity?.SetStatus(ActivityStatusCode.Ok); // 标记成功状态
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message); // 标记错误状态
                activity?.AddException(ex); // 记录异常详情
                throw; // 重新抛出以保持原始行为
            }
        }

        public event EventHandler? CanExecuteChanged
        {
            add => _innerCommand.CanExecuteChanged += value;
            remove => _innerCommand.CanExecuteChanged -= value;
        }
    }
}