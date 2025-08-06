using EmpTech.Camera.Service.DISWrapper;
using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Service.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.Logic;

public class IDCardReader : ISingletonService
{
    private readonly ILogger<IDCardReader> _logger;
    private readonly DisWebSocketWrapper _disWebSocket;
    private TaskCompletionSource<string> messageCompletionSource;
    private readonly string OpenCmd = "Open";
    private readonly string CloseCmd = "Close";
    private readonly string ReadCmd = "Read";
    private readonly string StopCmd = "Stop";
    private readonly string DeviceName = "Dev_IDCard";

    private string BuildSeq(string cmd)
    {
        return $"{DeviceName}_{cmd}_{DateTime.Now:yyyyMMddHHmmssfff}";
    }

    public IDCardReader(ILogger<IDCardReader> logger, DisWebSocketWrapper disWebSocketWrapper)
    {
        this._logger = logger;
        this._disWebSocket = disWebSocketWrapper;
    }

    public async Task<string> Read(CancellationTokenSource readCancellationTokenSource)
    {
        try
        {
            JObject requestobj = new JObject();
            requestobj["PhotoPath"] = "";
            requestobj["posidx"] = "00";

            this._logger.LogInformation("IDCardReader Read Request");

            // 创建 TaskCompletionSource 用于等待消息
            messageCompletionSource = new TaskCompletionSource<string>();

            await _disWebSocket.ConnectAsync(readCancellationTokenSource.Token);

            DisRequestModel requestModel = new()
            {
                Cmd = ReadCmd,
                Seq = BuildSeq(ReadCmd)
            };
            
            _ = _disWebSocket.SendMessageAsync("DEV_IDCard", "Read", "00", nTimeOutSec.ToString(), requestobj);

            // 等待响应
            Task<string> receiveTask = messageCompletionSource.Task;
            Task delayTask = Task.Delay(nTimeOut + 10000, readCancellationTokenSource.Token); // 任务超时 + 10秒

            Task completedTask = await Task.WhenAny(receiveTask, delayTask);
            if (completedTask.Status == TaskStatus.Canceled)
            {
                LogLib.Logger.Add("DEV_IDCard_Read 操作被取消");
                return "";
            }
            else if (completedTask == delayTask)
            {
                LogLib.Logger.Add("DEV_IDCard_Open 超时未收到消息");

                OnReadIDCardFail?.Invoke("刷身份证超时，请联系管理员检查DIS服务是否启动或者身份证阅读器是否断开连接");
                return "";
            }

            string ret = await receiveTask; // 获取收到的消息
            return ParseResponse(ret);
        }
        catch (OperationCanceledException)
        {
            LogLib.Logger.Add("DEV_IDCard_Read 操作被取消");
            return "";
        }
        finally
        {
            //readCancellationTokenSource.Dispose();
            //readCancellationTokenSource = null;
        }
    }

    private void DisWebSocketWrapper_OnMessageReceived(string message)
    {
        try
        {
            Newtonsoft.Json.Linq.JObject retobj = Newtonsoft.Json.Linq.JObject.Parse(message);

            if (retobj["seq"].ToString().Contains("DEV_IDCard"))
            {
                this._logger.LogInformation("Received message {message}", message);
                messageCompletionSource?.SetResult(message);
                if (retobj.ContainsKey("cmd") && retobj["cmd"].ToString() == "Read")
                {
                    //打开指令
                    if (retobj["code"].ToString() == "0")
                    {
                        OnGetIDInfo?.Invoke(retobj["data"].ToString());
                        return;
                    }
                    else
                    {
                        OnReadIDCardFail?.Invoke(retobj["msg"].ToString());
                    }
                }
                else if (retobj.ContainsKey("cmd") && retobj["cmd"].ToString() == "Stop")
                {
                }
                else if (retobj.ContainsKey("cmd") && retobj["cmd"].ToString() == "Close")
                {
                }
                else if (retobj.ContainsKey("cmd") && retobj["cmd"].ToString() == "Open")
                {
                }
                else
                {
                    OnReadIDCardFail?.Invoke(retobj["msg"].ToString());
                }
            }
        }
        catch (Exception ex)
        {
            this._logger.LogError(ex, "IDCardReader Handler Message Error");
            throw;
        }
    }
}