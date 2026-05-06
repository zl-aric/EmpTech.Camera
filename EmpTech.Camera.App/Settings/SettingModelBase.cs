using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Core.Option;
using System;
using System.Linq;
using System.Reflection;

namespace EmpTech.Camera.App.Settings;

public partial class SettingModelBase : ObservableObject
{
    /// <summary>
    /// 状态消息
    /// </summary>
    [ObservableProperty]
    private string _statusMessage = "";

    /// <summary>
    /// 保存是否成功
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusMessageForeground))]
    private bool _isSaveSuccess = true;

    /// <summary>
    /// 状态消息前景色（成功绿色，失败红色）
    /// </summary>
    public IBrush StatusMessageForeground => IsSaveSuccess ? Brushes.Green : Brushes.Red;
}

public partial class SettingModelBase<T> : SettingModelBase
    where T : BaseOption<T>, new()
{
    protected T Option { get; set; }

    public SettingModelBase()
    {
        Option = BaseOption<T>.LoadFromFile();
    }

    protected virtual void OnSaveSettings()
    {
    }

    [RelayCommand]
    private void SaveSettings()
    {
        try
        {
            OnSaveSettings();
            Option.SaveToFile();
            StatusMessage = "配置已保存";
            IsSaveSuccess = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"保存失败：{ex.Message}";
            IsSaveSuccess = false;
        }
    }

    protected void CopyFromOption()
    {
        var props = this.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var optionProps = Option.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var prop in props)
        {
            if (!prop.CanWrite) continue;
            var optionProp =
                optionProps.FirstOrDefault(p => p.Name == prop.Name && p.PropertyType == prop.PropertyType);
            if (optionProp == null) continue;
            prop.SetValue(this, optionProp.GetValue(Option));
        }
    }

    protected void CopyToOption()
    {
        var props = this.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var optionProps = Option.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var prop in props)
        {
            if (!prop.CanRead) continue;
            var optionProp =
                optionProps.FirstOrDefault(p => p.Name == prop.Name && p.PropertyType == prop.PropertyType);
            if (optionProp == null) continue;
            optionProp.SetValue(Option, prop.GetValue(this));
        }
    }
}

public partial class SettingModelBase<T1, T2> : SettingModelBase
    where T1 : BaseOption<T1>, new()
    where T2 : BaseOption<T2>, new()
{
    protected T1 Option1 { get; set; }
    protected T2 Option2 { get; set; }

    public SettingModelBase()
    {
        Option1 = BaseOption<T1>.LoadFromFile();
        Option2 = BaseOption<T2>.LoadFromFile();
    }

    protected virtual void OnSaveSettings()
    {
    }

    [RelayCommand]
    private void SaveSettings()
    {
        try
        {
            OnSaveSettings();
            Option1.SaveToFile();
            Option2.SaveToFile();
            StatusMessage = "配置已保存";
            IsSaveSuccess = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"保存失败：{ex.Message}";
            IsSaveSuccess = false;
        }
    }

    protected void CopyFromOption()
    {
        var props = this.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var optionProps1 = Option1.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var optionProps2 = Option2.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var prop in props)
        {
            if (!prop.CanWrite) continue;
            var optionProp =
                optionProps1.FirstOrDefault(p => p.Name == prop.Name && p.PropertyType == prop.PropertyType);
            if (optionProp != null)
                prop.SetValue(this, optionProp.GetValue(Option1));

            optionProp = optionProps2.FirstOrDefault(p => p.Name == prop.Name && p.PropertyType == prop.PropertyType);
            if (optionProp != null)
                prop.SetValue(this, optionProp.GetValue(Option2));
        }
    }

    protected void CopyToOption()
    {
        var props = this.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var optionProps1 = Option1.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var optionProps2 = Option2.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var prop in props)
        {
            if (!prop.CanRead) continue;
            var optionProp =
                optionProps1.FirstOrDefault(p => p.Name == prop.Name && p.PropertyType == prop.PropertyType);
            optionProp?.SetValue(Option1, prop.GetValue(this));
            optionProp = optionProps2.FirstOrDefault(p => p.Name == prop.Name && p.PropertyType == prop.PropertyType);
            optionProp?.SetValue(Option2, prop.GetValue(this));
        }
    }
}