# 业务服务层 (Business Service Layer)

## 简介

业务服务层包含应用程序的核心业务逻辑，提供数据访问服务、业务流程管理、统计分析等功能。该层基于依赖注入模式设计，支持不同的生命周期管理。

## 功能特性

- 业务流程管理
- 数据记录服务
- 统计分析功能
- 工作流数据管理
- 自动化的服务注册和生命周期管理

## 项目结构

```
EmpTech.Camera.Service/
├── Extensions/                    # 扩展方法
│   └── ServiceCollectionExtensions.cs # 服务注册扩展
├── Lifetime/                      # 生命周期接口定义
│   ├── IScopedService.cs          # 作用域服务接口
│   ├── ISingletonService.cs       # 单例服务接口
│   └── ITransientService.cs       # 瞬态服务接口
├── Logic/                         # 业务逻辑服务
│   ├── BusinessFlowService.cs     # 业务流程服务
│   ├── BusinessNoRecordService.cs # 业务编号记录服务
│   ├── StatisticsService.cs       # 统计服务
│   └── TakePhotoRecordService.cs  # 拍照记录服务
├── WorkFlow/                      # 工作流相关
│   ├── FlowData.cs                # 流程数据
│   └── PhotoItem.cs               # 照片项
└── README.md
```

## 核心组件

### 生命周期管理

1. [IScopedService](Lifetime/IScopedService.cs) - 作用域服务接口
2. [ISingletonService](Lifetime/ISingletonService.cs) - 单例服务接口
3. [ITransientService](Lifetime/ITransientService.cs) - 瞬态服务接口

### 业务逻辑服务

1. [BusinessFlowService](Logic/BusinessFlowService.cs) - 业务流程服务，管理完整的业务流程生命周期
   - 开始/结束流程
   - 取消流程
   - 流程失败处理
   - 页面访问记录
   - 事件记录

2. [BusinessNoRecordService](Logic/BusinessNoRecordService.cs) - 业务编号记录服务，生成和管理业务流水号

3. [TakePhotoRecordService](Logic/TakePhotoRecordService.cs) - 拍照记录服务，管理拍照成功记录和查询

4. [StatisticsService](Logic/StatisticsService.cs) - 统计服务，提供业务数据统计和分析功能
   - 聚合统计数据
   - 流程统计
   - 页面访问统计
   - 事件统计

### 工作流数据

1. [FlowData](WorkFlow/FlowData.cs) - 流程数据，包含当前流程的所有相关信息
   - 业务编号管理
   - 认证方式和业务类型
   - 用户信息（姓名、证件号等）
   - 照片数据管理

2. [PhotoItem](WorkFlow/PhotoItem.cs) - 照片项，表示单张照片的相关信息
   - 照片路径管理
   - 验证状态
   - 选择状态

## 使用方法

### 注册服务

在 `Program.cs` 或 Startup 类中注册服务：

```csharp
services.AddServiceModule();
```

### 使用业务服务

通过依赖注入获取业务服务：

```csharp
public class MyService
{
    private readonly BusinessFlowService _businessFlowService;

    public MyService(BusinessFlowService businessFlowService)
    {
        _businessFlowService = businessFlowService;
    }

    public async Task StartBusinessFlow()
    {
        var flowId = await _businessFlowService.StartFlowAsync(AuthType.AuthByScanIdCard, BusinessType.ExitAndEntry);
        // 使用 flowId 进行后续操作
    }
}
```

### 工作流数据使用

```csharp
public class MyViewModel
{
    private readonly FlowData _flowData;

    public MyViewModel(FlowData flowData)
    {
        _flowData = flowData;
    }

    public void SetUserInfo(string name, string idNumber)
    {
        _flowData.Name = name;
        _flowData.No = idNumber;
    }
}
```

## 依赖

- [EmpTech.Camera.Data](../EmpTech.Camera.Data) - 数据访问层
- Microsoft.Extensions.DependencyInjection