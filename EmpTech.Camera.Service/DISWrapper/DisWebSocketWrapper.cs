using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils;
using EmpTech.Camera.Utils.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.Net.WebSockets;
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
        _url = _configuration[DisWebSocketConstants.ConnectionUrlConfigKey] ??
               DisWebSocketConstants.DefaultConnectionUrl;
    }

    #region 基础请求封装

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
            // 将通用异常转换为业务异常，以便更好地处理
            throw new EmpTechException("WebSocket connection failed", ErrorCodeUnity.DisWebSocketResponseFormatError, ex);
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
                            "Closed by server",
                            CancellationToken.None);
                        return;
                    }

                    memoryStream.Write(buffer, 0, result.Count);
                } while (!result.EndOfMessage);

                var message = Encoding.UTF8.GetString(memoryStream.ToArray());
                //照相服务Trace消息太多
                if (message.Contains("1031"))
                    _logger.LogDebug("Received message: {Message}", message);
                else
                    _logger.LogInformation("Received message: {Message}", message);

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
            throw new KeyNotFoundException($"Sequence '{seq}' not found in received messages");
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
                    throw new KeyNotFoundException($"Sequence '{seq}' not found in received messages");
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
            _logger.LogError(ex, "Failed to get next message for Seq: {Seq}", seq);
            // 将异常包装为业务异常
            if (ex is DisWebSocketTimeOutException)
            {
                throw;
            }
            throw new EmpTechException("Failed to get next message", ErrorCodeUnity.DisWebSocketResponseFormatError, ex);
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
            _logger.LogDebug("Sent message: {Message}", message);
            _logger.LogInformation("Sent message with Seq: {Seq}", requestModel.Seq);
        }
        catch (Exception ex)
        {
            CleanupRequestResources(requestModel.Seq);
            _logger.LogError(ex, "WebSocket send error");
            // 将异常包装为业务异常
            throw new EmpTechException("WebSocket send error", ErrorCodeUnity.DisWebSocketResponseFormatError, ex);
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

    #endregion

    #region 便捷请求封装

    private bool IngorCancel(string deviceName, string cmd)
    {
        this._logger.LogWarning("{DeviceName} {Command} operation cancelled,ignore", deviceName, cmd);
        return true;
    }

    /// <summary>
    /// 1问1答 场景,无额外参数
    /// </summary>
    /// <param name="deviceName">设备名称</param>
    /// <param name="cmd">命令</param>
    /// <param name="timeout">超时时间,毫秒</param>
    /// <param name="posidx">工位</param>
    /// <param name="isAsync">是否异步</param>
    /// <returns></returns>
    public async Task<DisResponseModel> RequestAsync(
        string deviceName,
        string cmd,
        int? timeout = null,
        string posidx = "00",
        bool isAsync = false)
    {
        try
        {
            var seq = $"{deviceName}_{cmd}_{DateTime.Now.Ticks}";
            DisRequestModel requestModel = new()
            {
                Cmd = cmd,
                Seq = seq,
                Posidx = posidx,
                Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
            };

            if (isAsync)
            {
                requestModel.Async = DisWebSocketConstants.AsyncMode;
            }

            await this.SendMessageAsync(requestModel);
            var responseModel = await this.GetNextMessageAsync(requestModel.Seq);
            if (responseModel == null)
                throw new EmpTechException("The content does not meet the requirements",
                    ErrorCodeUnity.DisWebSocketResponseFormatError);

            _ = responseModel.Code switch
            {
                DisResponseCode.Success => true,
                DisResponseCode.Cancelled => IngorCancel(deviceName, cmd),
                _ => throw new EmpTechException($"dis error: {responseModel.Message}",
                    responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError)
            };

            return responseModel;
        }
        catch (DisWebSocketTimeOutException)
        {
            this._logger.LogError("{DeviceName} {Command} operation timed out", deviceName, cmd);
            throw;
        }
        catch (EmpTechException)
        {
            this._logger.LogError("{DeviceName} {Command} operation exception", deviceName, cmd);
            throw;
        }
        catch (Exception ex)
        {
            this._logger.LogError(ex, "{DeviceName} {Command} operation exception", deviceName, cmd);
            // 将通用异常包装为业务异常
            throw new EmpTechException($"{deviceName} {cmd} operation exception", ErrorCodeUnity.DisWebSocketResponseFormatError, ex);
        }
    }

    /// <summary>
    /// 1问1答场景,有额外参数
    /// </summary>
    /// <param name="deviceName">设备名称</param>
    /// <param name="cmd">命令</param>
    /// <param name="posidx">工位</param>
    /// <param name="param">额外参数</param>
    /// <param name="timeout">超时时间,毫秒</param>
    /// <param name="isAsync">是否异步</param>
    /// <returns></returns>
    public async Task<DisResponseModel> RequestWithParamAsync<T>(
        string deviceName,
        string cmd,
        T param = default(T),
        int? timeout = null,
        string posidx = "00",
        bool isAsync = false)
    {
        try
        {
            var seq = $"{deviceName}_{cmd}_{DateTime.Now.Ticks}";
            DisRequestModel<T> requestModel = new()
            {
                Cmd = cmd,
                Seq = seq,
                Param = param,
                Posidx = posidx,
                Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
            };

            if (isAsync)
            {
                requestModel.Async = DisWebSocketConstants.AsyncMode;
            }

            await this.SendMessageAsync(requestModel);
            var responseModel = await this.GetNextMessageAsync(requestModel.Seq);
            if (responseModel == null)
                throw new EmpTechException("The content does not meet the requirements",
                    ErrorCodeUnity.DisWebSocketResponseFormatError);

            _ = responseModel.Code switch
            {
                DisResponseCode.Success => true,
                DisResponseCode.Cancelled => IngorCancel(deviceName, cmd),
                _ => throw new EmpTechException($"dis error: {responseModel.Message}",
                    responseModel.Code ?? ErrorCodeUnity.DisWebSocketResponseFormatError)
            };

            return responseModel;
        }
        catch (DisWebSocketTimeOutException)
        {
            this._logger.LogError("{DeviceName} {Command} operation timed out", deviceName, cmd);
            throw;
        }
        catch (EmpTechException)
        {
            this._logger.LogError("{DeviceName} {Command} operation exception", deviceName, cmd);
            throw;
        }
        catch (Exception ex)
        {
            this._logger.LogError(ex, "{DeviceName} {Command} operation exception", deviceName, cmd);
            // 将通用异常包装为业务异常
            throw new EmpTechException($"{deviceName} {cmd} operation exception", ErrorCodeUnity.DisWebSocketResponseFormatError, ex);
        }
    }

    /// <summary>
    /// 1问多答场景
    /// </summary>
    /// <param name="deviceName">设备名称</param>
    /// <param name="cmd">命令</param>
    /// <param name="timeout">超时时间,毫秒</param>
    /// <param name="posidx">工位</param>
    /// <param name="isAsync">是否异步</param>
    /// <returns></returns>
    public async IAsyncEnumerable<DisResponseModel> StreamWithOutParamAsync(
        string deviceName,
        string cmd,
        int? timeout = null,
        string posidx = "00",
        bool isAsync = false)
    {
        var seq = $"{deviceName}_{cmd}_{DateTime.Now.Ticks}";
        DisRequestModel requestModel = new()
        {
            Cmd = cmd,
            Seq = seq,
            Posidx = posidx,
            Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
        };

        if (isAsync)
        {
            requestModel.Async = DisWebSocketConstants.AsyncMode;
        }

        await this.SendMessageAsync(requestModel);
        await foreach (var subResponse in this.GetMessagesAsync(requestModel.Seq))
        {
            yield return subResponse;
        }
    }

    /// <summary>
    /// 1问多答场景，额外参数
    /// </summary>
    /// <param name="deviceName">设备名称</param>
    /// <param name="cmd">命令</param>
    /// <param name="param">额外参数</param>
    /// <param name="timeout">超时时间,毫秒</param>
    /// <param name="posidx"></param>
    /// <param name="isAsync">是否异步</param>
    /// <returns></returns>
    public async IAsyncEnumerable<DisResponseModel> StreamWithParamAsync<T>(
        string deviceName,
        string cmd,
        T param = default(T),
        int? timeout = null,
        string posidx = "00",
        bool isAsync = false)
    {
        var seq = $"{deviceName}_{cmd}_{DateTime.Now.Ticks}";
        DisRequestModel<T> requestModel = new()
        {
            Cmd = cmd,
            Seq = seq,
            Posidx = posidx,
            Param = param,
            Timeout = timeout?.ToString() ?? EmpTechUnity.DisWebSocketOutTime.ToString()
        };

        if (isAsync)
        {
            requestModel.Async = DisWebSocketConstants.AsyncMode;
        }

        await this.SendMessageAsync(requestModel);
        await foreach (var subResponse in this.GetMessagesAsync(requestModel.Seq))
        {
            yield return subResponse;
        }
    }

    #endregion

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