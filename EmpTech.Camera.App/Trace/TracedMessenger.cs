using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace EmpTech.Camera.App.Trace
{
    /// <summary>
    /// 带 OpenTelemetry 追踪的消息总线装饰器
    /// </summary>
    public sealed class TracedMessenger(IMessenger innerMessenger) : IMessenger
    {
        private static readonly ActivitySource ActivitySource = new("Camera.Messaging");
        private readonly IMessenger _innerMessenger = innerMessenger;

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
                        new KeyValuePair<string, object?>("messaging.recipient", typeof(TRecipient).FullName)
                    ]);

                try
                {
                    handler(r, m);
                    activity?.SetStatus(ActivityStatusCode.Ok);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    activity?.AddException(ex);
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
                var result = _innerMessenger.Send(message, token);
                activity?.SetStatus(ActivityStatusCode.Ok);
                return result;
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                activity?.AddException(ex);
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