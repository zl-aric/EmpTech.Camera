# EmpTech.Audio 音频播放类库

## 概述

EmpTech.Audio 是一个基于 [ManagedBass](https://github.com/ManagedBass/ManagedBass) 的音频播放类库，专为 .NET 8 应用程序设计。它提供了简单的接口来播放 WAV 格式的音频文件，并支持多语言环境下的自动语言切换。

## 支持平台

- Windows-x64
- Linux-x64

## 功能特性

- 单线程音频播放
- 多语言支持（根据系统文化设置自动选择音频文件）
- 异步播放接口
- 音频播放控制（播放/停止）

## 使用方法

### 1. 注册服务

在 `Program.cs` 或 Startup 类中注册音频服务：

```csharp
using EmpTech.Audio;

// 在服务集合中添加音频服务
services.AddAudio();
```

### 2. 注入并使用服务

```csharp
public class MyService
{
    private readonly IAudioService _audioService;
    
    public MyService(IAudioService audioService)
    {
        _audioService = audioService;
    }
    
    public async Task PlayAudioExample()
    {
        // 播放名为 "完成拍照提示" 的音频文件
        await _audioService.PlayAsync("完成拍照提示");
        
        // 延迟播放（延迟500毫秒后播放）
        await _audioService.PlayAsync("照片打印提示", 500);
        
        // 指定自定义音频目录
        await _audioService.PlayAsync("照片领取提示", 100, "CustomAudio");
        
        // 停止当前播放
        await _audioService.StopAsync();
    }
}
```

## 音频文件组织结构

音频文件应按照以下结构组织：

```
Audio/
├── en/
│   ├── 完成拍照提示.wav
│   ├── 照片打印提示.wav
│   └── ...
└── zh/
    ├── 完成拍照提示.wav
    ├── 照片打印提示.wav
    └── ...
```

系统会根据当前线程的文化设置自动选择合适的语言目录：
1. 首先尝试匹配完整的文化名称（如 "zh-CN"）
2. 如果未找到，则尝试匹配基础语言（如 "zh"）

## 接口说明

### IAudioService 接口

#### PlayAsync 方法
```csharp
Task PlayAsync(string key, int delayTime = 500, string AudioDirectory = "Audio");
```

播放指定的音频文件。

参数：
- `key`: 音频文件名（不包含扩展名）
- `delayTime`: 延迟播放时间（毫秒），默认 500ms
- `AudioDirectory`: 音频文件根目录，默认 "Audio"

#### StopAsync 方法
```csharp
Task StopAsync();
```

停止当前正在播放的音频。

## 实现细节

- 使用 ManagedBass 库进行底层音频播放
- 支持 WAV 格式音频文件
- 自动处理音频资源的释放
- 提供播放完成后的自动清理机制
- 使用 Microsoft.Extensions.Logging 记录日志

## 注意事项

1. 确保 native 库文件 (bass.dll/libbass.so) 正确部署到输出目录
2. 音频文件必须是 WAV 格式
3. 音频文件命名需与调用时传入的 key 参数一致
4. 当前仅支持单线程播放，同时只能播放一个音频
5. 音频播放完成后会自动释放资源

## 扩展性

可以通过实现 [IAudioService](file:///D:/GitRoot/%E7%85%A7%E7%9B%B8%E6%9C%BA/EmpTech.Camera.App/EmpTech.Audio/IAudioService.cs#L3-L17) 接口来替换默认的音频播放实现。