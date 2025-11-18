using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.ManualCheck.ChengDu;
using EmpTech.Core.Enums;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using Avalonia.Controls;

namespace EmpTech.ManualCheck.TestApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IManualCheckService? _manualCheckService;
    private Window? _window;

    public MainWindowViewModel()
    {
    }

    [ObservableProperty] private string _fileName = "test.jpg";
    [ObservableProperty] private string _sfzhm = "511403199806120347";
    [ObservableProperty] private string _fileBaseInfo = "";
    
    // 新增属性用于存储选择的图片路径
    [ObservableProperty] private string _selectedImagePath = "";
    
    // 配置项属性
    public string Url { get; set; } = "http://10.65.16.151:8089/bussiness/photo/aspx/PhotoClientService.aspx";
    public int MaxQueryAttempts { get; set; } = 10;
    public int QueryIntervalSeconds { get; set; } = 2;
    public string UserId { get; set; } = "default_user";
    public string Password { get; set; } = "default_password";
    public string DeviceId { get; set; } = "default_device";

    // 测试结果
    private string _testResult = "";

    public string TestResult
    {
        get => _testResult;
        set => SetProperty(ref _testResult, value);
    }

    public string Greeting { get; } = "欢迎使用成都人检服务测试工具!";

    public MainWindowViewModel(IServiceProvider provider)
    {
        var key = ManualCheckConstants.GetServiceKey(PeripheralDeviceRuntime.Real);
        _manualCheckService = provider.GetRequiredKeyedService<IManualCheckService>(key);

        // 初始化配置项
        var option = ManualCheckOption.LoadFromFile();
        Url = option.Url;
        MaxQueryAttempts = option.MaxQueryAttempts;
        QueryIntervalSeconds = option.QueryIntervalSeconds;
        UserId = option.UserId;
        Password = option.Password;
        DeviceId = option.DeviceId;
    }

    // 设置主窗口引用，用于文件选择对话框
    public void SetWindow(Window window)
    {
        _window = window;
    }

    [RelayCommand]
    private async Task SelectImageFileAsync()
    {
        if (_window == null) return;

        // 创建文件选择对话框选项
        var files = await _window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "选择图片文件",
            AllowMultiple = false,
            FileTypeFilter = new[] 
            { 
                FilePickerFileTypes.ImageAll,
                new FilePickerFileType("所有文件") { Patterns = new[] { "*.*" } }
            }
        });

        if (files.Count > 0)
        {
            var selectedFile = files[0];
            var filePath = selectedFile.TryGetLocalPath();
            
            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                // 更新选择的图片路径
                SelectedImagePath = filePath;
                
                // 更新文件名
                FileName = Path.GetFileName(filePath);
                
                // 可选：显示文件信息
                try
                {
                    var fileInfo = new FileInfo(filePath);
                    TestResult = $"已选择文件: {FileName}\n文件大小: {fileInfo.Length} 字节";
                }
                catch (Exception ex)
                {
                    TestResult = $"文件信息读取失败: {ex.Message}";
                }
            }
            else
            {
                TestResult = "选择的文件不存在";
            }
        }
    }

    [RelayCommand]
    private async Task TestUploadPhotoAsync()
    {
        if (_manualCheckService == null)
        {
            TestResult = "服务未初始化";
            return;
        }

        try
        {
            // 如果用户选择了图片文件，则将其转换为Base64
            if (!string.IsNullOrEmpty(SelectedImagePath) && File.Exists(SelectedImagePath))
            {
                try
                {
                    byte[] imageBytes = await File.ReadAllBytesAsync(SelectedImagePath);
                    FileBaseInfo = Convert.ToBase64String(imageBytes);
                    // 如果文件名为空，使用选择的文件名
                    if (string.IsNullOrEmpty(FileName) || FileName == "test.jpg")
                    {
                        FileName = Path.GetFileName(SelectedImagePath);
                    }
                }
                catch (Exception ex)
                {
                    TestResult = $"读取图片文件失败: {ex.Message}";
                    return;
                }
            }
            else if (string.IsNullOrEmpty(FileBaseInfo))
            {
                TestResult = "请先选择一张图片文件或提供Base64编码";
                return;
            }

            TestResult = "正在上传照片进行人工审核...";

            var args = new UploadParameters
            {
                FileName = FileName,
                Sfzhm = Sfzhm,
                FileBaseInfo = FileBaseInfo
            };

            var result = await _manualCheckService.UploadPhotoForCheckAsync(args);

            if (result.Success)
            {
                TestResult = $"人工审核成功！FileId: {result.FileId}\n审核结果: {result.Content}";
            }
            else
            {
                TestResult = $"人工审核失败，错误代码: {result.Content}";
            }
        }
        catch (ManualCheckException ex)
        {
            TestResult = $"人工审核异常: {ex.ErrorCode} - {ex.Message}";
        }
        catch (Exception ex)
        {
            TestResult = $"测试失败: {ex.Message}";
        }
    }

    [RelayCommand]
    private void SaveConfiguration()
    {
        try
        {
            var option = new ManualCheckOption
            {
                Url = Url,
                MaxQueryAttempts = MaxQueryAttempts,
                QueryIntervalSeconds = QueryIntervalSeconds,
                UserId = UserId,
                Password = Password,
                DeviceId = DeviceId
            };

            option.SaveToFile();
            TestResult = "配置保存成功！";
        }
        catch (Exception ex)
        {
            TestResult = $"配置保存失败: {ex.Message}";
        }
    }
}