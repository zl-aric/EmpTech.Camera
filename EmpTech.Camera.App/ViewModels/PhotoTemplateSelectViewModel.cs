using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls.Shapes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.Printer.Photo;
using EmpTech.Camera.Service.WorkFlow;
using Path = System.IO.Path;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotoTemplateSelectViewModel : ViewModelBase
{
    private readonly IPhotoPrinter? _printer;
    public ObservableCollection<TemplateItem> Templates { get; } = [];

    public PhotoTemplateSelectViewModel()
    {
        this.Templates.Add(new TemplateItem()
        {
            PhotoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testphoto.jpg"),
            Template = PhotoTemplateType.SmallTemplate,
        });
        this.Templates.Add(new TemplateItem()
        {
            PhotoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testphoto.jpg"),
            Template = PhotoTemplateType.LargeTemplate,
        });
        this.SelectedTemplate = this.Templates.FirstOrDefault(r => r.Template == PhotoTemplateType.SmallTemplate);
    }

    public PhotoTemplateSelectViewModel(INavigationService navigationService,
        ILocalizationService localizationService,
        IPhotoPrinter printer,
        IAudioService audioService,
        FlowData flowData)
        : base(navigationService, localizationService, audioService, flowData)
    {
        this._printer = printer;

        this.Templates.Add(new TemplateItem()
        {
            PhotoPath = this.FlowData!.SelectedPhoto.PhotoPath,
            Template = PhotoTemplateType.SmallTemplate,
        });
        this.Templates.Add(new TemplateItem()
        {
            PhotoPath = this.FlowData!.SelectedPhoto.PhotoPath,
            Template = PhotoTemplateType.LargeTemplate,
        });
        this.SelectedTemplate = this.Templates.FirstOrDefault(r => r.Template == PhotoTemplateType.SmallTemplate);
    }

    [ObservableProperty] private TemplateItem? selectedTemplate;

    [RelayCommand]
    public async Task GoNextStep()
    {
        await this._printer?.PrintAsync(this.SelectedTemplate!.PhotoPath, this.SelectedTemplate!.Template)!;
        this.NavigationService?.NavigateTo<EntrySlipPrinterViewModel>();
    }
}