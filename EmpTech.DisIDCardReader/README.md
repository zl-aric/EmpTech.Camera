# 身份证读取服务 (ID Card Reader Service)

## 简介

身份证读取服务用于与身份证读卡器设备进行通信，提供身份证信息读取功能。该服务支持真实设备和模拟模式，方便开发和测试。

## 功能特性

- 身份证读卡器设备连接管理
- 身份证信息读取功能
- 支持真实设备和模拟模式
- 异步操作支持
- 身份证信息实体化处理

## 项目结构

```
EmpTech.DisIDCardReader/
├── IIdCardReader.cs           # 身份证读取接口定义
├── IdCardReader.cs            # 真实设备身份证读取实现
├── IdCardMockReader.cs        # 模拟身份证读取实现
├── IdCardConstants.cs         # 身份证读取相关常量定义
├── IdCardEntity.cs            # 身份证信息实体类
├── IDCardExtension.cs         # 服务扩展类
└── README.md
```

## 核心组件

### IIdCardReader 接口

[IIdCardReader](IIdCardReader.cs) 定义了身份证读取服务的接口规范，包含以下方法：

- `OpenAsync`: 打开身份证读卡器设备连接
- `ReadAsync`: 读取身份证信息，返回 [IdCardEntity](IdCardEntity.cs) 实体
- `CloseAsync`: 关闭身份证读卡器设备
- `StopAsync`: 停止身份证读卡器设备

### IdCardReader 实现

[IdCardReader](IdCardReader.cs) 是真实设备的身份证读取实现，通过 DIS WebSocket 服务与设备通信。

### IdCardMockReader 实现

[IdCardMockReader](IdCardMockReader.cs) 是模拟身份证读取实现，用于开发和测试环境，模拟读取过程和返回数据。

### IdCardEntity 实体类

[IdCardEntity](IdCardEntity.cs) 是身份证信息的实体类，包含以下属性：

- `No`: 身份证号码
- `Name`: 姓名
- `Sex`: 性别
- `Nation`: 民族
- `Department`: 签发机关
- `Address`: 地址
- `IssueDate`: 签发日期
- `ExpiryDate`: 有效期
- `BirthDate`: 出生日期

## 常量定义

[IdCardConstants](IdCardConstants.cs) 定义了身份证读取服务相关常量：

- 服务键定义（MockKey、RealKey）
- 设备命令常量（OpenCmd、CloseCmd、ReadCmd、StopCmd）
- 设备名称（DeviceName）

## 使用方法

### 注册服务

在 `Program.cs` 或 Startup 类中注册服务：

```csharp
services.AddDisIdCardReader();
```

### 使用服务

通过依赖注入获取身份证读取服务实例：

```csharp
public class MyService
{
    private readonly IIdCardReader _idCardReader;

    public MyService(IServiceProvider serviceProvider)
    {
        var runtime = PeripheralDeviceRuntime.Real; // 或 PeripheralDeviceRuntime.Mock
        var serviceKey = IdCardConstants.GetServiceKey(runtime);
        _idCardReader = serviceProvider.GetKeyedService<IIdCardReader>(serviceKey);
    }

    public async Task ReadIdCardInfo()
    {
        // 打开设备
        await _idCardReader.OpenAsync();

        // 读取身份证信息
        var idCard = await _idCardReader.ReadAsync();

        // 处理读取到的数据
        if (idCard != null)
        {
            Console.WriteLine($"姓名: {idCard.Name}");
            Console.WriteLine($"身份证号: {idCard.No}");
            Console.WriteLine($"性别: {idCard.Sex}");
            // 处理其他信息...
        }

        // 关闭设备
        await _idCardReader.CloseAsync();

        // 停止设备
        await _idCardReader.StopAsync();
    }
}
```

## 依赖

- [EmpTech.DisService](../EmpTech.DisService) - DIS WebSocket 通信服务
- [EmpTech.Core](../EmpTech.Core) - 核心枚举类型（SexType）