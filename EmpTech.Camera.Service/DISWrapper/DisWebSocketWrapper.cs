using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;

namespace EmpTech.Camera.Service.DISWrapper;

public sealed class DisWebSocketWrapper : ISingletonService, IDisposable
{
    private readonly ILogger<DisWebSocketWrapper> _logger;
    private readonly string _url = "ws://127.0.0.1:16001/dis/perso";
    private ClientWebSocket _clientWebSocket = new();
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly ConcurrentDictionary<string, BlockingCollection<DisResponseModel>> _receivedMessages = [];
    private readonly ConcurrentDictionary<string, int> _outTimestamps = [];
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

        while (!_cts.Token.IsCancellationRequested && _clientWebSocket.State == WebSocketState.Open)
        {
            using var memoryStream = new MemoryStream();
            WebSocketReceiveResult result;

            try
            {
                do
                {
                    result = await _clientWebSocket.ReceiveAsync(new ArraySegment<byte>(buffer), _cts.Token);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await _clientWebSocket.CloseAsync(
                            WebSocketCloseStatus.NormalClosure,
                            "Closed by server",
                            CancellationToken.None);
                        return;
                    }

                    memoryStream.Write(buffer, 0, result.Count);
                } while (!result.EndOfMessage);

                var message = Encoding.UTF8.GetString(memoryStream.ToArray());
                _logger.LogInformation("Received message: {Message}", message);

                var responseModel = JsonConvert.DeserializeObject<DisResponseModel>(message);
                if (responseModel != null && !string.IsNullOrEmpty(responseModel.Seq))
                {
                    // 双重保障：如果队列不存在则创建
                    var messageQueue = _receivedMessages.GetOrAdd(
                        responseModel.Seq,
                        _ => new BlockingCollection<DisResponseModel>());

                    messageQueue.Add(responseModel);
                    if (responseModel.IsFinished)
                        messageQueue.CompleteAdding();
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogDebug("Receive operation canceled");
                break;
            }
            catch (WebSocketException ex) when (ex.WebSocketErrorCode == WebSocketError.ConnectionClosedPrematurely)
            {
                _logger.LogWarning("Connection closed prematurely");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "WebSocket receive error");
                await Task.Delay(1000); // 短暂等待后继续尝试接收
            }
        }

        _isReceiving = false;
    }

    /// <summary>
    /// 异步获取消息队列中的所有消息（按序逐条返回）
    /// </summary>
    public async IAsyncEnumerable<DisResponseModel> GetMessagesAsync(string seq)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        //超时时间
        if (!_outTimestamps.TryGetValue(seq, out var outTime))
            outTime = EmpTechUnity.DisWebSocketOutTime + 1000;
        else
            outTime += 1000;
        using var timeoutCts = new CancellationTokenSource(outTime);
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token, timeoutCts.Token);

        // 先获取队列
        if (!_receivedMessages.TryGetValue(seq, out var messageQueue))
        {
            throw new KeyNotFoundException($"No message queue found for Seq: {seq}");
        }

        while (true)
        {
            DisResponseModel result;
            try
            {
                result = await Task.Run(() => messageQueue.Take(linkedCts.Token), linkedCts.Token);
            }
            catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
            {
                // 超时后移除队列
                _receivedMessages.TryRemove(seq, out _);
                _outTimestamps.TryRemove(seq, out _);
                throw new DisWebSocketTimeOutException();
            }

            yield return result;

            // 如果队列已经完成并消费干净，则移除
            if (!messageQueue.IsCompleted) continue;
            _receivedMessages.TryRemove(seq, out _);
            _outTimestamps.TryRemove(seq, out _);
            break;
        }
    }


    /// <summary>
    /// 异步获取下一条消息
    /// </summary>
    public async Task<DisResponseModel> GetNextMessageAsync(string seq)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        try
        {
            return await Task.Run(() =>
            {
                //超时时间
                if (!_outTimestamps.TryGetValue(seq, out var outTime))
                    outTime = EmpTechUnity.DisWebSocketOutTime + 1000;
                else
                    outTime += 1000;
                using var timeoutCts = new CancellationTokenSource(outTime);
                using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token, timeoutCts.Token);

                // 先获取队列
                if (!_receivedMessages.TryGetValue(seq, out var messageQueue))
                {
                    throw new KeyNotFoundException($"No message queue found for Seq: {seq}");
                }

                try
                {
                    // 等待消息到达
                    var result = messageQueue.Take(linkedCts.Token);

                    // 成功获取消息后移除队列
                    if (messageQueue.IsCompleted)
                    {
                        _receivedMessages.TryRemove(seq, out _);
                        _outTimestamps.TryRemove(seq, out _);
                    }

                    return result;
                }
                catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
                {
                    throw new DisWebSocketTimeOutException();
                }
            }, _cts.Token);
        }
        catch (Exception ex)
        {
            _receivedMessages.TryRemove(seq, out _);
            _outTimestamps.TryRemove(seq, out _);
            _logger.LogError(ex, "Failed to get next message for Seq: {Seq}", seq);
            throw;
        }
    }

    /// <summary>
    /// 发送消息（线程安全）
    /// </summary>
    public async Task SendMessageAsync<T>(DisRequestModel<T> requestModel)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        await EnsureConnectedAsync();

        await _sendLock.WaitAsync(_cts.Token);
        try
        {
            var timeout = int.Parse(requestModel.Timeout);
            // 如果队列已存在则复用，否则创建新队列
            _receivedMessages.GetOrAdd(requestModel.Seq, _ => new BlockingCollection<DisResponseModel>());
            _outTimestamps.GetOrAdd(requestModel.Seq, timeout);

            var message = JsonConvert.SerializeObject(requestModel);
            var bytes = Encoding.UTF8.GetBytes(message);
            await _clientWebSocket.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                true,
                _cts.Token
            );

            _logger.LogInformation("Sent message with Seq: {Seq}", requestModel.Seq);
        }
        catch (Exception ex)
        {
            _receivedMessages.TryRemove(requestModel.Seq, out _);
            _outTimestamps.TryRemove(requestModel.Seq, out _);
            _logger.LogError(ex, "WebSocket send error");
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
            _logger.LogError(ex, "Disconnect error");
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

        foreach (var queue in _receivedMessages.Values)
        {
            queue.Dispose();
        }

        _receivedMessages.Clear();
        _outTimestamps.Clear();
        _clientWebSocket.Dispose();
        _sendLock.Dispose();
        _cts.Dispose();

        GC.SuppressFinalize(this);
    }
}