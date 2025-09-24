using System.Collections.Generic;
using EmpTech.Camera.App.Settings;

namespace EmpTech.Camera.App.Settings.BusinessType;

public class BusinessTypeOption : BaseOption<BusinessTypeOption>
{
    public List<string> Types { get; set; }
    
    public BusinessTypeOption()
    {
        // 设置默认值
        Types = new List<string>
        {
            "个人业务",
            "企业业务",
            "特殊业务"
        };
        ConfigFilePath = "config/businesstype.json";
    }
}