# 照片打印机服务 (Photo Printer Service)

## 简介

照片打印机服务是用于控制和操作照片打印机的模块。该服务提供了打开设备、打印照片、健康检查和停止设备等功能，支持真实设备和模拟模式。

## 功能特性

- 设备打开/关闭控制
- 照片打印功能（基于ECL模板）
- 设备健康检查（部分实现）
- 支持真实设备和模拟模式
- 基于配置文件的工位号设置

## 安装

该项目作为解决方案的一部分，通过 NuGet 包管理器引用或直接在解决方案中构建。

## 配置

照片打印机使用 [EmpTech.Core](../EmpTech.Core) 库中的配置管理功能。配置文件位于 `Configs/` 目录下，文件名为 `PhotoPrinterOption.json`。

默认配置内容如下：

```json
{
  "Station": "01"
}
```

- `Station`: 照片打印机工位号，默认值为 "01"

配置文件支持热更新，当文件内容发生变化时会自动重新加载。

## 使用方法

### 注册服务

在 `Program.cs` 或 Startup 类中注册服务：

```csharp
services.AddPhotoPrinter();
```

### 使用服务

通过依赖注入获取打印机实例：

```csharp
public class MyService
{
    private readonly IPrinter _photoPrinter;

    public MyService(IServiceProvider serviceProvider)
    {
        var runtime = PeripheralDeviceRuntime.Real; // 或 PeripheralDeviceRuntime.Mock
        var serviceKey = PhotoPrinterConstants.GetPhotoServiceKey(runtime);
        _photoPrinter = serviceProvider.GetKeyedService<IPrinter>(serviceKey);
    }

    public async Task PrintPhoto()
    {
        // 打开设备
        await _photoPrinter.OpenAsync();

        // 执行打印
        var model = new ECLPrinterModel { CfgName = "path/to/template.ecl" };
        await _photoPrinter.PrintByEclAsync(model);

        // 关闭设备
        await _photoPrinter.StopAsync();
    }
}
```

## 接口说明

该服务实现了 [IPrinter](../EmpTech.Printer.Abstractions/IPrinter.cs) 接口，包含以下主要方法：

- `OpenAsync`: 打开设备
- `PrintByEclAsync`: 根据ECL模板执行打印
- `HealthCheckAsync`: 执行设备健康检查（当前未完全实现）
- `StopAsync`: 停止设备

## 项目结构

```
EmpTech.Printer.DisPhotoPrint/
├── PhotoPrinter.cs          # 真实设备打印机实现
├── PhotoMockPrinter.cs      # 模拟打印机实现
├── PhotoPrinterOption.cs    # 配置选项类
├── PhotoPrinterConstants.cs # 常量定义
├── PhotoPrinterExtension.cs # 服务扩展类
└── README.md
```

## 依赖

- [EmpTech.Printer.Abstractions](../EmpTech.Printer.Abstractions) - 打印机抽象接口定义
- [EmpTech.DisService](../EmpTech.DisService) - DIS WebSocket 通信服务
- [EmpTech.Core](../EmpTech.Core) - 核心配置管理功能