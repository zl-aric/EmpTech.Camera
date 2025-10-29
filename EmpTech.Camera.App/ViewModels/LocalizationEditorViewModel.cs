using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;

namespace EmpTech.Camera.App.ViewModels;

/// <summary>
/// 该页面暂不需要，但保留代码在此处，生产环境一般没有键盘输入
/// </summary>
public partial class LocalizationEditorViewModel : ViewModelBase
{
    private readonly ILocalizationService _localizationService;

    public LocalizationEditorViewModel()
    {
        // 仅用于设计时
    }

    public LocalizationEditorViewModel(
        INavigationService navigationService,
        ILocalizationService localizationService)
        : base(navigationService: navigationService, localizationService: localizationService)
    {
        _localizationService = localizationService;
        InitializeLanguages();
        LoadLocalizationData();
    }


    [ObservableProperty] private ObservableCollection<LocalizationComparisonItem> _localizationItems = [];

    public ObservableCollection<CultureInfo> AvailableLanguages { get; set; } = [];

    [ObservableProperty] private CultureInfo? _selectedLanguage;

    [ObservableProperty] private string _searchText = string.Empty;

    [ObservableProperty] private bool _showOnlyModified = false;


    partial void OnSelectedLanguageChanged(CultureInfo? oldValue, CultureInfo? newValue)
    {
        if (newValue != null)
        {
            LoadLocalizationData();
        }
    }

    partial void OnSearchTextChanged(string oldValue, string newValue)
    {
        RefreshFilteredItems();
    }

    partial void OnShowOnlyModifiedChanged(bool oldValue, bool newValue)
    {
        RefreshFilteredItems();
    }

    private void InitializeLanguages()
    {
        AvailableLanguages = new ObservableCollection<CultureInfo>(_localizationService.AvailableLanguages);
        SelectedLanguage = _localizationService.CurrentCulture;
    }

    private void LoadLocalizationData()
    {
        if (SelectedLanguage == null) return;
        // 获取默认语言数据(中文)
        var defaultCulture = CultureInfo.GetCultureInfo("zh");
        var defaultData = _localizationService.GetLanguageData(defaultCulture);
        // 获取选中语言的数据
        var translatedData = _localizationService.GetLanguageData(SelectedLanguage);
        // 创建对比数据
        var items = defaultData.Select(kvp => new LocalizationComparisonItem
        (
            key: kvp.Key,
            defaultText: kvp.Value,
            translatedText: translatedData.TryGetValue(kvp.Key, out var value) ? value : kvp.Value
        )).ToList();
        LocalizationItems = new ObservableCollection<LocalizationComparisonItem>(items);
    }

    private void RefreshFilteredItems()
    {
        // 在实际应用中，这里会根据搜索文本和筛选条件更新显示的项目
        // 由于这是简化的实现，我们直接使用所有项目
    }

    [RelayCommand]
    private void SaveChanges()
    {
        if (SelectedLanguage == null) return;

        // 更新所有修改过的项
        foreach (var item in LocalizationItems.Where(x => x.IsModified))
        {
            _localizationService.UpdateString(SelectedLanguage, item.Key, item.TranslatedText);
        }

        // 保存到文件
        _localizationService.SaveLanguageFile(SelectedLanguage);

        // 显示保存成功的消息
        // 在实际应用中，这里会显示一个消息框或状态提示
    }

    [RelayCommand]
    private void ReloadData()
    {
        LoadLocalizationData();
    }
}