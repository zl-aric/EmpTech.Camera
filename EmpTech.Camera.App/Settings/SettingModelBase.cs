using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Settings.WorkTime;
using EmpTech.Camera.Utils;
using EmpTech.Core;
using EmpTech.Core.Option;

namespace EmpTech.Camera.App.Settings;

public partial class SettingModelBase<T> : ObservableObject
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
        OnSaveSettings();
        Option.SaveToFile();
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