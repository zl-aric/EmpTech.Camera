using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls.Shapes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Audio;
using EmpTech.Camera.App.Dialogs;
using EmpTech.Camera.App.Dialogs.ViewModels;
using EmpTech.Camera.App.Models;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.App.Localization;
using EmpTech.Camera.App.Settings.Print;
using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.Printer;
using EmpTech.Camera.Service.Printer.EntrySlip;
using EmpTech.Camera.Service.Printer.Photo;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Path = System.IO.Path;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotoTemplateSelectViewModel : ViewModelBase
{
    private readonly IOptionsMonitor<PrintOption>? _option;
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
        IDialogService dialogService,
        ILocalizationService localizationService,
        IServiceProvider serviceProvider,
        IOptionsMonitor<PrintOption> option,
        IAudioService audioService,
        FlowData flowData,
        ILogger<PhotoTemplateSelectViewModel> logger)
        : base(navigationService, localizationService, audioService, flowData, logger, dialogService)
    {
        _option = option;

        var key = PrinterConstants.GetPhotoServiceKey(option.CurrentValue.PhotoRuntime);
        this._printer = serviceProvider.GetRequiredKeyedService<IPhotoPrinter>(key);
        ;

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
            if (result != DialogResult.Ok)
                return;
        }

        this.Logger?.LogInformation("开始照片打印");
        await this._printer?.PrintAsync(this.SelectedTemplate!.PhotoPath, this.SelectedTemplate!.Template)!;
        this.Logger?.LogInformation("照片打印完成");
        GotToNext();
    }

    private void GotToNext()
    {
        if (this._option!.CurrentValue.EntrySlipEnabled)
        {
            this.Logger?.LogInformation("凭条打印开启");
            this.NavigationService?.NavigateTo<EntrySlipPrinterViewModel>();
        }
        else
        {
            this.Logger?.LogInformation("凭条打印未开启");
            this.NavigationService?.NavigateTo<FinishedViewModel>();
        }
    }
}