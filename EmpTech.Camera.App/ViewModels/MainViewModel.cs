using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using Avalonia.Media;
using ManagedBass;

namespace EmpTech.Camera.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ObservableCollection<LanguageItem> LanguagesList { get; }

    public MainViewModel()
    {
        LanguagesList = new ObservableCollection<LanguageItem>
        {
            new("zh", "中文", "中文"),
            new("en", "English", "English")
        };
        SelectedLanguage = LanguagesList[0];
    }

    public MainViewModel(INavigationService navigationService, ILanguageService languageService) : base(
        navigationService, languageService)
    {
        LanguagesList =
        [
            new LanguageItem("zh", "中文", "中文"),
            new LanguageItem("en", "English", "English")
        ];
        SelectedLanguage = LanguagesList.FirstOrDefault(l => l.Key == languageService.CurrentCulture.Name) ??
                           LanguagesList[0];
    }


    [ObservableProperty] private LanguageItem selectedLanguage;

    partial void OnSelectedLanguageChanged(LanguageItem value)
    {
        LanguageService?.ChangeLanguage(value.Key);
    }

    [RelayCommand]
    public void StartFlow()
    {
        
        // 初始化 Bass
        Bass.Free();
        if (!Bass.Init())
        {
            var error = Bass.LastError;
            Console.WriteLine(error);
            return;
        }

        // 音频文件路径
        var path = Path.Combine(AppContext.BaseDirectory, "Audio", "请您仔细阅读照相须知.wav");
        if (!File.Exists(path))
        {
            Console.WriteLine("文件不存在：" + path);
            return;
        }

        // 异步加载音频流
        int stream = Bass.CreateStream(path, 0, 0, BassFlags.Default | BassFlags.Prescan);
        if (stream == 0)
        {
            Console.WriteLine("加载音频失败: " + Bass.LastError);
            return;
        }

        // 可选：确保播放速度正常（1.0f 为原速）
        Bass.ChannelSetAttribute(stream, ChannelAttribute.Pitch, 1.0f);


        // 注册播放结束事件
        Bass.ChannelSetSync(stream, SyncFlags.End, 0, (handle, channel, data, user) =>
        {
            Console.WriteLine("播放结束");
            Bass.ChannelStop(stream);
            Bass.StreamFree(stream);
            Bass.Free();
        });

        // 播放音频
        Bass.ChannelPlay(stream);
        
        this.NavigationService!.StartNewFlow<IdentitySelectViewModel>();
    }

    [RelayCommand]
    public void GoSetting()
    {
        this.NavigationService!.NavigateTo<LocalizationEditorViewModel>();
    }
}