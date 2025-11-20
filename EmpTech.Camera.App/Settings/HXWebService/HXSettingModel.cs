using System;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.HXWebService;

namespace EmpTech.Camera.App.Settings.HXWebService;

public partial class HXSettingModel : SettingModelBase<HXWebServiceOption>
{
    public Array Runtimes { get; } = Enum.GetValues(typeof(HXGetSessionType));
    
    [ObservableProperty] private string _url;

    [ObservableProperty] private int _timeout;

    [ObservableProperty] private HXGetSessionType _sessionType;

    [ObservableProperty] private int _sessionIdTimeout;

    [ObservableProperty] private string? _certUrl;
    
    [ObservableProperty] private string _certStartPath;

    [ObservableProperty] private string? _userName;

    [ObservableProperty] private string? _password;

    [ObservableProperty] private bool _masterUploadEnabled;

    public HXSettingModel()
    {
        CopyFromOption();
    }

    protected override void OnSaveSettings()
    {
        CopyToOption();
    }
}