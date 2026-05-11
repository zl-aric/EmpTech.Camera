using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EmpTech.Camera.App.Exceptions;
using EmpTech.Camera.App.Settings.PhotoPrint;
using EmpTech.Camera.App.Settings.PhotoStore;
using EmpTech.Camera.App.Settings.SlipPrint;
using EmpTech.Camera.App.Settings.TakePhoto;
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Core.Enums;
using EmpTech.Core.Exceptions;
using EmpTech.PhotoStore.Bases;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.App.ViewModels;

public partial class PhotoUploadViewModel : ViewModelBase
{
    private long _eventId;
    private readonly IOptionsMonitor<PhotoPrinterExtenOption>? _photoPrintOption;
    private readonly IOptionsMonitor<EntrySlipExtenOption>? _entrySlipOption;
    private readonly IOptionsMonitor<PhotoStoreExtenOption>? _photoStoreOption;
    private readonly IOptionsMonitor<TakePhotoOption>? _takePhotoOption;

    public PhotoUploadViewModel()
    {
        CacheEnable = false;
    }

    public PhotoUploadViewModel(IServiceProvider provider) : base(provider)
    {
        this._entrySlipOption = provider.GetRequiredService<IOptionsMonitor<EntrySlipExtenOption>>();
        this._photoPrintOption = provider.GetRequiredService<IOptionsMonitor<PhotoPrinterExtenOption>>();
        this._photoStoreOption = provider.GetRequiredService<IOptionsMonitor<PhotoStoreExtenOption>>();
        this._takePhotoOption = provider.GetRequiredService<IOptionsMonitor<TakePhotoOption>>();
        CacheEnable = false;
    }

    protected override async Task OnLoaded()
    {
        await UploadPhotoAsync();
    }

    private async Task UploadPhotoAsync()
    {
        try
        {
            if (AudioService != null)
                await AudioService.PlayAsync("照片上传提示");

            var watch = Stopwatch.StartNew();

            _eventId = await BusinessFlowService!.RecordEventStartAsync(this.PageId, "UploadPhoto");

            var effectiveBusinessType = GetEffectiveBusinessType();

            // 收集需要上传的业务类型及对应的插件和参数
            var uploadItems = CollectUploadItems(effectiveBusinessType);

            if (uploadItems.Count > 0)
            {
                // 并行执行所有上传任务
                var results = await Task.WhenAll(uploadItems.Select(item => item.Plugin.UploadAsync(item.Args)));

                // 检查上传结果
                var failedResult = results.FirstOrDefault(r => !r.Successed);
                if (failedResult != null)
                {
                    throw new PhotoUploadFailedException(failedResult.ErrorMessage);
                }
            }

            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Success);

            watch.Stop();
            // 该页面至少要停留4s
            var duration = watch.ElapsedMilliseconds;
            var minDuration = 4000;
            var rDuration = (int)(minDuration - duration);
            if (rDuration > 0)
                await Task.Delay(rDuration);

            GotoNext();
        }
        catch (EmpTechException e)
        {
            this.Logger?.LogError(e, "照片上传失败");
            if (AudioService != null)
                await AudioService.PlayAsync("照片上传失败提示");
            var message = this.LocalizationService?.GetErrorString(e.ErrorCode);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure, e.ErrorCode, message);
            await BusinessFlowService.FailFlowAsync(this.FlowData!.FlowId!.Value, e.ErrorCode, e.ToString());
            if (!string.IsNullOrEmpty(message))
                await this.DialogService?.ShowErrorAsync(message);
        }
        catch (Exception e)
        {
            this.Logger?.LogError(e, "照片上传失败");
            if (AudioService != null)
                await AudioService.PlayAsync("照片上传失败提示");

            var message =
                this.LocalizationService?.GetErrorString(ErrorCodeUnity.SystemError);
            await BusinessFlowService!.UpdateEventEndAsync(_eventId, EventState.Failure,
                ErrorCodeUnity.SystemError,
                message);
            await BusinessFlowService.FailFlowAsync(this.FlowData!.FlowId!.Value, ErrorCodeUnity.SystemError,
                e.ToString());
            if (!string.IsNullOrEmpty(message))
                await this.DialogService?.ShowErrorAsync(message);
        }
    }

    /// <summary>
    /// 获取有效的业务类型（多功能模式使用 SelectedBusinessType，单功能使用 BusinessType）
    /// </summary>
    private BusinessType GetEffectiveBusinessType()
    {
        return FlowData!.SelectedBusinessType != (BusinessType)0
            ? FlowData.SelectedBusinessType
            : FlowData.BusinessType;
    }

    /// <summary>
    /// 根据配置收集所有需要上传的业务类型对应的插件和参数
    /// </summary>
    private List<(IPhotoStorePlugin Plugin, UploadArgs Args)> CollectUploadItems(BusinessType effectiveBusinessType)
    {
        var items = new List<(IPhotoStorePlugin Plugin, UploadArgs Args)>();

        foreach (BusinessType bt in Enum.GetValues(typeof(BusinessType)))
        {
            if (bt == (BusinessType)0 || !effectiveBusinessType.HasFlag(bt)) continue;

            var config = _photoStoreOption!.CurrentValue.PhotoStoreConfigs
                .FirstOrDefault(c => c.BusinessType == bt);
            if (config is not { SelectedPluginKeys.Count: > 0 }) continue;

            // 根据运行时模式确定插件 Key 列表
            var pluginKeys = _photoStoreOption!.CurrentValue.Runtime == PeripheralDeviceRuntime.Mock
                ? [PluginConstants.MockPlugin]
                : config.SelectedPluginKeys;

            var photoTypeKey = MapBusinessTypeToPhotoTypeKey(bt);

            foreach (var pluginKey in pluginKeys)
            {
                var plugin = ServiceProvider!.GetRequiredKeyedService<IPhotoStorePlugin>(pluginKey);
                var args = pluginKey == PluginConstants.CSJPlugin
                    ? BuildCSJUploadArgs()
                    : BuildUploadArgs(photoTypeKey);
                items.Add((plugin, args));
            }
        }

        return items;
    }

    /// <summary>
    /// 将业务类型映射为照片类型 Key（考虑蓝底配置）
    /// </summary>
    private string MapBusinessTypeToPhotoTypeKey(BusinessType businessType)
    {
        return businessType switch
        {
            BusinessType.ExitAndEntry => _takePhotoOption!.CurrentValue.PhotoBackgroundIsBlue
                ? EmpTechUnity.ExitAndEntryBluePhotoType
                : EmpTechUnity.ExitAndEntryPhotoType,
            BusinessType.IDCard => EmpTechUnity.IDCardPhotoType,
            BusinessType.DriverLicense => EmpTechUnity.DriverLicensePhotoType,
            BusinessType.SocialSecurity => EmpTechUnity.SocialSecurityPhotoType,
            _ => EmpTechUnity.ExitAndEntryPhotoType
        };
    }

    /// <summary>
    /// 构建长三角上传参数
    /// </summary>
    private UploadArgs BuildCSJUploadArgs()
    {
        var photoRecord = FlowData!.PhotoRecord;
        var exitEntryType = _takePhotoOption!.CurrentValue.PhotoBackgroundIsBlue
            ? EmpTechUnity.ExitAndEntryBluePhotoType
            : EmpTechUnity.ExitAndEntryPhotoType;

        // 获取各业务类型的照片路径（顺序：出入境、身份证、交管、母片）
        var crjzp = GetCropPhotoPath(exitEntryType) ?? string.Empty;
        var sfzzp = GetCropPhotoPath(EmpTechUnity.IDCardPhotoType) ?? string.Empty;
        var jgzp = GetCropPhotoPath(EmpTechUnity.DriverLicensePhotoType) ?? string.Empty;
        var ytzp = photoRecord?.MasterPhotoPath ?? string.Empty;

        // 判断各类照片是否存在，构建上传类型标识
        var isHX = !string.IsNullOrEmpty(crjzp) && File.Exists(crjzp) ? "1" : "0";
        var isHZ = !string.IsNullOrEmpty(sfzzp) && File.Exists(sfzzp) ? "1" : "0";
        var isJG = !string.IsNullOrEmpty(jgzp) && File.Exists(jgzp) ? "1" : "0";

        // 获取任一可用的原图路径
        var origPhotoPath = GetOrigPhotoPath(exitEntryType)
            ?? GetOrigPhotoPath(EmpTechUnity.IDCardPhotoType)
            ?? GetOrigPhotoPath(EmpTechUnity.DriverLicensePhotoType);

        return new UploadArgs
        {
            DocumentNo = FlowData!.No ?? string.Empty,
            PhotoType = EmpTechUnity.MasterPhotoType,
            PhotoPath = string.Join(",", crjzp, sfzzp, jgzp, ytzp),
            OrigPhotoPath = origPhotoPath,
            MasterPhotoPath = photoRecord?.MasterPhotoPath,
            SerialNumber = FlowData.BusinessNo,
            IdCardName = FlowData.Name,
            IdCardSex = FlowData.Sex.HasValue ? (int)FlowData.Sex.Value : null,
            Extends = new Dictionary<string, string>
            {
                ["PhotoUploadTypes"] = string.Join(",", isHX, isHZ, isJG)
            }
        };
    }

    /// <summary>
    /// 获取指定照片类型的裁切图路径
    /// </summary>
    private string? GetCropPhotoPath(string photoTypeKey)
    {
        if (FlowData?.PhotoRecord.CropPhotos.TryGetValue(photoTypeKey, out var photos) == true && photos.Count > 0)
            return photos[0].PhotoPath;
        return null;
    }

    /// <summary>
    /// 获取指定照片类型的原图路径
    /// </summary>
    private string? GetOrigPhotoPath(string photoTypeKey)
    {
        if (FlowData?.PhotoRecord.CropPhotos.TryGetValue(photoTypeKey, out var photos) == true && photos.Count > 0)
            return photos[0].OriginalPath;
        return null;
    }

    /// <summary>
    /// 从 FlowData 构建 UploadArgs
    /// </summary>
    private UploadArgs BuildUploadArgs(string photoTypeKey)
    {
        // 获取该照片类型的裁切照片路径
        string? photoPath = null;
        string? origPhotoPath = null;
        if (FlowData!.PhotoRecord.CropPhotos.TryGetValue(photoTypeKey, out var photos) && photos.Count > 0)
        {
            photoPath = photos[0].PhotoPath;
            origPhotoPath = photos[0].OriginalPath;
        }

        return new UploadArgs
        {
            DocumentNo = FlowData!.No ?? string.Empty,
            PhotoType = photoTypeKey,
            PhotoPath = photoPath,
            OrigPhotoPath = origPhotoPath,
            MasterPhotoPath = !string.IsNullOrEmpty(FlowData.PhotoRecord?.MasterPhotoPath)
                ? FlowData.PhotoRecord.MasterPhotoPath
                : null,
            SerialNumber = FlowData.BusinessNo,
            IdCardName = FlowData.Name,
            IdCardSex = FlowData.Sex.HasValue ? (int)FlowData.Sex.Value : null,
        };
    }

    private void GotoNext()
    {
        if (_photoPrintOption!.CurrentValue.Enabled)
        {
            NextStepCommand.Execute(typeof(PhotoTemplateSelectViewModel));
        }
        else
        {
            if (_entrySlipOption!.CurrentValue.Enabled)
            {
                NextStepCommand.Execute(FlowData!.EntrySlipEnablePrint
                    ? typeof(EntrySlipPrinterViewModel)
                    : typeof(ElectronicSlipViewModel));
            }
            else
            {
                NextStepCommand.Execute(typeof(FinishedViewModel));
            }
        }
    }
}