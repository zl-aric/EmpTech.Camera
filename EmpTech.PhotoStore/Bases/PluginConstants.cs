using System.Reflection;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace EmpTech.PhotoStore.Bases;

public class PluginConstants
{
    public const string UploadPhotoFunc = "UploadPhoto";
    public const string ComparePhotoFunc = "ComparePhoto";
    public const string UploadHCInfoFunc = "UploadHCInfo";

    #region 插件名称常量

    public const string BenXiPlugin = "BenXiPlugin";
    public const string CRJPlugin = "CRJPlugin";
    public const string CSJPlugin = "CSJPlugin";
    public const string ForeignerPhotoUploadPlugin = "ForeignerPhotoUploadPlugin";
    public const string FTPPlugin = "FTPPlugin";
    public const string GDUploader = "GDUploader";
    public const string GZUploader = "GZUploader";
    public const string HangXin = "HangXin";
    public const string HBUploader = "HBUploader";
    public const string HTTPUploadPlugin = "HTTPUploadPlugin";
    public const string HZControlPlatformPlugin = "HZControlPlatformPlugin";
    public const string JCUploader = "JCUploader";
    public const string JiLinUploadPlugin = "JiLinUploadPlugin";
    public const string JXYCTPPhotoUploaderPlugin = "JXYCTPPhotoUploaderPlugin";
    public const string LNCRJPlugin = "LNCRJPlugin";
    public const string MockPlugin = "MockPlugin";
    public const string NJPlugin = "NJPlugin";
    public const string QingDaoUnitePhotoStore = "QingDaoUnitePhotoStore";
    public const string QingDaoUnitePhotoOldStore = "QingDaoUnitePhotoOldStore";
    public const string RuiAnPhotoUploader = "RuiAnPhotoUploader";
    public const string SCUploader = "SCUploader";
    public const string SDYTMPPlugin = "SDYTMPPlugin";
    public const string TJUploadPlugin = "TJUploadPlugin";
    public const string Vehicle6In1PostPlugin = "Vehicle6In1PostPlugin";
    public const string WuXiPlugin = "WuXiPlugin";
    public const string WuXiAiFeiXunUploader = "WuXiAiFeiXunUploader";
    public const string YMJUploadPlugin = "YMJUploadPlugin";
    public const string ZhengZhouPlugin = "ZhengZhouPlugin";

    #endregion


    public static string ConvertImageToJpegBase64(string sourceImagePath)
    {
        using var image = Image.Load(sourceImagePath);
        using var memoryStream = new MemoryStream();
        // 配置 JPEG 编码器
        var encoder = new JpegEncoder
        {
            Quality = 90,
            ColorType = JpegEncodingColor.YCbCrRatio420
        };
        image.Save(memoryStream, encoder);
        var byteImage = memoryStream.ToArray();
        var base64Image = Convert.ToBase64String(byteImage);
        return base64Image;
    }

    public static string ConvertImageToBase64(string imagePath)
    {
        var imageBytes = File.ReadAllBytes(imagePath);
        return Convert.ToBase64String(imageBytes);
    }
    
    public static void SaveBase64AsImage(string base64String, string outputPath)
    {
        var imageBytes = Convert.FromBase64String(base64String);
        // 将字节数组写入文件
        File.WriteAllBytes(outputPath, imageBytes);
    }
}