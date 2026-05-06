using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace EmpTech.Camera.App.Settings;

public partial class SettingMenuItem : ObservableObject
{
    public string Title { get; set; } = string.Empty;
    public Type? PageViewModel { get; set; }
    public int Order { get; set; }
    public string? GroupName { get; set; }
    public bool IsGroupHeader { get; set; }
    public bool IsSubItem => !IsGroupHeader && !string.IsNullOrEmpty(GroupName);

    [ObservableProperty]
    private bool _isExpanded;
}