# 航信 WebService 服务 (HX WebService Service)

## 简介

航信 WebService 服务用于与航信系统进行通信，提供证书获取、业务编号生成、照片上传等功能。该服务支持真实服务和模拟模式，方便开发和测试。

## 功能特性

- 航信证书获取
- 业务编号生成
- 照片上传功能
- Session 管理（支持证书和账号密码两种方式）
- 支持真实服务和模拟模式
- 内存缓存优化
- 异常处理和日志记录

## 项目结构

```
EmpTech.HXWebService/
├── IHXWebService.cs               # 航信 WebService 接口
├── HXWebServiceWrapper.cs         # 真实航信 WebService 实现
├── HXMockWebService.cs            # 模拟航信 WebService 实现
├── HXWebServiceOption.cs          # 航信服务配置选项
├── HXWebServiceExtension.cs       # 服务扩展类
├── HXWebServiceConstants.cs       # 常量定义
├── HXGetSessionType.cs            # Session 获取方式枚举
├── PhotoUploadModel.cs            # 照片上传模型
├── HXRequestException.cs          # 航信请求异常
├── HXGetCertException.cs          # 证书获取异常
├── ErrorCodeUnity.cs              # 错误码定义
└── README.md
```

## 核心组件

### IHXWebService 接口

[IHXWebService](IHXWebService.cs) 定义了航信 WebService 的接口规范，包含以下方法：

- `GetCertAsync`: 获取航信证书
- `GetBusinessNoAsync`: 获取业务编号
- `SavePaperPhotoAsync`: 保存纸质照片
- `UnimethodAsync`: 通用方法调用

### HXWebServiceWrapper 实现

[HXWebServiceWrapper](HXWebServiceWrapper.cs) 是真实航信 WebService 的实现，通过 SOAP 协议与航信系统通信。

主要功能：
- 证书获取和 Session 管理
- 业务编号生成
- 照片上传
- 通用 SOAP 方法调用
- 内存缓存优化 SessionId
- 异常处理和日志记录

### HXMockWebService 实现

[HXMockWebService](HXMockWebService.cs) 是模拟航信 WebService 的实现，用于开发和测试环境。

### 配置选项

[HXWebServiceOption](HXWebServiceOption.cs) 定义了航信服务的配置选项：

- `Url`: 航信服务地址
- `Timeout`: 超时时间
- `SessionType`: Session 获取方式（证书或账号密码）
- `SessionIdTimeout`: Session 超时时间
- `CertStartPath`: 探针启动路径
- `CertUrl`: 证书获取 URL
- `UserName`: 用户名
- `Password`: 密码
- `MasterUploadEnabled`: 母片是否上传

### 异常处理

1. [HXRequestException](HXRequestException.cs): 航信 SOAP 调用异常
2. [HXGetCertException](HXGetCertException.cs): 证书获取异常

## 使用方法

### 注册服务

在 `Program.cs` 或 Startup 类中注册服务：

```csharp
services.AddHXWebService();
```

### 使用服务

通过依赖注入获取航信 WebService 实例：

```csharp
public class MyService
{
    private readonly IHXWebService _hxWebService;

    public MyService(IServiceProvider serviceProvider)
    {
        var runtime = PeripheralDeviceRuntime.Real; // 或 PeripheralDeviceRuntime.Mock
        var serviceKey = HXWebServiceConstants.GetServiceKey(runtime);
        _hxWebService = serviceProvider.GetKeyedService<IHXWebService>(serviceKey);
    }

    public async Task<string> GetBusinessNo()
    {
        // 获取业务编号
        var businessNo = await _hxWebService.GetBusinessNoAsync("P", "1101");
        return businessNo;
    }

    public async Task UploadPhoto()
    {
        // 上传照片
        var model = new PhotoUploadModel
        {
            BusinessNo = "P11010001",
            Content = "base64_encoded_image_content",
            SysName = "CameraSystem",
            OriginalContent = "base64_encoded_original_image_content",
            MandatoryPassed = false
        };
        
        await _hxWebService.SavePaperPhotoAsync(model);
    }
}
```

## 依赖

- Microsoft.Extensions.Caching.Memory
- Microsoft.Extensions.Logging
- Microsoft.Extensions.Options
- Newtonsoft.Json
- System.Xml.Linq