# 许可证验证服务 (License Verification Service)

## 简介

许可证验证服务用于验证应用程序的许可证文件，确保软件在授权环境下运行。该服务通过调用本地 DLL 库来解析和验证许可证文件。

## 功能特性

- 许可证文件验证
- 自动搜索和验证 .lic 文件
- 支持多线程并行验证
- 日志记录和错误处理
- 依赖注入支持

## 平台支持

该服务支持以下平台：
- Windows-x64
- Linux-x64

## 项目结构

```
EmpTech.LicenseVerification/
├── Extensions/                            # 扩展方法
│   └── LicenseVerificationExtensions.cs   # 服务注册扩展
├── ILicenseValidator.cs                   # 许可证验证接口
├── LicenseParserLibWrapper.cs             # 许可证解析库包装器
└── README.md
```

## 核心组件

### ILicenseValidator 接口

[ILicenseValidator](ILicenseValidator.cs) 定义了许可证验证的接口规范，包含以下方法：

- `ValidateLicenseFile`: 验证许可证文件

### LicenseParserLibWrapper 实现

[LicenseParserLibWrapper](LicenseParserLibWrapper.cs) 是许可证验证的具体实现，通过 P/Invoke 调用本地 DLL 库进行许可证解析和验证。

主要功能：
- 自动搜索当前目录下的所有 .lic 文件
- 按最后写入时间倒序排序（最新的在前）
- 验证通过一个即可返回成功
- 提供进度回调和日志记录

### 扩展方法

[LicenseVerificationExtensions](Extensions/LicenseVerificationExtensions.cs) 提供了服务注册的扩展方法：

```csharp
services.AddLicenseVerification();
```

## 使用方法

### 注册服务

在 `Program.cs` 或 Startup 类中注册服务：

```csharp
services.AddLicenseVerification();
```

### 使用许可证验证服务

通过依赖注入获取许可证验证服务实例：

```csharp
public class MyService
{
    private readonly ILicenseValidator _licenseValidator;

    public MyService(ILicenseValidator licenseValidator)
    {
        _licenseValidator = licenseValidator;
    }

    public bool ValidateLicense()
    {
        // 验证许可证文件，使用默认的4个并行线程
        return _licenseValidator.ValidateLicenseFile();
        
        // 或者指定并行线程数
        // return _licenseValidator.ValidateLicenseFile(8);
    }
}
```

## 依赖

- Microsoft.Extensions.Logging
- System.Runtime.InteropServices