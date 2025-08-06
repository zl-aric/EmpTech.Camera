using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using EmpTech.Camera.Service.Lifetime;
using Microsoft.Extensions.Logging;

namespace EmpTech.Camera.Service.Logic;

public class DisWebSocketWrapper : ISingletonService
{
    private readonly ILogger<DisWebSocketWrapper> _logger;
    private readonly string _url = "ws://127.0.0.1:16001/dis/perso";
    private ClientWebSocket _clientWebSocket;
    private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);
    private readonly ConcurrentQueue<string> _messageQueue = new ConcurrentQueue<string>();
    private readonly BlockingCollection<string> _receivedMessages = new BlockingCollection<string>();
    private CancellationTokenSource _cts;

    public DisWebSocketWrapper(ILogger<DisWebSocketWrapper> logger)
    {
        _logger = logger;
        _clientWebSocket = new ClientWebSocket();
        _cts = new CancellationTokenSource();
    }

    /// <summary>
    /// 连接到 WebSocket 服务器（异步）
    /// </summary>
    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_clientWebSocket.State == WebSocketState.Open)
            {
                _logger.LogInformation("WebSocket is already open.");
                return;
            }

            if (_clientWebSocket.State == WebSocketState.Aborted)
            {
                _logger.LogInformation("WebSocket was aborted. Creating a new one.");
                _clientWebSocket = new ClientWebSocket();
            }

            await _clientWebSocket.ConnectAsync(new Uri(_url), cancellationToken);
            _logger.LogInformation("WebSocket connected to {Url}", _url);

            // 启动后台接收消息任务
            _ = Task.Run(() => StartReceivingMessagesAsync(_cts.Token), _cts.Token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "WebSocket connection failed.");
            throw;
        }
    }

    /// <summary>
    /// 异步接收消息并存入 BlockingCollection
    /// </summary>
    private async Task StartReceivingMessagesAsync(CancellationToken cancellationToken)
    {
        var buffer = new byte[1024 * 1024]; // 1MB buffer

        try
        {
            while (!cancellationToken.IsCancellationRequested && _clientWebSocket.State == WebSocketState.Open)
            {
                var result = await _clientWebSocket.ReceiveAsync(
                    new ArraySegment<byte>(buffer),
                    cancellationToken
                );

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await _clientWebSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Closed by server",
                        cancellationToken
                    );
                    break;
                }

                string message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                _logger.LogInformation("Received: {Message}", message);

                // 将消息加入 BlockingCollection（线程安全）
                _receivedMessages.Add(message, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("WebSocket receive operation was canceled.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "WebSocket receive error.");
        }
        finally
        {
            _receivedMessages.CompleteAdding(); // 通知消费者不再有新消息
        }
    }

    /// <summary>
    /// 同步获取下一条消息（阻塞直到有消息或取消）
    /// </summary>
    public string GetNextMessage(CancellationToken cancellationToken = default)
    {
        try
        {
            return _receivedMessages.Take(cancellationToken); // 阻塞直到有消息
        }
        catch (InvalidOperationException)
        {
            _logger.LogInformation("No more messages will be received.");
            throw;
        }
    }

    /// <summary>
    /// 异步获取下一条消息
    /// </summary>
    public async Task<string> GetNextMessageAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await Task.Run(() => _receivedMessages.Take(cancellationToken), cancellationToken);
        }
        catch (InvalidOperationException)
        {
            _logger.LogInformation("No more messages will be received.");
            throw;
        }
    }

    /// <summary>
    /// 发送消息（异步，线程安全）
    /// </summary>
    public async Task SendMessageAsync(string message)
    {
        await _sendLock.WaitAsync();
        try
        {
            var bytes = Encoding.UTF8.GetBytes(message);
            await _clientWebSocket.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                true,
                _cts.Token
            );
            _logger.LogInformation("Sent: {Message}", message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "WebSocket send failed.");
            throw;
        }
        finally
        {
            _sendLock.Release();
        }
    }

    /// <summary>
    /// 断开连接并清理资源
    /// </summary>
    public async Task DisconnectAsync()
    {
        try
        {
            _cts.Cancel(); // 取消所有操作
            if (_clientWebSocket.State == WebSocketState.Open)
            {
                await _clientWebSocket.CloseAsync(
                    WebSocketCloseStatus.NormalClosure,
                    "Client closed",
                    CancellationToken.None
                );
            }

            _clientWebSocket.Dispose();
            _receivedMessages.Dispose();
            _logger.LogInformation("WebSocket disconnected.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "WebSocket disconnect error.");
            throw;
        }
    }
}