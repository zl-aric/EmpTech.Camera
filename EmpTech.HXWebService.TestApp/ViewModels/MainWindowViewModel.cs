using System;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Core.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.HXWebService.TestApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IHXWebService _wrapper;

    public MainWindowViewModel()
    {
    }

    [ObservableProperty] private string prefix = "emp";
    [ObservableProperty] private string areaCode = "1001";

    // 配置项属性
    public string Url { get; set; }
    public int Timeout { get; set; }
    public HXGetSessionType SessionType { get; set; }
    public int SessionIdTimeout { get; set; }
    public string? CertUrl { get; set; }
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public bool MasterUploadEnabled { get; set; }

    // Session类型列表
    public List<HXGetSessionType> SessionTypes { get; } =
        System.Enum.GetValues(typeof(HXGetSessionType)).Cast<HXGetSessionType>().ToList();

    // 测试结果
    private string _testResult = "";

    public string TestResult
    {
        get => _testResult;
        set => SetProperty(ref _testResult, value);
    }

    public string Greeting { get; } = "欢迎使用移民局统一接口测试工具!";

    public MainWindowViewModel(IServiceProvider provider)
    {
        var key = HXWebServiceConstants.GetServiceKey(PeripheralDeviceRuntime.Real);
        _wrapper = provider.GetRequiredKeyedService<IHXWebService>(key); 

        // 初始化配置项
        var option = HXWebServiceOption.LoadFromFile();
        Url = option.Url;
        Timeout = option.Timeout;
        SessionType = option.SessionType;
        SessionIdTimeout = option.SessionIdTimeout;
        CertUrl = option.CertUrl;
        UserName = option.UserName;
        Password = option.Password;
        MasterUploadEnabled = option.MasterUploadEnabled;
    }

    [RelayCommand]
    private async Task TestConnectionAsync()
    {
        try
        {
            TestResult = "正在测试连接...";

            var model = new PhotoUploadModel();
            // model.BusinessNo = await _wrapper.GetBusinessNoAsync(Prefix, AreaCode);
            model.BusinessNo = "511403199806120347";
            var imageBase64 = "";
            var imagePath = Path.Combine(AppContext.BaseDirectory, "normalphoto.jpg");
            if (File.Exists(imagePath))
            {
                var imageBytes = await File.ReadAllBytesAsync(imagePath);
                imageBase64 = Convert.ToBase64String(imageBytes);
            }

            var mainImageBase64 = "";
            imagePath = Path.Combine(AppContext.BaseDirectory, "mainphoto.jpg");
            if (File.Exists(imagePath))
            {
                var imageBytes = await File.ReadAllBytesAsync(imagePath);
                mainImageBase64 = Convert.ToBase64String(imageBytes);
            }

            model.Content = imageBase64;
            model.OriginalContent = mainImageBase64;
            model.TakeDate = DateTime.Now;
            model.MandatoryPassed = false;
            model.SysName = "照相平台";

            await _wrapper.SavePaperPhotoAsync(model);

            TestResult = $"连接测试成功！";
        }
        catch (HXRequestException ex)
        {
            TestResult = $"WebService请求失败: {ex.Message}";
        }
        catch (System.Exception ex)
        {
            TestResult = $"测试失败: {ex.Message}";
        }
    }

    [RelayCommand]
    private void SaveConfiguration()
    {
        try
        {
            var option = new HXWebServiceOption
            {
                Url = Url,
                Timeout = Timeout,
                SessionType = SessionType,
                SessionIdTimeout = SessionIdTimeout,
                CertUrl = CertUrl,
                UserName = UserName,
                Password = Password,
                MasterUploadEnabled = MasterUploadEnabled
            };

            option.SaveToFile();
            TestResult = "配置保存成功！";
        }
        catch (System.Exception ex)
        {
            TestResult = $"配置保存失败: {ex.Message}";
        }
    }
}