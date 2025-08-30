﻿﻿using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls.Shapes;
using CommunityToolkit.Mvvm.ComponentModel;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Services.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.WorkFlow;
using Path = System.IO.Path;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotoTemplateSelectViewModel : ViewModelBase
{
    public ObservableCollection<TemplateItem> Templates { get; } = [];

    public PhotoTemplateSelectViewModel()
    {
        this.PhotoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testphoto.jpg");

        this.Templates.Add(new TemplateItem()
        {
            PhotoPath = this.PhotoPath,
            Template = PhotoTemplateType.SmallTemplate,
        });
        this.Templates.Add(new TemplateItem()
        {
            PhotoPath = this.PhotoPath,
            Template = PhotoTemplateType.LargeTemplate,
        });
        this.SelectedTemplate = this.Templates.FirstOrDefault(r => r.Template == PhotoTemplateType.SmallTemplate);
    }

    public PhotoTemplateSelectViewModel(INavigationService navigationService, ILanguageService languageService, FlowData flowData) : base(
        navigationService, languageService, flowData)
    {
        this.PhotoPath = this.FlowData!.SelectedPhoto.PhotoPath;

        this.Templates.Add(new TemplateItem()
        {
            PhotoPath = this.PhotoPath,
            Template = PhotoTemplateType.SmallTemplate,
        });
        this.Templates.Add(new TemplateItem()
        {
            PhotoPath = this.PhotoPath,
            Template = PhotoTemplateType.LargeTemplate,
        });
        this.SelectedTemplate = this.Templates.FirstOrDefault(r => r.Template == PhotoTemplateType.SmallTemplate);
    }

    [ObservableProperty] private string photoPath;

    [ObservableProperty] private TemplateItem? selectedTemplate;
}