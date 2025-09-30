using CommunityToolkit.Mvvm.Messaging;
using Serilog;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace EmpTech.Camera.App.Trace
{
    /// <summary>
    /// 带 OpenTelemetry 追踪的消息总线装饰器
    /// </summary>
    public sealed class MessengerExtensions(IMessenger innerMessenger) : IMessenger
    {
        private static readonly ActivitySource ActivitySource = new("Camera.Messenger");
        private readonly IMessenger _innerMessenger = innerMessenger;

        /// <summary>
        /// Gets the default <see cref="MessengerExtensions"/> instance.
        /// </summary>
        public static MessengerExtensions Default { get; } = new(WeakReferenceMessenger.Default);

        public void Cleanup()
        {
            _innerMessenger.Cleanup();
        }

        public bool IsRegistered<TMessage, TToken>(object recipient, TToken token)
            where TMessage : class
            where TToken : IEquatable<TToken>
        {
            return _innerMessenger.IsRegistered<TMessage, TToken>(recipient, token);
        }

        public void Register<TRecipient, TMessage, TToken>(TRecipient recipient, TToken token, MessageHandler<TRecipient, TMessage> handler)
            where TRecipient : class
            where TMessage : class
            where TToken : IEquatable<TToken>
        {
            MessageHandler<TRecipient, TMessage> tracedHandler = (r, m) =>
            {
                var parentContext = Activity.Current?.Context ?? default;
                using var activity = ActivitySource.StartActivity($"Messaging.Handle.{typeof(TMessage).Name}", ActivityKind.Consumer, parentContext,
                     [
                        new KeyValuePair<string, object?>("messaging.message_type", typeof(TMessage).FullName),
                        new KeyValuePair<string, object?>("messaging.recipient", typeof(TRecipient).FullName),
                        new KeyValuePair<string, object?>("messaging.token", token?.ToString())
                    ]);

                try
                {
                    Log.Logger.Information("{Message} has been received and processing has begun.", typeof(TMessage).Name);
                    handler(r, m);
                    activity?.SetStatus(ActivityStatusCode.Ok);
                    Log.Logger.Information("{Message} has been processed", typeof(TMessage).Name);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    activity?.AddException(ex);
                    Log.Logger.Error(ex, "{Message} processing exception", typeof(TMessage).Name);
                    throw;
                }
            };

            _innerMessenger.Register(recipient, token, tracedHandler);
        }

        public void Reset()
        {
            _innerMessenger.Reset();
        }

        public TMessage Send<TMessage, TToken>(TMessage message, TToken token)
            where TMessage : class
            where TToken : IEquatable<TToken>
        {
            var parentContext = Activity.Current?.Context ?? default;
            using var activity = ActivitySource.StartActivity($"Messaging.Send.{typeof(TMessage).Name}", ActivityKind.Producer, parentContext,
                [
                   new KeyValuePair<string, object?>("messaging.message_type", typeof(TMessage).FullName),
                   new KeyValuePair<string, object?>("messaging.token", token?.ToString())
                ]);

            try
            {
                Log.Logger.Information("{Message} has been sent and is awaiting consumption.", typeof(TMessage).Name);
                var result = _innerMessenger.Send(message, token);
                activity?.SetStatus(ActivityStatusCode.Ok);
                Log.Logger.Information("{Message} has been consumed", typeof(TMessage).Name);
                return result;
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                activity?.AddException(ex);
                Log.Logger.Error(ex, "{Message} sending or consumption failure", typeof(TMessage).Name);
                throw;
            }
        }

        public void Unregister<TMessage, TToken>(object recipient, TToken token)
            where TMessage : class
            where TToken : IEquatable<TToken>
        {
            _innerMessenger.Unregister<TMessage, TToken>(recipient, token);
        }

        public void UnregisterAll(object recipient)
        {
            _innerMessenger.UnregisterAll(recipient);
        }

        public void UnregisterAll<TToken>(object recipient, TToken token) where TToken : IEquatable<TToken>
        {
            _innerMessenger.UnregisterAll(recipient, token);
        }
    }
}