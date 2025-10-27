using EmpTech.Core.Exceptions;
using EmpTech.DisService.Exceptions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;

namespace EmpTech.DisService;

public sealed class DisWebSocketWrapper : IDisposable
{
    private readonly IOptionsMonitor<DisWebSocketOption> _disWebSocketOption;
    private readonly ILogger<DisWebSocketWrapper> _logger;
    private ClientWebSocket _clientWebSocket = new();
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly ConcurrentDictionary<string, BlockingCollection<DisResponseModel>> _receivedMessages = [];
    private readonly ConcurrentDictionary<string, int> _outTimestamps = [];
    private readonly CancellationTokenSource _cts = new();
    private volatile bool _isReceiving;
    private bool _disposed;

    public DisWebSocketWrapper(ILogger<DisWebSocketWrapper> logger,
        IOptionsMonitor<DisWebSocketOption> disWebSocketOption)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        this._disWebSocketOption = disWebSocketOption;
    }

    #region 基础请求封装

    private int GetTimeoutWithMargin(string seq)
    {
        if (!_outTimestamps.TryGetValue(seq, out var outTime))
            outTime = DisWebSocketConstants.DisWebSocketOutTime + this._disWebSocketOption.CurrentValue.TimeoutMarginMs;
        else
            outTime += this._disWebSocketOption.CurrentValue.TimeoutMarginMs;
        return outTime;
    }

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

    private static void ValidateSeq(string seq)
    {
        if (string.IsNullOrWhiteSpace(seq))
            throw new ArgumentException("Sequence cannot be null or whitespace.", nameof(seq));
    }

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

            await _clientWebSocket.ConnectAsync(new Uri(_disWebSocketOption.CurrentValue.DisAddress), _cts.Token);
            _logger.LogInformation("Connected to {Url}", _disWebSocketOption.CurrentValue.DisAddress);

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

    private async Task ReceiveMessagesLoopAsync()
    {
        var buffsize = _disWebSocketOption.CurrentValue.BufferSize * 1024 * 1024;
        var buffer = new byte[buffsize];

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
                if (message.Contains("1031"))
                    _logger.LogDebug("Received message: {Message}", message);
                else
                    _logger.LogInformation("Received message: {Message}", message);

                var responseModel = JsonConvert.DeserializeObject<DisResponseModel>(message);
                if (responseModel != null && responseModel.IsValid())
                {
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
                await Task.Delay(this._disWebSocketOption.CurrentValue.RetryDelayMs);
            }
        }

        _isReceiving = false;
    }

    public async IAsyncEnumerable<DisResponseModel> GetMessagesAsync(
        string seq,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ValidateSeq(seq);

        if (!_receivedMessages.TryGetValue(seq, out var messageQueue))
        {
            throw new KeyNotFoundException($"Sequence '{seq}' not found in received messages");
        }

        var outTime = GetTimeoutWithMargin(seq);

        using var timeoutCts = new CancellationTokenSource(outTime);
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            _cts.Token, // 内部全局取消
            timeoutCts.Token, // 请求超时
            cancellationToken // 外部取消
        );

        while (true)
        {
            DisResponseModel result;
            try
            {
                // Task.Run => 让阻塞操作在后台线程中运行
                result = await Task.Run(() => messageQueue.Take(linkedCts.Token), linkedCts.Token);
            }
            catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
            {
                CleanupRequestResources(seq);
                throw new DisWebSocketTimeOutException();
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // 外部主动取消，不算超时
                throw;
            }

            yield return result;

            if (!messageQueue.IsCompleted) continue;
            CleanupRequestResources(seq);
            break;
        }
    }


    public async Task<DisResponseModel> GetNextMessageAsync(string seq, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ValidateSeq(seq);

        if (!_receivedMessages.TryGetValue(seq, out var messageQueue))
        {
            throw new KeyNotFoundException($"Sequence '{seq}' not found in received messages");
        }

        var outTime = GetTimeoutWithMargin(seq);
        using var timeoutCts = new CancellationTokenSource(outTime);
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            _cts.Token, // 内部全局取消
            timeoutCts.Token, // 内部请求超时
            cancellationToken // 外部调用方取消
        );

        try
        {
            var result = await Task.Run(() => messageQueue.Take(linkedCts.Token), linkedCts.Token);
            if (messageQueue.IsCompleted)
            {
                CleanupRequestResources(seq);
            }

            return result;
        }
        catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
        {
            CleanupRequestResources(seq);
            throw new DisWebSocketTimeOutException();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // 外部主动取消，不抛超时异常，而是原样抛出
            throw;
        }
        catch (Exception ex)
        {
            CleanupRequestResources(seq);
            _logger.LogError(ex, "Failed to get next message for Seq: {Seq}", seq);
            throw new DisWebSocketResponseFormatException();
        }
    }


    public async Task SendMessageAsync<T>(DisRequestModel<T> requestModel,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(requestModel);
        requestModel.Validate();

        await EnsureConnectedAsync();

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token, cancellationToken);

        await _sendLock.WaitAsync(linkedCts.Token);
        try
        {
            var timeout = int.Parse(requestModel.Timeout);
            _receivedMessages.GetOrAdd(requestModel.Seq, _ => new BlockingCollection<DisResponseModel>());
            _outTimestamps.GetOrAdd(requestModel.Seq, timeout);

            var message = JsonConvert.SerializeObject(requestModel);
            var bytes = Encoding.UTF8.GetBytes(message);
            await _clientWebSocket.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                true,
                linkedCts.Token
            );
            _logger.LogInformation("Sent message: {Message}", message);
        }
        catch (Exception ex)
        {
            CleanupRequestResources(requestModel.Seq);
            _logger.LogError(ex, "WebSocket send error");
            throw new DisWebSocketResponseFormatException();
        }
        finally
        {
            _sendLock.Release();
        }
    }

    public async Task DisconnectAsync()
    {
        if (_disposed) return;

        try
        {
            await _cts.CancelAsync();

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

    public async Task<DisResponseModel> RequestAsync(
        string deviceName,
        string cmd,
        int? timeout = null,
        string posidx = "00",
        bool isAsync = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var seq = $"{deviceName}_{cmd}_{DateTime.Now.Ticks}";
            DisRequestModel requestModel = new()
            {
                Cmd = cmd,
                Seq = seq,
                Posidx = posidx,
                Timeout = timeout?.ToString() ?? DisWebSocketConstants.DisWebSocketOutTime.ToString()
            };

            if (isAsync)
            {
                requestModel.Async = DisWebSocketConstants.AsyncMode;
            }

            await this.SendMessageAsync(requestModel, cancellationToken);
            var responseModel = await this.GetNextMessageAsync(requestModel.Seq, cancellationToken);
            if (responseModel == null)
                throw new DisWebSocketResponseFormatException();

            _ = responseModel.Code switch
            {
                DisResponseCode.Success => true,
                DisResponseCode.Cancelled => IngorCancel(deviceName, cmd),
                _ => throw new DisServiceException(responseModel.Code, responseModel.Message)
            };

            return responseModel;
        }
        catch (DisWebSocketTimeOutException ex)
        {
            this._logger.LogError(ex, "{DeviceName} {Command} operation timed out", deviceName, cmd);
            throw;
        }
        catch (OperationCanceledException ex) when (cancellationToken.IsCancellationRequested)
        {
            this._logger.LogWarning(ex, "{DeviceName} {Command} operation canceled by caller", deviceName, cmd);
            throw;
        }
        catch (HttpRequestException ex)
        {
            this._logger.LogWarning(ex, "{DeviceName} {Command} dis http request error", deviceName, cmd);
            throw;
        }
        catch (WebSocketException ex)
        {
            this._logger.LogWarning(ex, "{DeviceName} {Command} dis web socket error", deviceName, cmd);
            throw;
        }
        catch (EmpTechException ex)
        {
            this._logger.LogError(ex, "{DeviceName} {Command} operation exception", deviceName, cmd);
            throw;
        }
        catch (Exception ex)
        {
            this._logger.LogError(ex, "{DeviceName} {Command} operation exception", deviceName, cmd);
            throw new DisWebSocketInnerException(ex);
        }
    }

    public async Task<DisResponseModel> RequestWithParamAsync<T>(
        string deviceName,
        string cmd,
        T param = default(T),
        int? timeout = null,
        string posidx = "00",
        bool isAsync = false,
        CancellationToken cancellationToken = default)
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
                Timeout = timeout?.ToString() ?? DisWebSocketConstants.DisWebSocketOutTime.ToString()
            };

            if (isAsync)
            {
                requestModel.Async = DisWebSocketConstants.AsyncMode;
            }

            await this.SendMessageAsync(requestModel, cancellationToken);
            var responseModel = await this.GetNextMessageAsync(requestModel.Seq, cancellationToken);
            if (responseModel == null)
                throw new DisWebSocketResponseFormatException();

            _ = responseModel.Code switch
            {
                DisResponseCode.Success => true,
                DisResponseCode.Cancelled => IngorCancel(deviceName, cmd),
                _ => throw new DisServiceException(responseModel.Code, responseModel.Message)
            };

            return responseModel;
        }
        catch (DisWebSocketTimeOutException ex)
        {
            this._logger.LogError(ex, "{DeviceName} {Command} operation timed out", deviceName, cmd);
            throw;
        }
        catch (OperationCanceledException ex) when (cancellationToken.IsCancellationRequested)
        {
            this._logger.LogWarning(ex, "{DeviceName} {Command} operation canceled by caller", deviceName, cmd);
            throw;
        }
        catch (HttpRequestException ex)
        {
            this._logger.LogWarning(ex, "{DeviceName} {Command} dis http request error", deviceName, cmd);
            throw;
        }
        catch (WebSocketException ex)
        {
            this._logger.LogWarning(ex, "{DeviceName} {Command} dis web socket error", deviceName, cmd);
            throw;
        }
        catch (EmpTechException ex)
        {
            this._logger.LogError(ex, "{DeviceName} {Command} operation exception", deviceName, cmd);
            throw;
        }
        catch (Exception ex)
        {
            this._logger.LogError(ex, "{DeviceName} {Command} operation exception", deviceName, cmd);
            throw new DisWebSocketInnerException(ex);
        }
    }

    public async IAsyncEnumerable<DisResponseModel> StreamWithOutParamAsync(
        string deviceName,
        string cmd,
        int? timeout = null,
        string posidx = "00",
        bool isAsync = false,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var seq = $"{deviceName}_{cmd}_{DateTime.Now.Ticks}";
        DisRequestModel requestModel = new()
        {
            Cmd = cmd,
            Seq = seq,
            Posidx = posidx,
            Timeout = timeout?.ToString() ?? DisWebSocketConstants.DisWebSocketOutTime.ToString()
        };

        if (isAsync)
        {
            requestModel.Async = DisWebSocketConstants.AsyncMode;
        }

        await this.SendMessageAsync(requestModel, cancellationToken);
        await foreach (var subResponse in this.GetMessagesAsync(requestModel.Seq, cancellationToken))
        {
            yield return subResponse;
        }
    }

    public async IAsyncEnumerable<DisResponseModel> StreamWithParamAsync<T>(
        string deviceName,
        string cmd,
        T param = default(T),
        int? timeout = null,
        string posidx = "00",
        bool isAsync = false,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var seq = $"{deviceName}_{cmd}_{DateTime.Now.Ticks}";
        DisRequestModel<T> requestModel = new()
        {
            Cmd = cmd,
            Seq = seq,
            Posidx = posidx,
            Param = param,
            Timeout = timeout?.ToString() ?? DisWebSocketConstants.DisWebSocketOutTime.ToString()
        };

        if (isAsync)
        {
            requestModel.Async = DisWebSocketConstants.AsyncMode;
        }

        await this.SendMessageAsync(requestModel, cancellationToken);
        await foreach (var subResponse in this.GetMessagesAsync(requestModel.Seq, cancellationToken))
        {
            yield return subResponse;
        }
    }

    #endregion

    public void Dispose()
    {
        if (_disposed) return;

        _disposed = true;

        _cts.Cancel();

        foreach (var queue in _receivedMessages.Values)
        {
            queue?.Dispose();
        }

        _receivedMessages.Clear();
        _outTimestamps.Clear();

        _clientWebSocket?.Dispose();
        _sendLock?.Dispose();
        _cts?.Dispose();

        GC.SuppressFinalize(this);
    }
}