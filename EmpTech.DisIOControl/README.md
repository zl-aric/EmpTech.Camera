# IO 控制服务 (IO Control Service)

## 简介

IO 控制服务用于管理输入输出设备，特别是 LED 灯的控制。该服务提供了对 LED 灯的多种控制操作，包括开关、闪烁、亮度调节等。服务支持真实设备和模拟模式，方便开发和测试。

## 功能特性

- LED 灯状态获取
- LED 灯开关控制
- LED 灯闪烁控制
- LED 灯亮度调节
- 支持真实设备和模拟模式
- 异步操作支持

## 项目结构

```
EmpTech.DisIOControl/
├── IIOControl.cs              # IO 控制接口定义
├── IOControl.cs               # 真实设备 IO 控制实现
├── IOMockControl.cs           # 模拟 IO 控制实现
├── IOControlConstants.cs      # IO 控制相关常量定义
├── IOControlExtension.cs      # 服务扩展类
├── LedParam.cs                # LED 参数基类
├── LedBrightnessParam.cs      # LED 亮度参数类
├── LedOperationParam.cs       # LED 操作参数类
├── LedOperationModel.cs       # LED 操作模型
├── LedBLinkModel.cs           # LED 闪烁模型
├── LedStatusModel.cs          # LED 状态模型
├── LedStatusType.cs           # LED 状态枚举
└── README.md
```

## 核心组件

### IIOControl 接口

[IIOControl](IIOControl.cs) 定义了 IO 控制服务的接口规范，包含以下方法：

- `GetLedStatusAsync`: 获取 LED 灯状态
- `BlinkLedAsync`: 闪烁 LED 灯
- `OpenLedAsync`: 打开 LED 灯
- `CloseLedAsync`: 关闭 LED 灯
- `IncreaseBrightnessLedAsync`: 增加 LED 灯亮度
- `DecreaseBrightnessLedAsync`: 减少 LED 灯亮度

### IOControl 实现

[IOControl](IOControl.cs) 是真实设备的 IO 控制实现，通过 DIS WebSocket 服务与设备通信。

### IOMockControl 实现

[IOMockControl](IOMockControl.cs) 是模拟 IO 控制实现，用于开发和测试环境。

### 模型类

1. [LedOperationModel](LedOperationModel.cs): LED 操作模型，包含索引和亮度属性
2. [LedBLinkModel](LedBLinkModel.cs): LED 闪烁模型，继承自 LedOperationModel，增加闪烁时间和次数属性
3. [LedStatusModel](LedStatusModel.cs): LED 状态模型，包含索引、亮度和状态属性
4. [LedStatusType](LedStatusType.cs): LED 状态枚举（Closed、Opened、Blinking）

### 参数类

1. [LedParam](LedParam.cs): LED 参数基类
2. [LedBrightnessParam](LedBrightnessParam.cs): LED 亮度参数类，继承自 LedParam
3. [LedOperationParam](LedOperationParam.cs): LED 操作参数类，继承自 LedBrightnessParam

## 常量定义

[IOControlConstants](IOControlConstants.cs) 定义了 IO 控制服务相关常量：

- 服务键定义（MockKey、RealKey）
- 设备命令常量（OpenCmd、OpLedCmd、GetLedCmd、IncreaseBrightnessCmd、DecreaseBrightnessCmd）
- 设备名称（DeviceName）

## 使用方法

### 注册服务

在 `Program.cs` 或 Startup 类中注册服务：

```csharp
services.AddDisIOControl();
```

### 使用服务

通过依赖注入获取 IO 控制服务实例：

```csharp
public class MyService
{
    private readonly IIOControl _ioControl;

    public MyService(IServiceProvider serviceProvider)
    {
        var runtime = PeripheralDeviceRuntime.Real; // 或 PeripheralDeviceRuntime.Mock
        var serviceKey = IOControlConstants.GetServiceKey(runtime);
        _ioControl = serviceProvider.GetKeyedService<IIOControl>(serviceKey);
    }

    public async Task ControlLED()
    {
        // 打开 LED 灯
        var openModels = new List<LedOperationModel>
        {
            new LedOperationModel { Index = 1, Brightness = 500 }
        };
        await _ioControl.OpenLedAsync(openModels);

        // 闪烁 LED 灯
        var blinkModels = new List<LedBLinkModel>
        {
            new LedBLinkModel { Index = 1, Brightness = 500, BlinkTime = 1000, BlinkTimes = 5 }
        };
        await _ioControl.BlinkLedAsync(blinkModels);

        // 获取 LED 状态
        var status = await _ioControl.GetLedStatusAsync(1);

        // 关闭 LED 灯
        var closeModels = new List<LedOperationModel>
        {
            new LedOperationModel { Index = 1 }
        };
        await _ioControl.CloseLedAsync(closeModels);
    }
}
```

## 依赖

- [EmpTech.DisService](../EmpTech.DisService) - DIS WebSocket 通信服务