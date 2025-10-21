using EmpTech.Camera.Service.Enums;
using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils;
using EmpTech.Core.Enums;

namespace EmpTech.Camera.Service.WorkFlow;

/// <summary>
/// 数据流
/// </summary>
public class FlowData : IScopedService
{
    public FlowData()
    {
        this.BusinessNo = Guid.NewGuid().ToString().Split('-').Last();
    }

    /// <summary>
    /// 设备编码
    /// </summary>
    public string DeviceNo { get; set; } = "EMP2931A";

    /// <summary>
    /// 组织机构
    /// </summary>
    public string Organization { get; set; } = "测试地址";

    /// <summary>
    /// 业务编号
    /// </summary>
    public string BusinessNo { get; private set; }

    /// <summary>
    /// 认证方式
    /// </summary>
    public AuthType AuthType { get; set; }
    
    /// <summary>
    /// 业务类型
    /// </summary>
    public BusinessType BusinessType { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 姓名脱敏
    /// </summary>
    public string NameDescription
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(this.Name) && this.AuthType == AuthType.AuthByScanIdCard)
            {
                return EmpTechUnity.MaskName(Name);
            }

            return string.Empty;
        }
    }

    /// <summary>
    /// 证件号码
    /// </summary>
    public string No { get; set; }

    /// <summary>
    /// 证件号码脱敏
    /// </summary>
    public string NoDescription
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(this.No))
            {
                return this.AuthType is AuthType.AuthByInputIdCard or AuthType.AuthByScanIdCard
                    ? EmpTechUnity.MaskIDCard(this.No)
                    : EmpTechUnity.MaskString(this.No, 2, 4);
            }
            else
            {
                return string.Empty;
            }
        }
    }

    /// <summary>
    /// 性别
    /// </summary>
    public SexType? Sex { get; set; }

    /// <summary>
    /// 年龄
    /// </summary>
    public int? Age { get; set; }

    /// <summary>
    /// 重拍次数
    /// </summary>
    public int ReTakeTimes { get; set; } = 1;

    /// <summary>
    /// 拍摄后的照片
    /// </summary>
    public List<PhotoItem> Photos { get; set; }

    /// <summary>
    /// 用户最终选择的照片
    /// </summary>
    public PhotoItem SelectedPhoto { get; set; }
    
    /// <summary>
    /// 用户最终选择的打印尺寸
    /// </summary>
    public PhotoTemplateType? TemplateType { get; set; }
}