using EmpTech.Camera.App.Enums;
using EmpTech.Camera.Utils;

namespace EmpTech.Camera.App.Settings.General;

public class GeneralOption : BaseOption<GeneralOption>
{
    public IdentityDeviceType DeviceType { get; set; }

    public GeneralOption()
    {
        this.DeviceType = IdentityDeviceType.IdCardReader;
    }
}