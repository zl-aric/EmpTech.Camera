# EmpTech 核心库 (EmpTech Core Library)

## 简介

EmpTech 核心库提供了整个解决方案的基础组件和通用功能，包括配置管理、异常处理、分页查询、枚举扩展等核心功能模块。该库旨在为所有 EmpTech 项目提供统一的基础支持。

## 功能特性

- 配置管理：基于文件的配置选项加载与热更新
- 异常处理：统一的业务异常基类
- 分页查询：通用分页查询模型和扩展方法
- 枚举扩展：枚举描述和转换功能
- Lambda 表达式构建器：动态构建查询条件
- 配置扩展：运行时修改 appsettings.json 配置

## 项目结构

```
EmpTech.Core/
├── Enums/                  # 枚举类型定义
│   ├── PeripheralDeviceRuntime.cs  # 外设运行时模式（模拟/真实）
│   ├── PhotoTemplateType.cs        # 照片模板类型
│   └── SexType.cs                  # 性别类型
├── Exceptions/             # 异常处理
│   ├── EmpTechException.cs         # 业务异常基类
│   └── SkipException.cs            # 跳过异常
├── Extension/              # 扩展方法
│   ├── ConfigurationExtensions.cs  # 配置扩展方法
│   ├── EnumExtension.cs            # 枚举扩展方法
│   ├── ParameterRebinder.cs        # 参数重绑定器
│   ├── PredicateBuilder.cs         # 谓词构建器
│   └── WhereIfExtension.cs         # 条件查询扩展
├── Option/                 # 配置选项
│   ├── BaseOption.cs               # 配置选项基类
│   ├── ConfigurationReloadToken.cs # 配置重载令牌
│   ├── FileChangeTokenSource.cs    # 文件变更令牌源
│   └── OptionExtension.cs          # 配置选项扩展
├── Pagination/             # 分页查询
│   ├── Direction.cs                # 排序方向
│   ├── Order.cs                    # 排序规则
│   ├── Page.cs                     # 分页结果
│   ├── PageQuery.cs                # 分页查询参数
│   ├── PageQueryOrder.cs           # 分页查询排序
│   └── QueryableExtensions.cs      # 查询扩展方法
├── EmpTechGenericityResult.cs      # 泛型结果类
├── EmpTechResult.cs                # 结果类
└── EnumItem.cs                     # 枚举项
```

## 配置管理

### BaseOption 配置基类

所有配置选项都应继承自 [BaseOption<T>](Option/BaseOption.cs) 抽象类，该类提供了从 JSON 文件加载和保存配置的功能。

```csharp
public class MyOption : BaseOption<MyOption>
{
    public string Setting1 { get; set; } = "default";
    public int Setting2 { get; set; } = 100;
}
```

配置文件默认存储在 `Configs/` 目录下，文件名为配置类名加 `.json` 后缀。例如，上面的 `MyOption` 类对应的配置文件为 `Configs/MyOption.json`。

### 配置热更新

通过 [FileChangeTokenSource](Option/FileChangeTokenSource.cs) 和 [ConfigurationReloadToken](Option/ConfigurationReloadToken.cs) 实现配置文件变更监听，当配置文件发生变化时自动重新加载。

### 自动注册配置

使用 [AddAutoOptions](Option/OptionExtension.cs#L14-L33) 扩展方法可以自动扫描并注册所有继承自 `BaseOption<>` 的配置类：

```csharp
services.AddAutoOptions();
```

## 异常处理

### EmpTechException 业务异常基类

所有业务异常应继承自 [EmpTechException](Exceptions/EmpTechException.cs) 抽象类，该类强制要求提供错误码：

```csharp
public class MyBusinessException : EmpTechException
{
    public MyBusinessException(string errorCode, string message) 
        : base(errorCode, false, message)
    {
    }
}
```

## 分页查询

提供了一套完整的分页查询解决方案，包括分页参数、排序规则和查询扩展方法。

### 使用示例

```csharp
// 创建分页查询参数
var query = new PageQuery<MyParameter>
{
    PageIndex = 1,
    PageSize = 10,
    Parameter = new MyParameter { Name = "test" },
    Orders = new List<Order> { new Order(Direction.Asc, "Name") }
};

// 应用分页查询
var result = await dbContext.MyEntities
    .WhereIf(!string.IsNullOrEmpty(query.Parameter?.Name), x => x.Name.Contains(query.Parameter.Name))
    .ToPageAsync(query);
```

## 枚举扩展

提供枚举描述获取和转换功能：

```csharp
public enum MyEnum
{
    [Description("选项1")]
    Option1,
    [Description("选项2")]
    Option2
}

// 获取枚举描述
var description = MyEnum.Option1.GetDescription(); // "选项1"
```

## Lambda 表达式构建

通过 [PredicateBuilder](Extension/PredicateBuilder.cs) 可以动态构建复杂的查询条件：

```csharp
var predicate = PredicateBuilder.New<MyEntity>(true);
predicate = predicate.And(x => x.IsActive);
if (!string.IsNullOrEmpty(name))
{
    predicate = predicate.And(x => x.Name.Contains(name));
}

var result = dbContext.MyEntities.Where(predicate).ToList();
```

## 配置扩展

[ConfigurationExtensions](Extension/ConfigurationExtensions.cs) 提供了在运行时修改 `appsettings.json` 配置文件的功能：

```csharp
configuration.SetAndSaveJson("MySettings:Setting1", "new value");
```

## 依赖关系

该库被以下项目依赖：

- [EmpTech.Printer.DisEntrySlipPrint](../EmpTech.Printer.DisEntrySlipPrint) - 凭条打印机配置
- [EmpTech.Printer.DisA4Print](../EmpTech.Printer.DisA4Print) - A4打印机配置
- [EmpTech.Printer.DisPhotoPrint](../EmpTech.Printer.DisPhotoPrint) - 照片打印机配置

## 扩展性

该核心库设计为可扩展的，可以通过继承基类或实现接口来添加新的功能模块。