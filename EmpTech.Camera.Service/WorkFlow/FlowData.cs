using EmpTech.Camera.Data.Enums;
using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils;
using EmpTech.Core.Enums;
using Microsoft.Extensions.Options;

namespace EmpTech.Camera.Service.WorkFlow;

/// <summary>
/// 数据流
/// </summary>
public class FlowData : IScopedService
{
    public long? FlowId { get; set; }

    /// <summary>
    /// 业务编号是否也证件号码的标识 false 是。true 不是
    /// </summary>
    public bool Flag { get; private set; }

    public void SetBusinessNo(bool flag, string businessNo)
    {
        this.BusinessNo = businessNo;
        this.Flag = flag;
    }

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

    private string _no;

    /// <summary>
    /// 证件号码
    /// </summary>
    public string No
    {
        get { return _no; }
        set
        {
            _no = value;
            if (!this.Flag)
                this.BusinessNo = value;
        }
    }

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
    /// 拍照后的数据存储模型
    /// </summary>
    public PhotoRecord PhotoRecord { get; set; }

    /// <summary>
    /// 用户最终选择的业务类型,多功能拍照模式下使用
    /// </summary>
    public BusinessType SelectedBusinessType { get; set; }

    /// <summary>
    /// 用户最终选择的照片，如果是多功能拍照,将为默认主业务类型的照片
    /// </summary>
    public PhotoItem SelectedPhoto { get; set; }

    /// <summary>
    /// 用户最终选择的打印尺寸
    /// </summary>
    public PhotoTemplateType? TemplateType { get; set; }

    /// <summary>
    /// 凭条是否打印成功
    /// </summary>
    public bool EntrySlipEnablePrint { get; set; }
}