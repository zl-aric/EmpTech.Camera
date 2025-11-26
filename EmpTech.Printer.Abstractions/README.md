# 打印机抽象层 (Printer Abstractions)

## 简介

打印机抽象层定义了所有打印机服务的通用接口和基础模型。该库提供了一套标准化的API，使得不同的打印机实现可以遵循统一的规范，便于系统集成和扩展。

## 功能特性

- 定义统一的打印机接口 [IPrinter](IPrinter.cs)
- 提供基础的打印模型 [ECLPrinterModel](BasePrinterModel.cs)
- 支持异步操作模式
- 跨平台兼容性设计

## 安装

该项目作为解决方案的一部分，通过 NuGet 包管理器引用或直接在解决方案中构建。

## 接口定义

### IPrinter 接口

[IPrinter](IPrinter.cs) 接口定义了所有打印机必须实现的标准方法：

- `OpenAsync`: 打开设备连接
- `StopAsync`: 停止设备并关闭连接
- `HealthCheckAsync`: 执行设备健康检查
- `PrintByEclAsync`: 根据ECL模板执行打印操作

### ECLPrinterModel 基础模型

[ECLPrinterModel](BasePrinterModel.cs) 是所有ECL打印任务的基础模型，包含一个 [CfgName](BasePrinterModel.cs#L11) 属性用于指定ECL模板路径。

## 使用方法

### 实现自定义打印机

要创建一个新的打印机实现，需要继承 [IPrinter](IPrinter.cs) 接口：

```csharp
public class CustomPrinter : IPrinter
{
    public async Task<(bool result, string errorCode)> HealthCheckAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        // 实现健康检查逻辑
        return (true, "");
    }

    public async Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        // 实现打开设备逻辑
        return true;
    }

    public async Task<bool> PrintByEclAsync(ECLPrinterModel model, int? timeout = null, CancellationToken cancellationToken = default)
    {
        // 实现打印逻辑
        return true;
    }

    public async Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default)
    {
        // 实现停止设备逻辑
        return true;
    }
}
```

### 在服务中使用

```csharp
public class PrintService
{
    private readonly IPrinter _printer;

    public PrintService(IPrinter printer)
    {
        _printer = printer;
    }

    public async Task<bool> PrintDocument(string templatePath)
    {
        var model = new ECLPrinterModel { CfgName = templatePath };
        return await _printer.PrintByEclAsync(model);
    }
}
```

## 项目结构

```
EmpTech.Printer.Abstractions/
├── IPrinter.cs           # 打印机接口定义
├── BasePrinterModel.cs   # 基础打印模型
├── EmpTech.Printer.Abstractions.csproj
└── README.md
```

## 依赖关系

该库被以下项目依赖：

- [EmpTech.Printer.DisEntrySlipPrint](../EmpTech.Printer.DisEntrySlipPrint) - 凭条打印机实现
- [EmpTech.Printer.DisA4Print](../EmpTech.Printer.DisA4Print) - A4打印机实现
- [EmpTech.Printer.DisPhotoPrint](../EmpTech.Printer.DisPhotoPrint) - 照片打印机实现

## 扩展性

该抽象层设计支持轻松添加新的打印机类型。只需实现 [IPrinter](IPrinter.cs) 接口并遵循约定即可快速集成到现有系统中。