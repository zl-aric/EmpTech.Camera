using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Settings.IdentityAuth;

namespace EmpTech.Camera.App.Settings.IdentityAuth;

public partial class IdentityAuthSettingModel : SettingModelBase
{
    [ObservableProperty] private ObservableCollection<string> authMethods = new();
    
    [ObservableProperty] private bool requireBiometric;
    
    private IdentityAuthOption _identityAuthOption;

    public IdentityAuthSettingModel()
    {
        // 初始化默认值
        _identityAuthOption = IdentityAuthOption.LoadFromFile();
        LoadSettings();
    }

    private void LoadSettings()
    {
        AuthMethods = new ObservableCollection<string>(_identityAuthOption.AuthMethods);
        RequireBiometric = _identityAuthOption.RequireBiometric;
    }

    [RelayCommand]
    private void AddAuthMethod()
    {
        AuthMethods.Add("新认证方式");
    }

    [RelayCommand]
    private void RemoveAuthMethod(string method)
    {
        if (AuthMethods.Count > 1)
        {
            AuthMethods.Remove(method);
        }
    }

    [RelayCommand]
    private void SaveSettings()
    {
        // 更新 IdentityAuthOption 对象
        _identityAuthOption.AuthMethods = new System.Collections.Generic.List<string>(this.AuthMethods);
        _identityAuthOption.RequireBiometric = this.RequireBiometric;
        
        // 保存到独立的配置文件
        _identityAuthOption.SaveToFile();
    }
}