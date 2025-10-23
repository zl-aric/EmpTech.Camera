using EmpTech.Core.Enums;
using EmpTech.Printer.Abstractions;
using System;
using System.IO;

namespace EmpTech.Camera.App.Print;

public class PhotoPrinterModel : ECLPrinterModel
{
    /// <summary>
    /// 照片地址路径
    /// </summary>
    public string PicPath { get; set; }

    /// <summary>
    /// 设置照片模板
    /// </summary>
    /// <param name="type"></param>
    public void SetPhotoTemplate(PhotoTemplateType type)
    {
        switch (type)
        {
            case PhotoTemplateType.LargeTemplate:
                this.CfgName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Print", "photo2inch.ecl");
                break;

            case PhotoTemplateType.SmallTemplate:
                this.CfgName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Print", "photo1inch.ecl");
                break;
        }
    }
}