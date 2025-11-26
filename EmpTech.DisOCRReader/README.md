# OCR 读取服务 (OCR Reader Service)

## 简介

OCR 读取服务用于与 OCR 设备进行通信，提供证件信息读取功能。该服务支持真实设备和模拟模式，方便开发和测试。

## 功能特性

- OCR 设备连接管理
- 证件信息读取功能
- 支持真实设备和模拟模式
- 异步操作支持

## 项目结构

```
EmpTech.DisOCRReader/
├── IOCRReader.cs              # OCR 读取接口定义
├── OCRReader.cs               # 真实设备 OCR 读取实现
├── OCRMockReader.cs           # 模拟 OCR 读取实现
├── OCRConstants.cs            # OCR 相关常量定义
├── OCRExtension.cs            # 服务扩展类
└── README.md
```

## 核心组件

### IOCRReader 接口

[IOCRReader](IOCRReader.cs) 定义了 OCR 读取服务的接口规范，包含以下方法：

- `OpenAsync`: 打开 OCR 设备连接
- `ReadAsync`: 读取证件信息，返回 JObject 格式数据
- `StopAsync`: 停止 OCR 设备

### OCRReader 实现

[OCRReader](OCRReader.cs) 是真实设备的 OCR 读取实现，通过 DIS WebSocket 服务与设备通信。

### OCRMockReader 实现

[OCRMockReader](OCRMockReader.cs) 是模拟 OCR 读取实现，用于开发和测试环境，模拟读取过程和返回数据。

## 常量定义

[OCRConstants](OCRConstants.cs) 定义了 OCR 服务相关常量：

- 服务键定义（MockKey、RealKey）
- 设备命令常量（OpenCmd、ReadCmd、StopCmd）
- 设备名称（DeviceName）

## 使用方法

### 注册服务

在 `Program.cs` 或 Startup 类中注册服务：

```csharp
services.AddDisOCRReader();
```

### 使用服务

通过依赖注入获取 OCR 读取服务实例：

```csharp
public class MyService
{
    private readonly IOCRReader _ocrReader;

    public MyService(IServiceProvider serviceProvider)
    {
        var runtime = PeripheralDeviceRuntime.Real; // 或 PeripheralDeviceRuntime.Mock
        var serviceKey = OCRConstants.GetServiceKey(runtime);
        _ocrReader = serviceProvider.GetKeyedService<IOCRReader>(serviceKey);
    }

    public async Task ReadPassportInfo()
    {
        // 打开设备
        await _ocrReader.OpenAsync();

        // 读取证件信息
        var data = await _ocrReader.ReadAsync();

        // 处理读取到的数据
        if (data != null)
        {
            // 处理证件信息
        }

        // 停止设备
        await _ocrReader.StopAsync();
    }
}
```

## 依赖

- [EmpTech.DisService](../EmpTech.DisService) - DIS WebSocket 通信服务