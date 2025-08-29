using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.Configuration;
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
    private readonly IConfiguration _configuration;
    private readonly string _url;
    private ClientWebSocket _clientWebSocket = new();
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly ConcurrentDictionary<string, BlockingCollection<DisResponseModel>> _receivedMessages = [];
    private readonly ConcurrentDictionary<string, int> _outTimestamps = [];
    private readonly CancellationTokenSource _cts = new();
    private volatile bool _isReceiving;
    private bool _disposed;

    public DisWebSocketWrapper(ILogger<DisWebSocketWrapper> logger, IConfiguration configuration)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _url = _configuration[DisWebSocketConstants.ConnectionUrlConfigKey] ?? DisWebSocketConstants.DefaultConnectionUrl;
    }

    /// <summary>
    /// 获取超时时间（带安全边距）
    /// </summary>
    private int GetTimeoutWithMargin(string seq)
    {
        if (!_outTimestamps.TryGetValue(seq, out var outTime))
            outTime = EmpTechUnity.DisWebSocketOutTime + DisWebSocketConstants.TimeoutMarginMs;
        else
            outTime += DisWebSocketConstants.TimeoutMarginMs;
        return outTime;
    }

    /// <summary>
    /// 清理请求相关资源
    /// </summary>
    private void CleanupRequestResources(string seq)
    {
        try
        {
            if (_receivedMessages.TryRemove(seq, out var queue))
            {
                queue?.Dispose();
            }
            _outTimestamps.TryRemove(seq, out _);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error while cleaning up resources for seq: {Seq}", seq);
        }
    }

    /// <summary>
    /// 验证输入参数
    /// </summary>
    private static void ValidateSeq(string seq)
    {
        if (string.IsNullOrWhiteSpace(seq))
            throw new ArgumentException("Sequence cannot be null or whitespace.", nameof(seq));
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
            _logger.LogInformation(DisWebSocketConstants.ConnectedLogTemplate, _url);

            if (!_isReceiving)
            {
                _isReceiving = true;
                _ = Task.Run(ReceiveMessagesLoopAsync, _cts.Token);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, DisWebSocketConstants.ConnectionFailedError);
            throw;
        }
    }

    /// <summary>
    /// 接收消息循环
    /// </summary>
    private async Task ReceiveMessagesLoopAsync()
    {
        var buffer = new byte[DisWebSocketConstants.ReceiveBufferSize];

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
                            DisWebSocketConstants.ClosedByServer,
                            CancellationToken.None);
                        return;
                    }

                    memoryStream.Write(buffer, 0, result.Count);
                } while (!result.EndOfMessage);

                var message = Encoding.UTF8.GetString(memoryStream.ToArray());
                _logger.LogInformation(DisWebSocketConstants.ReceivedMessageLogTemplate, message);

                var responseModel = JsonConvert.DeserializeObject<DisResponseModel>(message);
                if (responseModel != null && responseModel.IsValid())
                {
                    // 双重保障：如果队列不存在则创建
                    var messageQueue = _receivedMessages.GetOrAdd(
                        responseModel.Seq,
                        _ => new BlockingCollection<DisResponseModel>());

                    messageQueue.Add(responseModel);
                    if (responseModel.IsFinished)
                        messageQueue.CompleteAdding();
                }
                else
                {
                    _logger.LogWarning("Received invalid response model: {Message}", message);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogDebug(DisWebSocketConstants.ReceiveCancelledLogMessage);
                break;
            }
            catch (WebSocketException ex) when (ex.WebSocketErrorCode == WebSocketError.ConnectionClosedPrematurely)
            {
                _logger.LogWarning(DisWebSocketConstants.ConnectionClosedPrematurely);
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, DisWebSocketConstants.ReceiveErrorMessage);
                await Task.Delay(DisWebSocketConstants.RetryDelayMs); // 短暂等待后继续尝试接收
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
        ValidateSeq(seq);

        var outTime = GetTimeoutWithMargin(seq);
        using var timeoutCts = new CancellationTokenSource(outTime);
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token, timeoutCts.Token);

        // 先获取队列
        if (!_receivedMessages.TryGetValue(seq, out var messageQueue))
        {
            throw new KeyNotFoundException(string.Format(DisWebSocketConstants.SeqNotFoundErrorTemplate, seq));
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
                CleanupRequestResources(seq);
                throw new DisWebSocketTimeOutException();
            }

            yield return result;

            // 如果队列已经完成并消费干净，则移除
            if (!messageQueue.IsCompleted) continue;
            CleanupRequestResources(seq);
            break;
        }
    }


    /// <summary>
    /// 异步获取下一条消息
    /// </summary>
    public async Task<DisResponseModel> GetNextMessageAsync(string seq)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ValidateSeq(seq);

        try
        {
            return await Task.Run(() =>
            {
                var outTime = GetTimeoutWithMargin(seq);
                using var timeoutCts = new CancellationTokenSource(outTime);
                using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token, timeoutCts.Token);

                // 先获取队列
                if (!_receivedMessages.TryGetValue(seq, out var messageQueue))
                {
                    throw new KeyNotFoundException(string.Format(DisWebSocketConstants.SeqNotFoundErrorTemplate, seq));
                }

                try
                {
                    // 等待消息到达
                    var result = messageQueue.Take(linkedCts.Token);

                    // 成功获取消息后移除队列
                    if (messageQueue.IsCompleted)
                    {
                        CleanupRequestResources(seq);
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
            CleanupRequestResources(seq);
            _logger.LogError(ex, DisWebSocketConstants.GetNextMessageFailedTemplate, seq);
            throw;
        }
    }

    /// <summary>
    /// 发送消息（线程安全）
    /// </summary>
    public async Task SendMessageAsync<T>(DisRequestModel<T> requestModel)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        
        if (requestModel == null)
            throw new ArgumentNullException(nameof(requestModel));
        
        // 验证请求模型
        requestModel.Validate();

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

            _logger.LogInformation(DisWebSocketConstants.SentMessageLogTemplate, requestModel.Seq);
        }
        catch (Exception ex)
        {
            CleanupRequestResources(requestModel.Seq);
            _logger.LogError(ex, DisWebSocketConstants.SendErrorMessage);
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
                    DisWebSocketConstants.ClosedByClient,
                    CancellationToken.None
                );
            }

            _logger.LogInformation(DisWebSocketConstants.DisconnectedLogMessage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, DisWebSocketConstants.DisconnectErrorMessage);
        }
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;

        _disposed = true;
        
        // 取消所有操作
        _cts.Cancel();

        // 清理消息队列
        foreach (var queue in _receivedMessages.Values)
        {
            queue?.Dispose();
        }
        _receivedMessages.Clear();
        _outTimestamps.Clear();

        // 清理WebSocket和同步对象
        _clientWebSocket?.Dispose();
        _sendLock?.Dispose();
        _cts?.Dispose();

        GC.SuppressFinalize(this);
    }
}