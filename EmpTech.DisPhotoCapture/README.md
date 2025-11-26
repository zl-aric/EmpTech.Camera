# 照相服务 (Photo Capture Service)

## 简介

照相服务用于控制和管理照相设备，提供相机初始化、连接、拍照、抓拍等功能。该服务支持真实设备和模拟模式，方便开发和测试。

## 功能特性

- 相机初始化和连接管理
- 照相流程控制（开始、停止拍照）
- 抓拍功能
- 支持真实设备和模拟模式
- 异步操作支持
- 流式数据处理

## 项目结构

```
EmpTech.DisPhotoCapture/
├── IPhotoCaptureService.cs        # 照相服务接口定义
├── PhotoCaptureService.cs         # 真实设备照相服务实现
├── PhotoCaptureMockService.cs     # 模拟照相服务实现
├── PhotoCaptureConstants.cs       # 照相服务相关常量定义
├── PhotoCaptureExtension.cs       # 服务扩展类
├── StartCaptureParam.cs           # 开始拍照参数类
└── README.md
```

## 核心组件

### IPhotoCaptureService 接口

[IPhotoCaptureService](IPhotoCaptureService.cs) 定义了照相服务的接口规范，包含以下方法：

- `InitAsync`: 初始化相机
- `OpenAsync`: 连接相机，返回视频流 URL
- `StartCaptureAsync`: 开始拍照，返回流式响应数据
- `StopCaptureAsync`: 停止拍照
- `TakePhotoAsync`: 抓拍

### PhotoCaptureService 实现

[PhotoCaptureService](PhotoCaptureService.cs) 是真实设备的照相服务实现，通过 DIS WebSocket 服务与设备通信。

### PhotoCaptureMockService 实现

[PhotoCaptureMockService](PhotoCaptureMockService.cs) 是模拟照相服务实现，用于开发和测试环境。该实现包含了完整的模拟逻辑，包括：
- HTTP 监听器用于模拟视频流
- WebSocket 连接管理
- 照相流程模拟
- 测试图片处理

### StartCaptureParam 参数类

[StartCaptureParam](StartCaptureParam.cs) 是开始拍照的参数类，包含以下属性：
- `PhotoType`: 照片类型
- `Language`: 提示信息和语音播放的语种

## 常量定义

[PhotoCaptureConstants](PhotoCaptureConstants.cs) 定义了照相服务相关常量：

- 服务键定义（MockKey、RealKey）
- 设备命令常量（InitCmd、OpenCmd、StartCaptureCmd、StopCmd、TakePhotoCmd）
- 设备名称（DeviceName）
- 通知类型常量（NotifyStartFinished、NotifyCaptureReady、NotifyButtonStatus、NotifyMessage、NotifyCameraClosed、CaptureFinish）

## 使用方法

### 注册服务

在 `Program.cs` 或 Startup 类中注册服务：

```csharp
services.AddPhotoCapture();
```

### 使用服务

通过依赖注入获取照相服务实例：

```csharp
public class MyService
{
    private readonly IPhotoCaptureService _photoCapture;

    public MyService(IServiceProvider serviceProvider)
    {
        var runtime = PeripheralDeviceRuntime.Real; // 或 PeripheralDeviceRuntime.Mock
        var serviceKey = PhotoCaptureConstants.GetServiceKey(runtime);
        _photoCapture = serviceProvider.GetKeyedService<IPhotoCaptureService>(serviceKey);
    }

    public async Task CapturePhotos()
    {
        // 初始化相机
        await _photoCapture.InitAsync();

        // 连接相机
        var videoUrl = await _photoCapture.OpenAsync();

        // 开始拍照
        var param = new StartCaptureParam 
        { 
            PhotoType = "IDCard", 
            Language = "zh" 
        };
        
        await foreach (var response in _photoCapture.StartCaptureAsync(param))
        {
            // 处理拍照过程中的各种响应
            if (response.IsFinished)
            {
                // 拍照完成，处理结果
                break;
            }
        }

        // 抓拍
        await _photoCapture.TakePhotoAsync();

        // 停止拍照
        await _photoCapture.StopCaptureAsync();
    }
}
```

## 依赖

- [EmpTech.DisService](../EmpTech.DisService) - DIS WebSocket 通信服务