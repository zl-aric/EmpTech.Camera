using EmpTech.Camera.App.Enums;
using EmpTech.Core;

namespace EmpTech.Camera.App.Settings.General;

public class GeneralOption : BaseOption<GeneralOption>
{
    public IdentityDeviceType DeviceType { get; set; }

    public GeneralOption()
    {
        this.DeviceType = IdentityDeviceType.IdCardReader;
    }
}