# 照相机主应用程序 (Camera Main Application)

## 简介

照相机主应用程序是整个系统的用户界面和核心业务逻辑实现部分，基于 Avalonia UI 框架开发，采用 MVVM 设计模式。该应用负责协调各个设备服务和业务逻辑，提供完整的用户交互体验。

## 功能特性

- 用户界面交互
- 业务流程控制
- 设备服务集成
- 多语言支持
- 设置管理
- 异常处理
- 导航管理
- 音频提示播放
- 对话框管理
- 日志记录和追踪

## 系统架构图

```mermaid
graph TD
    A[用户界面层] --> B[ViewModel层]
    B --> C[业务服务层]
    C --> D[数据访问层]
    B --> E[其他服务]
    B --> F[外设服务]
    D --> G[SQLite数据库]
    E --> H[航信WebService]
    E --> I[许可证验证服务]
    E --> J[音频服务]
    F --> K[身份证读卡器]
    F --> L[护照OCR识别]
    F --> M[照相设备]
    F --> N[IO控制设备]
    F --> O[打印机设备]
    K --> P[DIS通信服务]
    L --> P[DIS通信服务]
    M --> P[DIS通信服务]
    N --> P[DIS通信服务]
    O --> P[DIS通信服务]
```

### 架构说明

1. **用户界面层**: 负责展示用户界面和接收用户输入，基于 Avalonia UI 框架实现
2. **ViewModel层**: 实现 MVVM 模式中的 ViewModel 部分，处理界面逻辑和数据转换
3. **业务服务层**: 实现核心业务逻辑，协调数据访问层、外部服务层和设备服务层
4. **数据访问层**: 负责数据持久化操作，基于 Entity Framework Core 实现
5. **其他服务层**: 与外部系统交互的服务，包括航信WebService、许可证验证服务、音频服务等
6. **设备服务层**: 与本地硬件设备交互的服务，包括身份证读卡器、护照OCR识别、照相设备、IO控制设备、打印机设备等
7. **SQLite数据库**: 系统的主要数据存储
8. **外部系统**: 航信WebService、许可证验证服务、音频服务等外部依赖
9. **硬件设备**: 身份证读卡器、护照OCR识别、照相设备、IO控制设备、打印机设备等硬件组件

## 技术架构

### 核心框架
- **Avalonia UI**: 跨平台UI框架，用于构建用户界面
- **MVVM模式**: Model-View-ViewModel架构模式，实现界面与逻辑分离
- **依赖注入**: Microsoft.Extensions.DependencyInjection，管理组件生命周期

### 数据管理
- **Entity Framework Core**: ORM框架，用于数据访问
- **SQLite**: 嵌入式数据库，存储业务数据

### 通信机制
- **DIS WebSocket**: 与硬件设备通信的WebSocket中间件
- **HTTP Client**: 与外部Web服务通信

### 系统服务
- **Serilog**: 日志记录框架
- **OpenTelemetry**: 分布式追踪
- **Polly**: 弹性处理和重试机制

## 项目结构

```
EmpTech.Camera.App/
├── Audio/                 # 音频资源
├── Controls/              # 自定义控件
├── Converters/            # 数据转换器
├── Dialogs/               # 对话框服务
├── Enums/                 # 枚举类型
├── Exceptions/            # 异常定义
├── Extensions/            # 扩展方法
├── Layout/                # 布局组件
├── Localization/          # 多语言支持
├── Models/                # 数据模型
├── Navigation/            # 导航服务
├── Print/                 # 打印模型
├── Settings/              # 设置管理
├── Timer/                 # 计时器服务
├── Trace/                 # 跟踪扩展
├── ViewModels/            # 视图模型
├── Views/                 # 视图界面
├── App.axaml.cs           # 应用程序入口
└── Program.cs             # 程序启动类
```

## 核心组件

### 应用程序入口

1. [App.axaml.cs](App.axaml.cs) - 应用程序主类，负责依赖注入容器的初始化和服务注册
2. [Program.cs](Program.cs) - 程序启动类，配置应用程序的主机环境

### 依赖注入和生命周期管理

1. [ServiceCollectionExtensions.cs](Extensions/ServiceCollectionExtensions.cs) - 服务注册扩展类，集中管理所有服务的注册
2. 通过 Microsoft.Extensions.DependencyInjection 实现依赖注入
3. 支持 Scoped、Singleton 和 Transient 三种生命周期

### ViewModel 层

1. [ViewModelBase.cs](ViewModels/ViewModelBase.cs) - 所有 ViewModel 的基类，提供基础功能：
   - 导航支持
   - 对话框服务集成
   - 多语言支持
   - 音频服务集成
   - 日志记录
   - 页面生命周期管理
   - 业务服务集成

2. [MainWindowViewModel.cs](ViewModels/MainWindowViewModel.cs) - 主窗口 ViewModel，负责整体应用流程控制

### View 层

1. [MianWindowView.axaml.cs](Views/MianWindowView.axaml.cs) - 主窗口视图
2. 使用 Avalonia UI 框架构建用户界面
3. 采用 MVVM 模式实现数据绑定和命令绑定

### 导航服务

1. [INavigationService.cs](Navigation/INavigationService.cs) - 导航服务接口
2. [NavigationService.cs](Navigation/NavigationService.cs) - 导航服务实现，负责页面跳转和流程管理：
   - 页面栈管理
   - 流程生命周期控制
   - 页面缓存管理
   - 活动追踪集成

## 开发规范

### ViewModel 规范

1. 所有 ViewModel 必须继承自 [ViewModelBase](ViewModels/ViewModelBase.cs)
2. 使用属性通知机制实现数据绑定
3. 业务逻辑应封装在服务层，ViewModel 只负责界面逻辑
4. 异步操作应使用 async/await 模式
5. 命令应使用 RelayCommand 或相关实现
6. 页面生命周期方法：
   - `OnLoaded()` - 页面加载时执行
   - `OnPageClosingAsync()` - 页面关闭前执行
   - `OnPrevStep()` - 上一步操作
   - `OnNextStep()` - 下一步操作
   - `OnManualCancel()` - 手动取消操作
   - `OnAutoCancel()` - 自动取消操作

### View 规范

1. 使用动态绑定 `{Binding XXX}` 而不是静态绑定 `{x:Static lang:Resources.XXX}`
2. 在 DataTemplate 中使用 `$parent` 绑定到父级 ViewModel 属性
3. 多语言文本使用标记扩展方式实现：`{lang:Localize AppName}`
4. 避免在每个 ViewModel 中重复定义多语言属性
5. 控件命名应具有描述性且符合 Avalonia 命名规范

### 多语言实现规范

1. 语言资源文件位于 [Localization/Lang/](Localization/Lang/) 目录下
2. 支持 zh.json 和 en.json 两种语言
3. 使用 [LocalizationService](Localization/LocalizationService.cs) 进行语言管理
4. 运行时可动态修改语言文本和切换界面文本
5. 支持参数化文本格式化
6. 支持语言文件缓存和动态更新

### 自定义控件规范

1. 控件文件应放在 [Controls/](Controls/) 目录下
2. 控件命名应具有描述性，以 Control 结尾
3. 控件应提供合理的依赖属性和事件
4. 控件样式应定义在对应的样式文件中
5. 控件应继承自合适的基类（如 UserControl、 TemplatedControl 等）

### 音频文件放置规范

1. 音频文件按语言分类放置在 [Audio/](Audio/) 目录下
2. 中文音频文件放在 [Audio/zh/](Audio/zh/) 目录
3. 英文音频文件放在 [Audio/en/](Audio/en/) 目录
4. 文件命名应具有描述性，使用 .wav 格式
5. 音频文件通过 [IAudioService](../EmpTech.Audio/IAudioService.cs) 进行播放管理

### 导航服务使用规范

1. 使用 [INavigationService](Navigation/INavigationService.cs) 进行页面导航
2. 通过依赖注入获取导航服务实例
3. 页面跳转应通过导航服务统一管理
4. 支持带参数的页面导航
5. 支持页面返回和流程管理
6. 页面缓存可通过 CacheEnable 属性控制

### 对话框规范

1. 对话框实现位于 [Dialogs/](Dialogs/) 目录下
2. 使用 [IDialogService](Dialogs/IDialogService.cs) 进行对话框管理
3. 对话框分为视图模型和视图两部分
4. 支持多种对话框类型（消息框、确认框、自定义框等）
5. 对话框支持模态和非模态显示
6. 对话框结果通过 DialogResult 返回

### 打印模板放置规范

1. 打印模板模型定义在 [Print/](Print/) 目录下
2. 模板文件应按打印机类型分类
3. 模板路径应通过配置文件管理
4. 支持 ECL 模板格式
5. 模板文件在编译时复制到输出目录

### 设置配置页规范

1. 设置页面位于 [Settings/](Settings/) 目录下
2. 每个设置项应有对应的选项模型和视图
3. 设置项应按功能模块分类
4. 使用统一的设置管理服务
5. 设置模型应继承自 [SettingModelBase](Settings/SettingModelBase.cs)
6. 设置保存通过 SaveSettings 命令触发

## 依赖关系

- [EmpTech.Core](../EmpTech.Core) - 核心类库
- [EmpTech.Camera.Service](../EmpTech.Camera.Service) - 业务服务层
- [EmpTech.Camera.Data](../EmpTech.Camera.Data) - 数据访问层
- [EmpTech.DisService](../EmpTech.DisService) - DIS 通信服务
- [EmpTech.DisIDCardReader](../EmpTech.DisIDCardReader) - 身份证读取服务
- [EmpTech.DisOCRReader](../EmpTech.DisOCRReader) - OCR 读取服务
- [EmpTech.DisPhotoCapture](../EmpTech.DisPhotoCapture) - 照相服务
- [EmpTech.DisIOControl](../EmpTech.DisIOControl) - IO 控制服务
- [EmpTech.HXWebService](../EmpTech.HXWebService) - 航信 WebService
- [EmpTech.LicenseVerification](../EmpTech.LicenseVerification) - 许可证验证服务
- [EmpTech.Printer.DisA4Print](../EmpTech.Printer.DisA4Print) - A4 打印服务
- [EmpTech.Printer.DisEntrySlipPrint](../EmpTech.Printer.DisEntrySlipPrint) - 凭条打印服务
- [EmpTech.Printer.DisPhotoPrint](../EmpTech.Printer.DisPhotoPrint) - 照片打印服务
- [EmpTech.Audio](../EmpTech.Audio) - 音频服务
- Avalonia UI 框架及相关包
- Microsoft.Extensions.DependencyInjection
- Serilog 日志框架
- OpenTelemetry 追踪框架