# 数据访问层 (Data Access Layer)

## 简介

数据访问层负责管理应用程序的数据持久化操作，基于 Entity Framework Core 实现。该层提供了数据实体定义、数据库上下文配置、实体映射配置以及数据访问扩展功能。

## 功能特性

- 基于 Entity Framework Core 的 ORM 实现
- SQLite 数据库支持
- 数据实体基类和配置基类
- 自动化的实体映射配置
- 数据库迁移支持
- 种子数据初始化

## 项目结构

```
EmpTech.Camera.Data/
├── Base/                          # 基础类定义
│   ├── BaseEntity.cs              # 实体基类
│   └── BaseEntityTypeConfiguration.cs # 实体配置基类
├── Configurations/                # 实体映射配置
│   ├── BusinessFlowCfg.cs         # 业务流程配置
│   ├── BusinessNoRecordCfg.cs     # 业务编号记录配置
│   ├── PageEventCfg.cs            # 页面事件配置
│   ├── PageVisitCfg.cs            # 页面访问配置
│   └── TakePhotoRecordCfg.cs      # 拍照记录配置
├── Entities/                      # 数据实体定义
│   ├── BusinessFlow.cs            # 业务流程实体
│   ├── BusinessNoRecord.cs        # 业务编号记录实体
│   ├── PageEvent.cs               # 页面事件实体
│   ├── PageVisit.cs               # 页面访问实体
│   └── TakePhotoRecord.cs         # 拍照记录实体
├── Enums/                         # 枚举类型定义
│   ├── AuthType.cs                # 认证方式枚举
│   ├── BusinessType.cs            # 业务类型枚举
│   ├── EventState.cs              # 事件状态枚举
│   └── FlowStates.cs              # 流程状态枚举
├── Extensions/                    # 扩展方法
│   └── DatabaseExtension.cs       # 数据库扩展
├── Migrations/                    # 数据库迁移文件
├── EmpTechDbContext.cs            # 数据库上下文
├── EmpTechDbContextFactory.cs     # 设计时数据库上下文工厂
├── EmpTechDbInitializer.cs        # 数据库初始化器
└── README.md
```

## 核心组件

### 数据实体

1. [BusinessFlow](Entities/BusinessFlow.cs) - 业务流程实体，记录完整的业务处理流程
2. [PageVisit](Entities/PageVisit.cs) - 页面访问实体，记录用户在各页面的停留情况
3. [PageEvent](Entities/PageEvent.cs) - 页面事件实体，记录页面内具体事件的执行情况
4. [TakePhotoRecord](Entities/TakePhotoRecord.cs) - 拍照记录实体，记录拍照成功的操作
5. [BusinessNoRecord](Entities/BusinessNoRecord.cs) - 业务编号记录实体，用于生成业务流水号

### 枚举类型

1. [AuthType](Enums/AuthType.cs) - 认证方式枚举（身份证扫描、护照输入等）
2. [BusinessType](Enums/BusinessType.cs) - 业务类型枚举（出入境、身份证等）
3. [EventState](Enums/EventState.cs) - 事件状态枚举（进行中、成功、失败等）
4. [FlowStates](Enums/FlowStates.cs) - 流程状态枚举（进行中、完成、取消等）

### 基础类

1. [BaseEntity](Base/BaseEntity.cs) - 所有实体的基类，包含 Id、InvalidState、CreateTime 等通用属性
2. [BaseEntityTypeConfiguration](Base/BaseEntityTypeConfiguration.cs) - 实体配置的基类，统一配置主键、注释等

### 数据库上下文

1. [EmpTechDbContext](EmpTechDbContext.cs) - 主数据库上下文，定义所有 DbSet 并配置实体映射
2. [EmpTechDbContextFactory](EmpTechDbContextFactory.cs) - 设计时数据库上下文工厂，用于迁移操作
3. [EmpTechDbInitializer](EmpTechDbInitializer.cs) - 数据库初始化器，用于种子数据初始化

## 使用方法

### 注册数据服务

在 `Program.cs` 或 Startup 类中注册数据服务：

```csharp
services.AddDatabaseModule();
```

### 数据库迁移

使用 Entity Framework Core 的 CLI 工具进行数据库迁移：

```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

### 使用数据库上下文

通过依赖注入获取数据库上下文：

```csharp
public class MyService
{
    private readonly IDbContextFactory<EmpTechDbContext> _contextFactory;

    public MyService(IDbContextFactory<EmpTechDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task DoSomething()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        // 执行数据库操作
    }
}
```

## 依赖

- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.Sqlite
- Microsoft.Extensions.Configuration