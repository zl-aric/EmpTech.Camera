using System.Collections.Generic;
using EmpTech.Camera.App.Settings;

namespace EmpTech.Camera.App.Settings.IdentityAuth;

public class IdentityAuthOption : BaseOption<IdentityAuthOption>
{
    public List<string> AuthMethods { get; set; }
    
    public bool RequireBiometric { get; set; }
    
    public IdentityAuthOption()
    {
        // 设置默认值
        AuthMethods = new List<string>
        {
            "身份证",
            "护照",
            "港澳通行证",
            "台湾通行证"
        };
        
        RequireBiometric = false;
        ConfigFilePath = "config/identityauth.json";
    }
}