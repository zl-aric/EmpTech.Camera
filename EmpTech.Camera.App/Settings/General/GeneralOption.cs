using EmpTech.Camera.App.Enums;
using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Utils;
using EmpTech.Core;
using EmpTech.Core.Enums;
using EmpTech.Core.Extension;
using EmpTech.Core.Option;

namespace EmpTech.Camera.App.Settings.General;

public class GeneralOption : BaseOption<GeneralOption>
{
    public CaptureMode CaptureMode { get; set; }
    
    public PeripheralDeviceRuntime HXWebServiceRuntime { get; set; }

    public PeripheralDeviceRuntime IOControlRuntime { get; set; }

    public IdentityDeviceType DeviceType { get; set; }

    public BusinessType BusinessType { get; set; }

    public BusinessNoType BusinessNoType { get; set; }

    public string Prefix { get; set; }

    public string AreaCode { get; set; }

    public string DeviceNo { get; set; }

    public string Organization { get; set; }
    
    public GeneralOption()
    {
        this.CaptureMode = CaptureMode.Single;
        this.DeviceType = IdentityDeviceType.IdCardReader;
        this.BusinessType = BusinessType.ExitAndEntry | BusinessType.IDCard | BusinessType.DriverLicense;
        this.DeviceNo = "EMP2931A-0001";
        this.BusinessNoType = BusinessNoType.Custom;
        this.AreaCode = "123456";
        this.Prefix = "test";
        this.Organization = "东新分局出入境";
        this.IOControlRuntime = PeripheralDeviceRuntime.Mock;
        this.HXWebServiceRuntime = PeripheralDeviceRuntime.Mock;
    }
}