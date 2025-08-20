using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmpTech.Camera.App.Lang;
using EmpTech.Camera.App.Navigation;
using EmpTech.Camera.Service.IDCard;
using EmpTech.Camera.Service.PhotoCapture;
using EmpTech.Camera.Service.WorkFlow;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Resources;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotographViewModel : ViewModelBase
{
    private readonly PhotoCaptureService? _photoCaptureService;
    private readonly ILogger<PhotographViewModel>? _logger;

    public PhotographViewModel()
    {
        this.CanNextStep = false;
    }

    public PhotographViewModel(PhotoCaptureService photoCaptureService, INavigationService navigationService,
        FlowData flowData, ILogger<PhotographViewModel> logger) : base(navigationService, flowData)
    {
        this._photoCaptureService = photoCaptureService;
        this._logger = logger;
        this.CanNextStep = false;
    }

    /// <summary>
    /// 提示消息
    /// </summary>
    [ObservableProperty] private string tipText = Resources.Photograph_Tip;

    /// <summary>
    /// 提示图片
    /// </summary>
    [ObservableProperty] private string tipImageUrl = "avares://EmpTech.Camera.App/Assets/face_placehoder.png";

    /// <summary>
    /// 处理中
    /// </summary>
    [ObservableProperty] private bool isHanding = false;

    [RelayCommand]
    public async Task StartCapture()
    {
        if (this._photoCaptureService != null)
        {
            CanCancel = false;
            _ = await this._photoCaptureService.InitAsync();
            CanCancel = true;
            var video_url = await this._photoCaptureService.OpenAsync();
            var results = this._photoCaptureService.StartCaptureAsync(new StartCaptureParam()
            {
                PhotoType = "ExitAndEntry",
                Language = "zh-CN"
            });
            await foreach (var subReponse in results)
            {
                if (subReponse.IsFinished)
                {
                    //trace 消息处理
                    var responseType = subReponse.Data["type"].ToString();
                    switch (responseType)
                    {
                        case "NotifyStartFinished":
                            //开始执行
                            break;
                        case "NotifyCaptureReady":
                            //照相设备初始化完成,此时可以开始显示视频流
                            break;
                        case "NotifyCameraClosed":
                            //相机已关闭,此时隐藏视频流，显示处理中动画
                            this.IsHanding = true;
                            break;
                        case "NotifyButtonStatus":
                            //按钮控制,控制中止按钮状态，在初始化过程中和开始拍照后不可用，其余时间可用
                            CanCancel = false;
                            break;
                        case "NotifyMessage":
                            this.TipText = subReponse.Data["msg"].ToString();
                            this.TipImageUrl = subReponse.Data["imgPath"].ToString();
                            //提示消息,
                            break;
                    }
                }
                else if (subReponse.IsSuccess)
                {
                    //拍照成功
                }
                else
                {
                    //拍照失败
                }
            }
        }
    }
}