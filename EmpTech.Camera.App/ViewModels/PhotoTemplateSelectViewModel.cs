using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Settings.PhotoPrint;
using EmpTech.Camera.Service.WorkFlow;
using EmpTech.Core.Enums;
using EmpTech.Printer.DisPhotoPrint;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using EmpTech.Camera.App.Settings.General;
using Path = System.IO.Path;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotoTemplateSelectViewModel : ViewModelBase
{
    private readonly IOptionsMonitor<PhotoPrinterExtenOption>? _option;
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
        IDialogService dialogService,
        ILocalizationService localizationService,
        IOptionsMonitor<PhotoPrinterExtenOption> option,
        IOptionsMonitor<GeneralOption> generalOption,
        IAudioService audioService,
        FlowData flowData,
        ILogger<PhotoTemplateSelectViewModel> logger)
        : base(generalOption, navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        _option = option;

        var key = PhotoPrinterConstants.GetPhotoServiceKey(option.CurrentValue.Runtime);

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

    protected override Task OnAttachedToVisualTree()
    {
        AudioService?.PlayAsync("照片打印提示");
        return Task.CompletedTask;
    }

    protected override async Task OnDetachedFromVisualTree()
    {
        if (AudioService != null)
            await AudioService.StopAsync();
    }

    [ObservableProperty] private TemplateItem? selectedTemplate;

    [RelayCommand]
    public async Task GoNextStep()
    {
        SyncActivityContext();
        //打印是否付费逻辑还需要完善
        if (this._option!.CurrentValue.NeedAdminConfirm)
        {
            this.Logger?.LogInformation("照片打印需要管理员确认");
            var result = await this.DialogService!.ShowDialogAsync<AdminConfirmDialogModel>();
            this.Logger?.LogInformation($"管理员确认结果:{result}", result.ToString());
            if (result != DialogResult.Yes)
                return;
        }

        GotToNext();
    }

    private void GotToNext()
    {
        this.FlowData!.TemplateType = this.SelectedTemplate!.Template;
        this.NavigationService?.NavigateTo<PhotoPrinterViewModel>();
    }
}