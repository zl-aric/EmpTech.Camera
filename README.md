# 照相机应用程序 (Camera Application)

## 简介

照相机应用程序是一个基于 .NET 和 Avalonia UI 的跨平台拍照应用，主要用于证件照片拍摄和处理。该应用集成了多种硬件设备控制功能，包括身份证读取、护照扫描、IO控制和照片拍摄等。

## 功能特性

- 证件照片拍摄和处理
- 身份证和护照信息读取
- IO设备控制（LED灯等）
- 打印机集成（照片打印、凭条打印等）
- 航信系统集成
- 许可证验证
- 数据统计和分析
- 跨平台支持 (Windows-x64, Linux-x64)

## 技术栈

- .NET 68.0
- Avalonia UI
- Entity Framework Core (SQLite)
- MVVM 设计模式

## 项目结构

```
EmpTech.Camera.App/
├── EmpTech.Audio/                 # 音频服务
├── EmpTech.Camera.App/            # 主应用程序
├── EmpTech.Camera.Data/           # 数据访问层
├── EmpTech.Camera.Service/        # 业务服务层
├── EmpTech.Camera.Utils/          # 工具类库
├── EmpTech.Core/                  # 核心类库
├── EmpTech.DisIDCardReader/       # 身份证读取服务
├── EmpTech.DisIOControl/          # IO控制服务
├── EmpTech.DisOCRReader/          # OCR读取服务
├── EmpTech.DisPhotoCapture/       # 照片拍摄服务
├── EmpTech.DisService/            # DIS通信服务
├── EmpTech.HXWebService/          # 航信Web服务
├── EmpTech.LicenseVerification/   # 许可证验证服务
├── EmpTech.ManualCheck.ChengDu/   # 手动检查服务
├── EmpTech.Printer.Abstractions/  # 打印机抽象层
├── EmpTech.Printer.DisA4Print/    # A4打印机服务
├── EmpTech.Printer.DisEntrySlipPrint/ # 凭条打印机服务
└── EmpTech.Printer.DisPhotoPrint/ # 照片打印机服务
```

## 快速开始

1. 确保已安装 .NET 6.0 SDK
2. 克隆项目代码
3. 在项目根目录运行 `dotnet build` 编译项目
4. 运行应用程序

## 跨平台支持

- Windows-x64
- Linux-x64

## 依赖

- .NET 6.0 或更高版本
- Avalonia UI 框架