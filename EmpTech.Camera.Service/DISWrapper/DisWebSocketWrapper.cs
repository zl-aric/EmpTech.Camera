using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using EmpTech.Camera.Service.Lifetime;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.Service.DISWrapper;

public sealed class DisWebSocketWrapper : ISingletonService, IDisposable
{
    private readonly ILogger<DisWebSocketWrapper> _logger;
    private readonly string _url = "ws://127.0.0.1:16001/dis/perso";
    private ClientWebSocket _clientWebSocket = new();
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly BlockingCollection<string> _receivedMessages = new();
    private readonly CancellationTokenSource _cts = new();
    private volatile bool _isReceiving;
    private bool _disposed;

    public DisWebSocketWrapper(ILogger<DisWebSocketWrapper> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// 确保连接已建立
    /// </summary>
    private async Task EnsureConnectedAsync()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_clientWebSocket.State == WebSocketState.Open) return;

        try
        {
            if (_clientWebSocket.State is WebSocketState.Aborted or WebSocketState.Closed)
            {
                _clientWebSocket.Dispose();
                _clientWebSocket = new ClientWebSocket();
            }

            await _clientWebSocket.ConnectAsync(new Uri(_url), _cts.Token);
            _logger.LogInformation("Connected to {Url}", _url);

            if (!_isReceiving)
            {
                _isReceiving = true;
                _ = Task.Run(ReceiveMessagesLoopAsync, _cts.Token);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "WebSocket connection failed");
            throw;
        }
    }

    /// <summary>
    /// 接收消息循环
    /// </summary>
    private async Task ReceiveMessagesLoopAsync()
    {
        var buffer = new byte[1024 * 1024];
        var memoryStream = new MemoryStream();

        try
        {
            while (!_cts.Token.IsCancellationRequested && _clientWebSocket.State == WebSocketState.Open)
            {
                var result = await _clientWebSocket.ReceiveAsync(new ArraySegment<byte>(buffer), _cts.Token);
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await _clientWebSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Closed by server",
                        CancellationToken.None);
                    break;
                }
                memoryStream.Write(buffer, 0, result.Count);
                if (!result.EndOfMessage) continue;
                var message = Encoding.UTF8.GetString(memoryStream.ToArray());
                _logger.LogDebug("Received message: {Message}", message);
                _receivedMessages.Add(message, _cts.Token);
                memoryStream.SetLength(0);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("Receive operation canceled");
        }
        catch (Exception ex)
        {
            _logger.LogWarning("WebSocket receive error: {Message}", ex.Message);
        }
        finally
        {
            _isReceiving = false;
            await memoryStream.DisposeAsync();
            _receivedMessages.CompleteAdding();
        }
    }

    /// <summary>
    /// 异步获取下一条消息
    /// </summary>
    public async Task<string> GetNextMessageAsync()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        try
        {
            return await Task.Run(() => _receivedMessages.Take(_cts.Token), _cts.Token);
        }
        catch (Exception)
        {
            _logger.LogInformation("No more messages available");
            throw;
        }
    }

    /// <summary>
    /// 发送消息（线程安全）
    /// </summary>
    public async Task SendMessageAsync(string message)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        await EnsureConnectedAsync();

        await _sendLock.WaitAsync(_cts.Token);
        try
        {
            var bytes = Encoding.UTF8.GetBytes(message);
            await _clientWebSocket.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                true,
                _cts.Token
            );
            _logger.LogInformation("Sent message: {Message}", message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"WebSocket send error");
            throw;
        }
        finally
        {
            _sendLock.Release();
        }
    }

    /// <summary>
    /// 断开连接
    /// </summary>
    public async Task DisconnectAsync()
    {
        if (_disposed) return;

        try
        {
            _cts.Cancel();

            if (_clientWebSocket.State == WebSocketState.Open)
            {
                await _clientWebSocket.CloseAsync(
                    WebSocketCloseStatus.NormalClosure,
                    "Client closed",
                    CancellationToken.None
                );
            }

            _logger.LogInformation("WebSocket disconnected");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"Disconnect error");
        }
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;

        _disposed = true;
        _cts.Cancel();
        _clientWebSocket.Dispose();
        _receivedMessages.Dispose();
        _sendLock.Dispose();
        _cts.Dispose();
        GC.SuppressFinalize(this);
    }
}