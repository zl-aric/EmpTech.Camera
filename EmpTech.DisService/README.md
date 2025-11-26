# DIS 服务 (DIS Service)

## 简介

DIS 服务是一个基于 WebSocket 的通信中间件，用于与外部设备进行通信。该服务提供了稳定可靠的 WebSocket 连接管理、消息发送与接收、请求-响应模式封装以及流式数据处理等功能。

## 功能特性

- WebSocket 连接管理（自动重连、连接状态维护）
- 消息序列化与反序列化（基于 JSON）
- 请求-响应模式封装
- 流式数据处理（支持异步数据流）
- 超时控制与异常处理
- 配置热更新支持
- 线程安全保障
- 资源自动清理

## 项目结构

```
EmpTech.DisService/
├── DisRequestModel.cs              # DIS 请求模型
├── DisResponseModel.cs             # DIS 响应模型
├── DisResponseCode.cs              # DIS 响应码常量
├── DisWebSocketConstants.cs        # WebSocket 常量定义
├── DisWebSocketOption.cs           # WebSocket 配置选项
├── DisWebSocketWrapper.cs          # WebSocket 封装主类
├── DisServiceExtension.cs          # 服务扩展类
├── Exceptions/                     # 自定义异常类
│   ├── DisServiceException.cs              # DIS 服务异常
│   ├── DisWebSocketInnerException.cs       # WebSocket 内部异常
│   ├── DisWebSocketResponseFormatException.cs # 响应格式异常
│   └── DisWebSocketTimeOutException.cs     # 超时异常
└── README.md
```

## 核心组件

### DisWebSocketWrapper

[DisWebSocketWrapper](DisWebSocketWrapper.cs) 是核心的 WebSocket 封装类，提供了以下主要功能：

1. **连接管理**：自动建立和维护 WebSocket 连接
2. **消息收发**：支持同步和异步消息发送与接收
3. **请求封装**：提供便捷的请求方法封装
4. **流式处理**：支持流式数据处理
5. **超时控制**：内置超时机制和异常处理

### 请求模型

#### DisRequestModel<TParam>

[DisRequestModel<TParam>](DisRequestModel.cs) 是 DIS 请求模型，包含以下属性：

- `Seq`：消息唯一标识符
- `Cmd`：执行的指令类别
- `Datetime`：下发指令的日期时间
- `Posidx`：设备工位号（默认 "00"）
- `Timeout`：请求超时时间（单位毫秒）
- `TestCase`：测试模式选择字段
- `Async`：同步/异步模式（"0" 同步，"1" 异步）
- `Param`：请求参数

### 响应模型

#### DisResponseModel

[DisResponseModel](DisResponseModel.cs) 是 DIS 响应模型，包含以下属性：

- `Seq`：消息唯一标识符
- `Cmd`：执行的指令类别
- `Code`：响应码
- `Message`：响应消息
- `Datetime`：响应时间
- `Posidx`：设备工位号
- `Timeout`：超时时间
- `Data`：响应数据
- `IsFinished`：是否完成标志
- `IsSuccess`：是否成功标志

## 配置说明

DIS 服务使用 [EmpTech.Core](../EmpTech.Core) 库中的配置管理功能。配置文件位于 `Configs/` 目录下，文件名为 `DisWebSocketOption.json`。

默认配置内容如下：

```json
{
  "DisAddress": "ws://127.0.0.1:16001/dis/perso",
  "BufferSize": 1,
  "RetryDelayMs": 1000,
  "TimeoutMarginMs": 1000
}
```

配置项说明：
- `DisAddress`：DIS 服务地址
- `BufferSize`：接收缓冲区大小（MB）
- `RetryDelayMs`：连接重试延迟时间（毫秒）
- `TimeoutMarginMs`：超时时间安全边距（毫秒）

配置文件支持热更新，当文件内容发生变化时会自动重新加载。

## 使用方法

### 注册服务

在 `Program.cs` 或 Startup 类中注册服务：

```csharp
services.AddDisService();
```

### 基本请求

```csharp
public class MyService
{
    private readonly DisWebSocketWrapper _disService;

    public MyService(DisWebSocketWrapper disService)
    {
        _disService = disService;
    }

    public async Task ExecuteCommand()
    {
        var response = await _disService.RequestAsync(
            "DeviceName", 
            "Command", 
            timeout: 5000, 
            posidx: "00");
            
        if (response.IsSuccess)
        {
            // 处理成功响应
        }
    }
}
```

### 带参数请求

```csharp
public async Task ExecuteCommandWithParam()
{
    var param = new MyParam { Property1 = "value1" };
    var response = await _disService.RequestWithParamAsync(
        "DeviceName", 
        "Command", 
        param,
        timeout: 5000, 
        posidx: "00");
        
    if (response.IsSuccess)
    {
        // 处理成功响应
    }
}
```

### 流式数据处理

```csharp
public async Task HandleStreamData()
{
    await foreach (var response in _disService.StreamWithParamAsync<MyParam>(
        "DeviceName", 
        "Command", 
        new MyParam { Property1 = "value1" }))
    {
        // 处理流式响应数据
        if (response.IsFinished)
        {
            break;
        }
    }
}
```

## 异常处理

DIS 服务定义了以下自定义异常：

- [DisServiceException](Exceptions/DisServiceException.cs)：DIS 服务原生错误码错误
- [DisWebSocketTimeOutException](Exceptions/DisWebSocketTimeOutException.cs)：WebSocket 超时异常
- [DisWebSocketResponseFormatException](Exceptions/DisWebSocketResponseFormatException.cs)：响应格式异常
- [DisWebSocketInnerException](Exceptions/DisWebSocketInnerException.cs)：WebSocket 内部异常

## 常量定义

### 响应码

[DisResponseCode](DisResponseCode.cs) 定义了常用的响应码：

- `Success`："0"（成功）
- `Cancelled`："1030"（任务被强制取消）
- `Processing`："1031"（处理中/Trace消息）

### WebSocket 常量

[DisWebSocketConstants](DisWebSocketConstants.cs) 定义了 WebSocket 相关常量：

- 超时时间、错误码等系统级常量
- 默认工位号、测试用例等默认值常量
- 同步/异步模式标识

## 依赖

- [EmpTech.Core](../EmpTech.Core) - 核心配置管理功能