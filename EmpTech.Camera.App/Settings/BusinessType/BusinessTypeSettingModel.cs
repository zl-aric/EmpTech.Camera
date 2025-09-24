using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Settings.BusinessType;

namespace EmpTech.Camera.App.Settings.BusinessType;

public partial class BusinessTypeSettingModel : SettingModelBase
{
    [ObservableProperty] private ObservableCollection<string> types = new();
    
    private BusinessTypeOption _businessTypeOption;

    public BusinessTypeSettingModel()
    {
        // 初始化默认值
        _businessTypeOption = BusinessTypeOption.LoadFromFile();
        LoadSettings();
    }

    private void LoadSettings()
    {
        Types = new ObservableCollection<string>(_businessTypeOption.Types);
    }

    [RelayCommand]
    private void AddType()
    {
        Types.Add("新业务类型");
    }

    [RelayCommand]
    private void RemoveType(string type)
    {
        if (Types.Count > 1)
        {
            Types.Remove(type);
        }
    }

    [RelayCommand]
    private void SaveSettings()
    {
        // 更新 BusinessTypeOption 对象
        _businessTypeOption.Types = new System.Collections.Generic.List<string>(this.Types);
        
        // 保存到独立的配置文件
        _businessTypeOption.SaveToFile();
    }
}